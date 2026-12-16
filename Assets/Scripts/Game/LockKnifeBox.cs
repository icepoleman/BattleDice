using DG.Tweening;
using UnityEngine;

public class LockKnifeBox : MonoBehaviour
{
    const float FanMinAngle = 0f;
    const float FanMaxAngle = -50f;
    const float FanDuration = 0.4f;
    const float FanStagger = 0.04f;
    const float BobHeight = 20f;
    const float BobHalfDuration = 0.22f;
    const float BobRoundDelay = 1f;

    [SerializeField] private RectTransform[] rect_lockKnifeList;
    Vector2[] restAnchoredPositions;
    float[] bobOffsets;
    Sequence bobLoop;

    void Start()
    {
       // SetUp(6);
    }

    void OnDestroy()
    {
        if (bobLoop != null)
            bobLoop.Kill();
    }

    public void SetUp(int maxLockCount)
    {
        EnsureBobBuffers();
        ApplyFan(maxLockCount, true);
        StartBobLoop(maxLockCount);
    }

    public void UpdateLockKnife(int lockCount)
    {
        EnsureBobBuffers();
        ApplyVisibility(lockCount);
    }

    void ApplyVisibility(int lockCount)
    {
        if (rect_lockKnifeList == null || rect_lockKnifeList.Length == 0)
            return;

        int count = Mathf.Clamp(lockCount, 0, rect_lockKnifeList.Length);
        for (int i = 0; i < rect_lockKnifeList.Length; i++)
        {
            RectTransform knife = rect_lockKnifeList[i];
            if (knife == null)
                continue;

            bool visible = i < count;
            knife.gameObject.SetActive(visible);
            if (visible)
                ApplyBob(i);
        }
    }

    void ApplyFan(int lockCount, bool unfoldFromZero)
    {
        if (rect_lockKnifeList == null || rect_lockKnifeList.Length == 0)
            return;

        int count = Mathf.Clamp(lockCount, 0, rect_lockKnifeList.Length);
        for (int i = 0; i < rect_lockKnifeList.Length; i++)
        {
            RectTransform knife = rect_lockKnifeList[i];
            if (knife == null)
                continue;

            knife.DOKill(false);
            bool visible = i < count;
            bool wasVisible = knife.gameObject.activeSelf;
            knife.gameObject.SetActive(visible);
            if (!visible)
                continue;

            float targetZ = count <= 1
                ? FanMinAngle
                : Mathf.Lerp(FanMinAngle, FanMaxAngle, i / (float)(count - 1));
            if (unfoldFromZero || !wasVisible)
                knife.localRotation = Quaternion.identity;

            int knifeIndex = i;
            knife.DOLocalRotate(new Vector3(0f, 0f, targetZ), FanDuration)
                .SetEase(Ease.OutCubic)
                .SetDelay(i * FanStagger)
                .OnUpdate(() => ApplyBob(knifeIndex));
            ApplyBob(knifeIndex);
        }
    }

    void StartBobLoop(int lockCount)
    {
        /*if (bobLoop != null)
            bobLoop.Kill();

        int count = rect_lockKnifeList == null
            ? 0
            : Mathf.Clamp(lockCount, 0, rect_lockKnifeList.Length);
        for (int i = 0; i < bobOffsets.Length; i++)
        {
            bobOffsets[i] = 0f;
            ApplyBob(i);
        }
        if (count == 0)
            return;

        bobLoop = DOTween.Sequence().SetTarget(this);
        for (int i = 0; i < count; i++)
        {
            int knifeIndex = i;
            bobLoop.Append(TweenBob(knifeIndex, BobHeight).SetEase(Ease.OutQuad));
            bobLoop.Append(TweenBob(knifeIndex, 0f).SetEase(Ease.InQuad));
        }
        bobLoop.AppendInterval(BobRoundDelay);
        bobLoop.SetLoops(-1);*/
    }

    Tweener TweenBob(int knifeIndex, float targetOffset)
    {
        return DOTween.To(() => bobOffsets[knifeIndex], value =>
        {
            bobOffsets[knifeIndex] = value;
            ApplyBob(knifeIndex);
        }, targetOffset, BobHalfDuration);
    }

    void ApplyBob(int knifeIndex)
    {
        if (rect_lockKnifeList == null || knifeIndex < 0 || knifeIndex >= rect_lockKnifeList.Length)
            return;

        RectTransform knife = rect_lockKnifeList[knifeIndex];
        if (knife == null || restAnchoredPositions == null)
            return;

        Vector3 axis = knife.localRotation * Vector3.up;
        knife.anchoredPosition = restAnchoredPositions[knifeIndex] + new Vector2(axis.x, axis.y) * bobOffsets[knifeIndex];
    }

    void EnsureBobBuffers()
    {
        if (rect_lockKnifeList == null)
            return;
        if (restAnchoredPositions != null && restAnchoredPositions.Length == rect_lockKnifeList.Length)
            return;

        restAnchoredPositions = new Vector2[rect_lockKnifeList.Length];
        bobOffsets = new float[rect_lockKnifeList.Length];
        for (int i = 0; i < rect_lockKnifeList.Length; i++)
        {
            if (rect_lockKnifeList[i] != null)
                restAnchoredPositions[i] = rect_lockKnifeList[i].anchoredPosition;
        }
    }
}
