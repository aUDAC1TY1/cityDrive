using UnityEngine;
using DG.Tweening;   // Make sure you have DOTween installed

public class CameraSwitcher : MonoBehaviour
{
    private Vector3 originalPos;
    private Quaternion originalRot;
    private bool saved = false;

    // Target values you want
    private Vector3 targetPos = new Vector3(3.51f, 2.48f, -2.04f);
    private Vector3 targetRot = new Vector3(25.96f, -61.3f, 2.4f);

    public float transitionDuration = 1f; // time for smooth move

    // Call this on first button click
    public void SwitchToTarget()
    {
        Camera cam = Camera.main;
        if (cam == null) return;

        if (!saved)
        {
            // Store original once
            originalPos = cam.transform.position;
            originalRot = cam.transform.rotation;
            saved = true;
        }

        // Move & rotate smoothly with DOTween
        cam.transform.DOMove(targetPos, transitionDuration);
        cam.transform.DORotate(targetRot, transitionDuration);
    }

    // Call this on second button click
    public void SwitchBack()
    {
        if (!saved) return; // nothing stored yet

        Camera cam = Camera.main;
        if (cam == null) return;

        cam.transform.DOMove(originalPos, transitionDuration);
        cam.transform.DORotateQuaternion(originalRot, transitionDuration);
    }
}
