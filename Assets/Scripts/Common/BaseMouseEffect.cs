using UnityEngine;
using UnityEngine.EventSystems;

public class BaseMouseEffect : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
{
    [Header("Scale Settings")]
    [SerializeField] private float hoverScaleMultiplier = 1.08f;
    [SerializeField] private float pressedScaleMultiplier = 0.92f;
    [SerializeField] private float lerpSpeed = 14f;

    [Header("State")]
    [SerializeField] private bool effectEnabled = true;

    [Header("Sound")]
    [SerializeField] private string Sound_OnMouse;
    [SerializeField] private string Sound_Click;

    [Header("Bounce Settings")]
    [SerializeField] private float bounceDuration = 0.14f;
    [SerializeField] private float bounceOvershoot = 0.06f;

    [Header("Floating Settings")]
    [SerializeField] private bool floatingEnabled;
    [SerializeField] private float floatingAmplitude = 8f;
    [SerializeField] private float floatingSpeed = 1f;

    [Header("Rotation Settings")]
    [SerializeField] private bool rotationEnabled;
    [SerializeField] private float rotationAmplitude = 8f;
    [SerializeField] private float rotationSpeed = 1f;
    [SerializeField] private float rotationLerpSpeed = 8f;

    private Transform scaleTarget;
    private RectTransform rectTransform;
    private Vector3 originalScale;
    private Vector3 targetScale;
    private Quaternion originalLocalRotation;
    private Vector2 originalAnchoredPosition;
    private float floatingTime;
    private float rotationTime;
    private float currentRotationOffset;
    private bool isPointerOver;
    private bool hasAppliedFloatingOffset;
    private bool hasAppliedRotationOffset;
    private bool isPressed;
    private bool isBouncing;
    private Coroutine bounceRoutine;

    public bool EffectEnabled
    {
        get => effectEnabled;
        set => SetEffectEnabled(value);
    }

    private void Awake()
    {
        rectTransform = transform as RectTransform;
        if (rectTransform == null)
        {
            Debug.LogWarning($"{nameof(BaseMouseEffect)} should be used on UI objects with RectTransform.", this);
        }

        scaleTarget = rectTransform != null ? rectTransform : transform;
        originalScale = scaleTarget.localScale;
        targetScale = originalScale;
        originalLocalRotation = transform.localRotation;
        originalAnchoredPosition = rectTransform != null ? rectTransform.anchoredPosition : Vector2.zero;
    }

    private void OnEnable()
    {
        scaleTarget.localScale = originalScale;
        transform.localRotation = originalLocalRotation;
        targetScale = originalScale;
        isPressed = false;
        isBouncing = false;
        isPointerOver = false;
        floatingTime = 0f;
        rotationTime = 0f;
        currentRotationOffset = 0f;
        hasAppliedRotationOffset = false;
        if (hasAppliedFloatingOffset && rectTransform != null)
        {
            Vector2 position = rectTransform.anchoredPosition;
            position.y = originalAnchoredPosition.y;
            rectTransform.anchoredPosition = position;
            hasAppliedFloatingOffset = false;
        }
    }

    private void Update()
    {
        if (!effectEnabled)
        {
            UpdateFloating();
            UpdateRotation();
            return;
        }

        if (isPressed && Input.GetMouseButtonUp(0))
        {
            HandleMouseUp();
        }

        if (!isBouncing)
        {
            scaleTarget.localScale = Vector3.Lerp(scaleTarget.localScale, targetScale, Time.deltaTime * lerpSpeed);
        }

        UpdateFloating();
        UpdateRotation();
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        isPointerOver = true;
        if (!effectEnabled)
        {
            return;
        }

        if (isPressed)
        {
            return;
        }

        if (!string.IsNullOrEmpty(Sound_OnMouse))
        {
            AudioManager.Instance.PlaySFX(Sound_OnMouse);
        }

        SetTargetScale(hoverScaleMultiplier);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        isPointerOver = false;
        if (!effectEnabled)
        {
            return;
        }

        if (isPressed)
        {
            return;
        }

        SetTargetScale(1f);
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (!effectEnabled)
        {
            return;
        }

        isPressed = true;
        if (!string.IsNullOrEmpty(Sound_Click))
        {
            AudioManager.Instance.PlaySFX(Sound_Click);
        }

        SetTargetScale(pressedScaleMultiplier);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (!effectEnabled)
        {
            return;
        }

        HandleMouseUp();
    }

    private void HandleMouseUp()
    {
        if (!isPressed)
        {
            return;
        }

        isPressed = false;
        StartBounceToOriginal();
    }

    private void StartBounceToOriginal()
    {
        if (bounceRoutine != null)
        {
            StopCoroutine(bounceRoutine);
        }

        bounceRoutine = StartCoroutine(BounceToOriginal());
    }

    public void SetEffectEnabled(bool enabled)
    {
        if (effectEnabled == enabled)
        {
            return;
        }

        effectEnabled = enabled;

        if (!effectEnabled)
        {
            StopBounce();
            isPressed = false;
            targetScale = originalScale;
            scaleTarget.localScale = originalScale;
        }
    }

    private void StopBounce()
    {
        if (bounceRoutine != null)
        {
            StopCoroutine(bounceRoutine);
            bounceRoutine = null;
        }

        isBouncing = false;
    }

    private System.Collections.IEnumerator BounceToOriginal()
    {
        isBouncing = true;

        Vector3 from = scaleTarget.localScale;
        Vector3 overshoot = originalScale * (1f + bounceOvershoot);

        float half = Mathf.Max(0.01f, bounceDuration * 0.5f);
        float timer = 0f;

        while (timer < half)
        {
            timer += Time.deltaTime;
            float t = Mathf.Clamp01(timer / half);
            float eased = 1f - Mathf.Pow(1f - t, 3f);
            scaleTarget.localScale = Vector3.LerpUnclamped(from, overshoot, eased);
            yield return null;
        }

        timer = 0f;
        while (timer < half)
        {
            timer += Time.deltaTime;
            float t = Mathf.Clamp01(timer / half);
            float eased = 1f - Mathf.Pow(1f - t, 3f);
            scaleTarget.localScale = Vector3.LerpUnclamped(overshoot, originalScale, eased);
            yield return null;
        }

        scaleTarget.localScale = originalScale;
        targetScale = originalScale;
        isBouncing = false;
        bounceRoutine = null;
    }

    private void SetTargetScale(float multiplier)
    {
        targetScale = originalScale * multiplier;
    }

    private void UpdateFloating()
    {
        if (rectTransform == null)
        {
            return;
        }

        if (!floatingEnabled)
        {
            if (hasAppliedFloatingOffset)
            {
                Vector2 pos = rectTransform.anchoredPosition;
                pos.y = originalAnchoredPosition.y;
                rectTransform.anchoredPosition = pos;
                hasAppliedFloatingOffset = false;
            }

            return;
        }

        if (!isPointerOver)
        {
            floatingTime += Time.deltaTime;
        }

        Vector2 position = rectTransform.anchoredPosition;
        position.y = originalAnchoredPosition.y + Mathf.Sin(floatingTime * floatingSpeed) * floatingAmplitude;
        rectTransform.anchoredPosition = position;
        hasAppliedFloatingOffset = true;
    }

    private void UpdateRotation()
    {
        if (!rotationEnabled)
        {
            if (hasAppliedRotationOffset)
            {
                transform.localRotation = originalLocalRotation;
                currentRotationOffset = 0f;
                hasAppliedRotationOffset = false;
            }

            return;
        }

        if (!isPointerOver)
        {
            rotationTime += Time.deltaTime;
        }

        float targetOffset = isPointerOver
            ? 0f
            : Mathf.Sin(rotationTime * rotationSpeed) * rotationAmplitude;
        currentRotationOffset = Mathf.LerpAngle(
            currentRotationOffset,
            targetOffset,
            Time.deltaTime * rotationLerpSpeed);
        transform.localRotation = originalLocalRotation * Quaternion.Euler(0f, 0f, currentRotationOffset);
        hasAppliedRotationOffset = true;
    }
}
