using UnityEngine;
using DG.Tweening;

public class UIPanelPopup : MonoBehaviour
{
    [Header("Animation Settings")]
    public float duration = 0.4f;
    public float startScale = 0.5f;
    public Ease easeIn = Ease.OutBack;
    public Ease easeOut = Ease.InBack;

    private Vector3 originalScale;

    void Awake()
    {
        originalScale = transform.localScale;
    }

    void OnEnable()
    {
        // Reset to start scale
        transform.localScale = originalScale * startScale;

        // Animate to full size
        transform.DOScale(originalScale, duration).SetEase(easeIn);
    }

    /// <summary>
    /// Call this function from your Back Button
    /// </summary>
    public void ClosePanel()
    {
        transform.DOScale(originalScale * startScale, duration)
            .SetEase(easeOut)
            .OnComplete(() =>
            {
                gameObject.SetActive(false);
            });
    }
}
