using UnityEngine;
using DG.Tweening; // make sure DOTween is imported

public class UIButtonBreathing : MonoBehaviour
{
    [Header("Breathing Settings")]
    public float scaleAmount = 1.1f;   // how big it grows
    public float duration = 0.6f;      // time to scale up or down

    void Start()
    {
        // Save original scale
        Vector3 originalScale = transform.localScale;

        // Create a looping tween (scale up & down forever)
        transform.DOScale(originalScale * scaleAmount, duration)
        .SetLoops(-1, LoopType.Yoyo)
                 .SetEase(Ease.InOutSine);
    }
}
