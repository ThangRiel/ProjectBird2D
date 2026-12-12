using DG.Tweening;
using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private Vector3 offset = new(0f, 1.5f, -10f);
    [SerializeField] private float smoothTime = 0.15f;

    private Vector3 velocity;
    private Vector3 shakeOffset;
    private Tween shakeTween;

    private void LateUpdate()
    {
        if (target == null)
        {
            return;
        }

        Vector3 targetPosition = target.position + offset;
        Vector3 smoothed = Vector3.SmoothDamp(transform.position - shakeOffset, targetPosition, ref velocity, smoothTime);
        transform.position = smoothed + shakeOffset;
    }

    public void Shake(float duration = 0.2f, float strength = 0.25f, int vibrato = 18)
    {
        shakeTween?.Kill();
        shakeOffset = Vector3.zero;
        shakeTween = DOTween.Shake(() => shakeOffset, x => shakeOffset = x, duration, strength, vibrato, 90f, true)
            .SetUpdate(true)
            .SetLink(gameObject)
            .OnKill(() => shakeOffset = Vector3.zero);
    }
}