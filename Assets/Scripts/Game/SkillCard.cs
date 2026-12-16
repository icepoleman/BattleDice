using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System;
using TMPro;
using Spine;
using DG.Tweening;

public class SkillCard : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI text_skillTitle;
    [SerializeField] Toggle tog_skillChoose;
    ISkillData skillData;

    [Header("選中效果")]
    [SerializeField] BaseMouseEffect baseMouseEffect;

    [Header("技能icon")]
    [SerializeField] Image img_skillIcon;
    [SerializeField] Material selectMaterial;

    bool hasSkillData = false;

    public bool HasSkillData => hasSkillData;
    public bool CanBeSelected => hasSkillData && tog_skillChoose != null && tog_skillChoose.interactable;

    public async void SetData(ISkillData _skillData, ToggleGroup _toggleGroup = null)
    {
        hasSkillData = _skillData != null;
        if (!hasSkillData)
        {
            img_skillIcon.transform.parent.gameObject.SetActive(false);
            text_skillTitle.text = string.Empty;
            tog_skillChoose.group = _toggleGroup;
            tog_skillChoose.isOn = false;
            img_skillIcon.material = null;
            ApplyToggleScale(0.7f);
            return;
        }

        img_skillIcon.sprite = AtlasLoader.Instance.GetSkillSprite("skill_" + _skillData.skillID);
        img_skillIcon.transform.parent.gameObject.SetActive(true);
        img_skillIcon.SetNativeSize();
        skillData = _skillData;
        text_skillTitle.text = skillData.skillName;
        tog_skillChoose.group = _toggleGroup;
        tog_skillChoose.onValueChanged.RemoveAllListeners();
        tog_skillChoose.onValueChanged.AddListener((isOn) =>
        {
            if (!isOn)
            {
                img_skillIcon.material = null;
                ApplyToggleScale(0.7f);
                return;
            }
            AudioManager.Instance.PlaySFX("WA");
            img_skillIcon.material = selectMaterial;
            ApplyToggleScale(0.8f);
            EventCenter.Dispatch(GameEvent.EVENT_SELECT_SKILL, _skillData);
        });

        if (tog_skillChoose.isOn)
        {
            img_skillIcon.material = selectMaterial;
            ApplyToggleScale(0.7f);
        }
        else
        {
            img_skillIcon.material = null;
            ApplyToggleScale(0.7f);
        }
    }

    private void ApplyToggleScale(float targetScale)
    {

        transform.DOScale(Vector3.one * targetScale, 0.12f).SetEase(Ease.OutCubic);
    }

    public void SelectByShortcut()
    {
        if (!CanBeSelected)
        {
            return;
        }

        tog_skillChoose.isOn = true;
    }

    //開關卡片使用interactable
    public void SetInteractable(bool _isInteractable)
    {
        tog_skillChoose.interactable = _isInteractable;
        baseMouseEffect.EffectEnabled = _isInteractable;
    }
}
