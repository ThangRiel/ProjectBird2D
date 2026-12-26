using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BossIce : MonoBehaviour
{
    [System.Serializable]
    public class IceAttackPrefab
    {
        public GameObject prefab;
        public float speed = 3f;
    }

    [SerializeField] private Transform playerTransform;
    [SerializeField] private float moveSpeed = 2f;
    [SerializeField] private int maxHealth = 100;
    [SerializeField] private int currentHealth;
    [SerializeField] private float cameraOffsetX = 5f;
    [SerializeField] private List<IceAttackPrefab> iceAttacks;

    [Header("Common")]
    [SerializeField] private Transform firePoint;
    [SerializeField] private float timeBetweenAttacks = 4f;
    [SerializeField] private float detectRange = 20f;

    [Header("Ice")]
    [SerializeField] private int iceDamage = 5;
    [SerializeField] private float iceHitRadius = 0.5f;
    [SerializeField] private float iceLifetime = 5f;

    [Header("Laser")]
    [SerializeField] private LineRenderer previewLaser;
    [SerializeField] private LineRenderer mainLaser;
    [SerializeField] private LineRenderer warningLaser;
    [SerializeField] private float laserChargeDuration = 0.8f;
    [SerializeField] private float laserDuration = 0.7f;
    [SerializeField] private float laserMaxDistance = 30f;
    [SerializeField] private float laserSweepRange = 6f;
    [SerializeField] private float laserSweepDuration = 0.8f;
    [SerializeField] private float laserWarningDuration = 1.2f;
    [SerializeField] private float laserWarningBlinkInterval = 0.12f;
    [SerializeField] private int laserDamage = 10;

    [Header("Fly")]
    [SerializeField] private float flyHeight = 5f;
    [SerializeField] private float flySpeed = 6f;
    [SerializeField] private float flyPauseDuration = 0.25f;

    [Header("Animation")]
    [SerializeField] private Animator animator;

    public static bool isDead;

    private bool isAttacking;

    private void Start()
    {
        currentHealth = maxHealth;
        isDead = false;
        isAttacking = false;

        if (animator == null)
            animator = GetComponent<Animator>();

        if (playerTransform == null)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
                playerTransform = player.transform;
        }

        if (previewLaser != null)
            previewLaser.enabled = false;
        if (mainLaser != null)
            mainLaser.enabled = false;
        if (warningLaser != null)
            warningLaser.enabled = false;

        StartCoroutine(AILoop());
    }

    private IEnumerator AILoop()
    {
        yield return new WaitForSeconds(2f);

        while (!isDead)
        {
            if (playerTransform == null)
            {
                yield return null;
                continue;
            }

            float distance = Vector2.Distance(transform.position, playerTransform.position);
            if (isAttacking || distance > detectRange)
            {
                yield return null;
                continue;
            }

            isAttacking = true;

            int attack = Random.Range(0, 3);
            if (attack == 0)
                yield return StartCoroutine(IceAttack());
            else if (attack == 1)
                yield return StartCoroutine(LaserAttack());
            else
                yield return StartCoroutine(FlyAttack());

            isAttacking = false;
            yield return new WaitForSeconds(timeBetweenAttacks);
        }
    }

    // Ice: lock onto the player's position, then launch configured ice projectiles.
    private IEnumerator IceAttack()
    {
        if (animator != null)
            SetAnimationTrigger(animator, "Ice");

        if (playerTransform == null || iceAttacks == null || iceAttacks.Count == 0)
        {
            yield break;
        }

        Vector3 target = playerTransform.position;
        target.z = transform.position.z;

        foreach (IceAttackPrefab attack in iceAttacks)
        {
            if (attack == null || attack.prefab == null)
                continue;

            Vector3 start = firePoint != null ? firePoint.position : transform.position;
            GameObject projectile = Instantiate(attack.prefab, start, Quaternion.identity);

            float speed = attack.speed > 0f ? attack.speed : moveSpeed;
            float elapsed = 0f;

            while (projectile != null && elapsed < iceLifetime)
            {
                projectile.transform.position = Vector3.MoveTowards(
                    projectile.transform.position,
                    target,
                    speed * Time.deltaTime);

                if (TryDamagePlayer(projectile.transform.position, iceHitRadius, iceDamage))
                {
                    Destroy(projectile);
                    projectile = null;
                    break;
                }

                if (Vector2.Distance(projectile.transform.position, target) <= 0.05f)
                {
                    Destroy(projectile);
                    projectile = null;
                    break;
                }

                elapsed += Time.deltaTime;
                yield return null;
            }

            if (projectile != null)
                Destroy(projectile);

            yield return new WaitForSeconds(0.15f);
        }

    }

    // Laser: charge on the player, then sweep from the player position toward a random upper/lower direction.
    private IEnumerator LaserAttack()
    {
        if (playerTransform == null)
        {
            yield break;
        }

        if (animator != null)
            SetAnimationTrigger(animator, "Laser");

        Vector3 start = firePoint != null ? firePoint.position : transform.position;
        Vector3 playerPos = playerTransform.position;
        float sweepDirection = Random.value < 0.5f ? -1f : 1f;
        Vector3 sweepTarget = new Vector3(
            playerPos.x,
            playerPos.y + sweepDirection * laserSweepRange,
            playerPos.z);

        if (warningLaser == null)
            warningLaser = CreateRuntimeWarningLaser();

        warningLaser.startColor = new Color(1f, 0f, 0f, 0.85f);
        warningLaser.endColor = new Color(1f, 0f, 0f, 0.85f);
        warningLaser.enabled = true;
        warningLaser.positionCount = 3;
        warningLaser.loop = true;
        warningLaser.SetPosition(0, start);
        warningLaser.SetPosition(1, playerPos);
        warningLaser.SetPosition(2, sweepTarget);

        float warningTimer = 0f;
        float blinkTimer = 0f;
        bool warningVisible = true;
        while (warningTimer < laserWarningDuration)
        {
            blinkTimer += Time.deltaTime;
            if (blinkTimer >= laserWarningBlinkInterval)
            {
                blinkTimer = 0f;
                warningVisible = !warningVisible;
                warningLaser.enabled = warningVisible;
            }

            warningTimer += Time.deltaTime;
            yield return null;
        }

        warningLaser.enabled = false;

        if (previewLaser != null)
            previewLaser.enabled = true;

        float timer = 0f;
        while (timer < laserChargeDuration)
        {
            start = firePoint != null ? firePoint.position : transform.position;
            SetLine(previewLaser, start, playerPos);
            timer += Time.deltaTime;
            yield return null;
        }

        if (previewLaser != null)
            previewLaser.enabled = false;
        if (mainLaser != null)
            mainLaser.enabled = true;

        bool damaged = false;
        timer = 0f;
        while (timer < laserSweepDuration)
        {
            start = firePoint != null ? firePoint.position : transform.position;
            float progress = Mathf.Clamp01(timer / Mathf.Max(0.01f, laserSweepDuration));
            Vector3 end = Vector3.Lerp(playerPos, sweepTarget, progress);
            Vector3 direction = (end - start).normalized;
            Vector3 cappedEnd = start + direction * laserMaxDistance;

            SetLine(mainLaser, start, direction.sqrMagnitude > 0f ? cappedEnd : start);

            if (!damaged)
            {
                RaycastHit2D[] hits = Physics2D.RaycastAll(start, direction, laserMaxDistance);
                foreach (RaycastHit2D hit in hits)
                {
                    if (hit.collider == null || hit.collider.gameObject == gameObject)
                        continue;

                    LoiPlayer player = hit.collider.GetComponentInParent<LoiPlayer>();
                    if (player != null)
                    {
                        player.TakeDamage(laserDamage);
                        damaged = true;
                        break;
                    }
                }
            }

            timer += Time.deltaTime;
            yield return null;
        }

        yield return new WaitForSeconds(laserDuration);
        if (mainLaser != null)
            mainLaser.enabled = false;
    }

    private LineRenderer CreateRuntimeWarningLaser()
    {
        GameObject warningObject = new GameObject("BossIce_LaserWarning");
        warningObject.transform.SetParent(transform);

        LineRenderer line = warningObject.AddComponent<LineRenderer>();
        line.useWorldSpace = true;
        line.loop = true;
        line.startWidth = 0.18f;
        line.endWidth = 0.18f;
        line.startColor = new Color(1f, 0f, 0f, 0.85f);
        line.endColor = new Color(1f, 0f, 0f, 0.85f);

        Shader spriteShader = Shader.Find("Sprites/Default");
        if (spriteShader != null)
            line.sharedMaterial = new Material(spriteShader);

        line.enabled = false;
        return line;
    }

    // Fly: rise above the player, then sweep from one side of the player to the other.
    private IEnumerator FlyAttack()
    {
        if (animator != null)
            SetAnimationTrigger(animator, "Fly");

        if (playerTransform == null)
        {
            yield break;
        }

        Rigidbody2D body = GetComponent<Rigidbody2D>();
        if (body != null)
            body.linearVelocity = Vector2.zero;

        Vector3 startPosition = transform.position;
        float direction = Random.value < 0.5f ? -1f : 1f;
        float sweepWidth = Mathf.Max(cameraOffsetX, 1f);
        Vector3 risePosition = new Vector3(
            playerTransform.position.x - direction * sweepWidth,
            playerTransform.position.y + flyHeight,
            startPosition.z);

        while (Vector2.Distance(transform.position, risePosition) > 0.05f)
        {
            transform.position = Vector3.MoveTowards(transform.position, risePosition, flySpeed * Time.deltaTime);
            yield return null;
        }

        yield return new WaitForSeconds(flyPauseDuration);

        Vector3 oppositePosition = new Vector3(
            playerTransform.position.x + direction * sweepWidth,
            risePosition.y,
            startPosition.z);

        while (Vector2.Distance(transform.position, oppositePosition) > 0.05f)
        {
            transform.position = Vector3.MoveTowards(transform.position, oppositePosition, flySpeed * Time.deltaTime);
            yield return null;
        }

        yield return new WaitForSeconds(flyPauseDuration);

        while (Vector2.Distance(transform.position, startPosition) > 0.05f)
        {
            transform.position = Vector3.MoveTowards(transform.position, startPosition, flySpeed * Time.deltaTime);
            yield return null;
        }

    }

    private bool TryDamagePlayer(Vector3 position, float radius, int damage)
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(position, radius);
        foreach (Collider2D hit in hits)
        {
            LoiPlayer player = hit.GetComponentInParent<LoiPlayer>();
            if (player != null)
            {
                player.TakeDamage(damage);
                return true;
            }
        }

        return false;
    }

    private static void SetLine(LineRenderer line, Vector3 start, Vector3 end)
    {
        if (line == null)
            return;

        line.positionCount = 2;
        line.SetPosition(0, start);
        line.SetPosition(1, end);
    }

    private static void SetAnimationTrigger(Animator targetAnimator, string triggerName)
    {
        if (targetAnimator == null)
            return;

        foreach (AnimatorControllerParameter parameter in targetAnimator.parameters)
        {
            if (parameter.type == AnimatorControllerParameterType.Trigger &&
                parameter.name == triggerName)
            {
                targetAnimator.SetTrigger(triggerName);
                return;
            }
        }
    }
}
