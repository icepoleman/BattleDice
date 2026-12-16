using UnityEngine;
using UnityEngine.UI;

public enum GearBtnState
{
    Idle,
    Rolling,
    Off
}

public class RollGear : MonoBehaviour
{
    [SerializeField] Image img_rollDiceCount;
    [SerializeField] Button btn_roll;
    [SerializeField] RectTransform rect_roll;
    [SerializeField] RectTransform rect_light;
    [SerializeField] float rollSpeed = 60f;
    [SerializeField] CanvasGroup canvasGroup;
    GearBtnState currentState = GearBtnState.Idle;
    float rollAngle;

    void Update()
    {


        rollAngle = Mathf.Repeat(rollAngle + rollSpeed * Time.deltaTime, 360f);
        rect_roll.localRotation = Quaternion.Euler(0f, 0f, -rollAngle);

        rect_light.localRotation = Quaternion.Euler(0f, 0f, rollAngle);
    }
}
