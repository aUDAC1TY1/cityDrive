using UnityEngine;
using System;

public class Inputnew : MonoBehaviour
{
    public static event Action OnSwipeLeft;
    public static event Action OnSwipeRight;
    public static event Action OnTap;


    [Tooltip("Minimum horizontal movement (in pixels) to count as a swipe.")]
    [SerializeField] float minSwipePixels = 50f;

    Vector2 startPos;
    bool tracking;

    void Update()
    {
#if UNITY_EDITOR
        // ---- Editor (mouse) ----
        if (UnityEngine.Input.GetMouseButtonDown(0))
        {
            startPos = UnityEngine.Input.mousePosition;
            tracking = true;
        }

        if (UnityEngine.Input.GetMouseButtonUp(0) && tracking)
        {
            HandleSwipe(UnityEngine.Input.mousePosition);
            tracking = false;
        }

#else
        // ---- Mobile (touch) ----
        if (Input.touchCount > 0)
        {
            var t = Input.GetTouch(0);

            if (t.phase == TouchPhase.Began)
            {
                startPos = t.position;
                tracking = true;
            }

            if (t.phase == TouchPhase.Ended && tracking)
            {
                HandleSwipe(t.position);
                tracking = false;
            }
        }
#endif
    }

    void HandleSwipe(Vector2 endPos)
    {
        Vector2 delta = endPos - startPos;

        // Tiny movement → tap
        if (delta.magnitude < minSwipePixels)
        {
            OnTap?.Invoke();
            return;
        }

        // Horizontal swipe detection only (one event per swipe)
        if (Mathf.Abs(delta.x) > Mathf.Abs(delta.y))
        {
            if (delta.x > 0) OnSwipeRight?.Invoke();
            else OnSwipeLeft?.Invoke();
        }
        else
        {
            OnTap?.Invoke(); // vertical swipes still count as taps
        }
    }
}
