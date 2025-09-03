using UnityEngine;
using System.Collections;
using UnityEngine.UI;

[RequireComponent(typeof(Collider))]
public class PlayerController : MonoBehaviour
{
    [Header("Jump Button Limit")]
    public Button jumpButton;       // Assign in Inspector
    public int maxJumpUses = 3;
    public float cooldownTime = 20f;
    private int currentJumpUses;

    [Range(3, 7)] public int noOfLanes = 3;
    public float laneSpacing = 2.0f;
    [SerializeField] float moveSmooth = 15f;

    private int PresentLane;
    private float targetX;

    [Header("Jump Settings")]
    public float jumpHeight = 2f;
    public float jumpDuration = 0.5f;
    private bool isJumping = false;
    private Coroutine jumpRoutine;

    [Header("UI")]
    public Slider jumpCooldownSlider;

    [Header("Destroy Mode")]
    public Button destroyButton;
    public float destroyDuration = 5f;
    public float destroyCooldown = 20f;
    public Slider destroySlider;       // assign in Inspector

    private bool destroyModeActive = false;
    [Header("Destroy Mode Effects")]
    public GameObject[] destroyTrailObjects;  // assign in Inspector
    private void ToggleDestroyTrails(bool enable)
    {
        if (destroyTrailObjects == null) return;

        foreach (var obj in destroyTrailObjects)
        {
            if (obj != null)
                obj.SetActive(enable);
        }
    }

    public void ActivateDestroyMode()
    {
        if (destroyModeActive || destroyButton.interactable == false) return;
        StartCoroutine(DestroyModeRoutine());
    }

    private IEnumerator DestroyModeRoutine()
    {
        destroyModeActive = true;

        if (destroyButton != null)
            destroyButton.interactable = false;

        // ✅ Turn ON trail objects
        ToggleDestroyTrails(true);

        // ===== Active Duration =====
        float elapsed = 0f;
        while (elapsed < destroyDuration)
        {
            elapsed += Time.deltaTime;
            if (destroySlider != null)
                destroySlider.value = 1f - (elapsed / destroyDuration);
            yield return null;
        }
        if (destroySlider != null)
            destroySlider.value = 0f;

        destroyModeActive = false;

        // ✅ Turn OFF trail objects
        ToggleDestroyTrails(false);

        // ===== Cooldown =====
        elapsed = 0f;
        while (elapsed < destroyCooldown)
        {
            elapsed += Time.deltaTime;
            if (destroySlider != null)
                destroySlider.value = elapsed / destroyCooldown;
            yield return null;
        }
        if (destroySlider != null)
            destroySlider.value = 1f;

        if (destroyButton != null)
            destroyButton.interactable = true;
    }



    // ========================= Jump Button =========================
    public void JumpButtonPressed()
    {
        if (GameManager.Instance.CurrentState != GameManager.State.Running)
            return;

        if (!isJumping)
        {
            currentJumpUses++;
            if (jumpCooldownSlider != null)
            {
                float fraction = 1f - (float)currentJumpUses / maxJumpUses;
                jumpCooldownSlider.value = fraction;
            }

            if (currentJumpUses >= maxJumpUses && jumpButton != null)
            {
                jumpButton.interactable = false;
                StartCoroutine(ResetJumpButtonAfterCooldown());
            }

            jumpRoutine = StartCoroutine(JumpRoutine());
        }
    }

    private IEnumerator JumpRoutine()
    {
        isJumping = true;
        Vector3 startPos = transform.position;

        float elapsed = 0f;
        while (elapsed < jumpDuration)
        {
            elapsed += Time.deltaTime;
            float normalizedTime = elapsed / jumpDuration;
            float height = Mathf.Sin(normalizedTime * Mathf.PI) * jumpHeight;

            transform.position = new Vector3(startPos.x, startPos.y + height, startPos.z);
            yield return null;
        }

        transform.position = startPos;
        isJumping = false;
    }

    private IEnumerator ResetJumpButtonAfterCooldown()
    {
        float elapsed = 0f;
        while (elapsed < cooldownTime)
        {
            elapsed += Time.deltaTime;
            if (jumpCooldownSlider != null)
                jumpCooldownSlider.value = elapsed / cooldownTime;
            yield return null;
        }

        currentJumpUses = 0;
        if (jumpButton != null)
            jumpButton.interactable = true;

        if (jumpCooldownSlider != null)
            jumpCooldownSlider.value = 1f; // force exact full

    }

    // ========================= Core Movement =========================
    void Start()
    {
        currentJumpUses = 0;

        if (jumpCooldownSlider != null) jumpCooldownSlider.value = 1f;
        if (destroySlider != null) destroySlider.value = 1f;

        PresentLane = noOfLanes / 2;
        SetLane(PresentLane, true);
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Obstacle") || other.CompareTag("StaticObstacle"))
        {
            if (destroyModeActive)
            {
                Rigidbody rb = other.attachedRigidbody;
                if (rb == null) rb = other.gameObject.AddComponent<Rigidbody>();

                rb.isKinematic = false;
                rb.useGravity = false;
                rb.AddForce(Vector3.up * 300f + Vector3.back * 500f);

                Destroy(other.gameObject, 2f);
            }
            else
            {
                GameManager.Instance.GameOver();
            }
        }
    }

    void Update()
    {
        if (GameManager.Instance.CurrentState != GameManager.State.Running)
            return;

        Vector3 targetPos = new Vector3(targetX, transform.position.y, transform.position.z);
        transform.position = Vector3.Lerp(transform.position, targetPos, Time.deltaTime * moveSmooth);
    }

    void LaneLeft() => SetLane(PresentLane - 1);
    void LaneRight() => SetLane(PresentLane + 1);

    void SetLane(int lane, bool instant = false)
    {
        PresentLane = Mathf.Clamp(lane, 0, noOfLanes - 1);
        targetX = LaneToX(PresentLane);

        if (instant)
            transform.position = new Vector3(targetX, transform.position.y, transform.position.z);
    }

    float LaneToX(int laneIndex)
    {
        float start = -((noOfLanes - 1) * 0.5f) * laneSpacing;
        return start + laneIndex * laneSpacing;
    }

    void OnEnable()
    {
        Inputnew.OnSwipeLeft += LaneLeft;
        Inputnew.OnSwipeRight += LaneRight;
    }

    void OnDisable()
    {
        Inputnew.OnSwipeLeft -= LaneLeft;
        Inputnew.OnSwipeRight -= LaneRight;
    }
}
