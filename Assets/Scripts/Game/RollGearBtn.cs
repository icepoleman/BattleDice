using UnityEngine;
using UnityEngine.UI;

public enum GearState
{
    Idle,
    Off
}

public class RollGearBtn : MonoBehaviour
{
    [SerializeField] RectTransform rect_roll;
    [SerializeField] RectTransform rect_light;
    [SerializeField] float rollSpeed = 60f;
    [SerializeField] CanvasGroup canvasGroup;
    [SerializeField] float triggerBoost = 180f;
    [SerializeField] float speedChangeRate = 360f;
    [SerializeField] float boostFadeRate = 180f;
    public GearState currentState = GearState.Idle;
    float rollAngle;
    float currentSpeed;
    float currentBoost;

    void Awake()
    {
        currentSpeed = currentState == GearState.Idle ? rollSpeed : 0f;
    }

    void Update()
    {
        if(Input.GetKeyDown(KeyCode.Space))
        {
            RollTrigger();
        }
        currentBoost = Mathf.MoveTowards(currentBoost, 0f, boostFadeRate * Time.deltaTime);
        float targetSpeed = (currentState == GearState.Idle ? rollSpeed : 0f) + currentBoost;
        currentSpeed = Mathf.MoveTowards(currentSpeed, targetSpeed, speedChangeRate * Time.deltaTime);

        rollAngle = Mathf.Repeat(rollAngle + currentSpeed * Time.deltaTime, 360f);
        rect_roll.localRotation = Quaternion.Euler(0f, 0f, -rollAngle);
        rect_light.localRotation = Quaternion.Euler(0f, 0f, rollAngle);
    }

    public void SetState(GearState state)
    {
        currentState = state;
    }

    public void RollTrigger()
    {
        currentBoost = triggerBoost;
    }
}
