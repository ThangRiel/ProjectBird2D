using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class HealthManager : MonoBehaviour
{
    public int maxHealth = 4;
    private int currentHealth;

    public Image[] hearts; // Mảng chứa các UI Image trái tim
    public Sprite fullHeart;  // Kéo hình trái tim đầy vào đây
    public Sprite bigerHeart;
    public Sprite emptyHeart; // Kéo hình trái tim rỗng vào đây

    public bool isImmortal = false; //* bất tử để test game, game khó với cả dev =))

    void Start()
    {
        currentHealth = maxHealth;
        UpdateHeartsUI();
    }

    public void TakeDamage(int damage)
    {
        if (currentHealth <= 0 || isImmortal) return;

        currentHealth -= damage;
        UpdateHeartsUI();
        ShakeCamera(0.2f, 0.25f);

        if (currentHealth <= 0)
        {
            GameOver();
        }
    }

    private void ShakeCamera(float duration, float strength)
    {
        Camera mainCam = Camera.main;
        if (mainCam == null) return;

        CameraFollow follow = mainCam.GetComponent<CameraFollow>();
        if (follow != null && follow.enabled)
        {
            follow.Shake(duration, strength);
        }
        else
        {
            mainCam.transform.DOKill(true);
            mainCam.transform.DOShakePosition(duration, new Vector3(strength, strength, 0f), 18)
                .SetUpdate(true)
                .SetLink(mainCam.gameObject);
        }
    }

    void UpdateHeartsUI()
    {
        
        for (int i = 0; i < hearts.Length; i++)
        {
            if (i < currentHealth)
            {
                hearts[i].sprite = fullHeart; // Hiện tim đầy
            }
            else
            {
                hearts[i].sprite = emptyHeart; // Đổi thành tim rỗng
            }
        }
    }

    public void SyncHealth(int lHealth, int lMaxHealth)
    {
        // Tính toán số máu tương ứng trên UI
        float percentage = (float)lHealth / lMaxHealth;
        currentHealth = Mathf.CeilToInt(percentage * maxHealth);
        UpdateHeartsUI();
    }

    // ! Đã chỉnh sửa
    void GameOver()
    {
        // 1. Dừng Bird
        RunAndFly player = GetComponent<RunAndFly>();
        if (player != null)
        {
            player.Die();
            return;
        }

        // 2. Delay 1 giây rồi hiện Game Over UI
        StartCoroutine(ShowGameOverAfterDelay(1f));
    }

    System.Collections.IEnumerator ShowGameOverAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        GameManager gm = FindAnyObjectByType<GameManager>();
        if (gm != null) gm.GameOver();
    }

}