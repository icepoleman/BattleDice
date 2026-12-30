using UnityEngine;
using Pathfinding;

/// <summary>
/// 走到出發當下記住的目標位置。和 AIPath、RichAI 或 AILerp 掛在同一個物件上。
/// 走路途中不更新目的地。到達後才看目標：位置變了就走向新位置，沒變就停著。
/// </summary>
public class Ghost : MonoBehaviour
{
    /// <summary>要追的物件。</summary>
    public Transform target;

    IAstarAI ai;
    Vector3 targetPos;
    bool hasTargetPos;

    const float PositionChangeThresholdSqr = 0.01f * 0.01f;

    void OnEnable()
    {
        ai = GetComponent<IAstarAI>();
    }

    void Update()
    {
        if (target == null || ai == null) return;

        if (!hasTargetPos)
        {
            MoveTo(target.position);
            return;
        }

        if (!HasFinishedMove()) return;

        if ((target.position - targetPos).sqrMagnitude <= PositionChangeThresholdSqr) return;

        MoveTo(target.position);
    }

    /// <summary>
    /// 這段路已經結束。reachedDestination 在目的地離網格或高度差太大時會一直是 false，
    /// 角色其實已經停在路徑終點，所以改看 reachedEndOfPath。
    /// </summary>
    bool HasFinishedMove()
    {
        if (ai.pathPending) return false;
        return ai.reachedEndOfPath || ai.reachedDestination || !ai.hasPath;
    }

    void MoveTo(Vector3 position)
    {
        targetPos = position;
        hasTargetPos = true;
        ai.destination = targetPos;
        ai.SearchPath();
    }
}
