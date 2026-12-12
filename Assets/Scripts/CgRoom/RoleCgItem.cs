using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Unity.ProjectAuditor.Editor;
public class RoleCgItem : MonoBehaviour
{
    [SerializeField] private string roleName;
    [SerializeField] private TMP_Text txt_roleName;
    [Header("H回想")]
    [SerializeField] private GameObject hEventRoot;
    [SerializeField] private GameObject sexEventItemPrefab;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void Start()
    {
        txt_roleName.text = LanguageManager.GetText("T_" + roleName);
        GenerateSexEventItems(roleName);
    }

    private void GenerateSexEventItems(string role)
    {
        if (hEventRoot == null || sexEventItemPrefab == null ||
            !GameDataManager.H_Stages_Affinity.TryGetValue(role, out string[] stageIds) ||
            !System.Enum.TryParse(role, out RoleType roleType))
        {
            return;
        }

        foreach (string stageId in stageIds)
        {
            int separatorIndex = stageId.LastIndexOf('_');
            if (separatorIndex < 0 || !int.TryParse(stageId.Substring(separatorIndex + 1), out int unlockIndex))
            {
                continue;
            }

            GameObject itemObject = Instantiate(sexEventItemPrefab, hEventRoot.transform);
            SexEventItem item = itemObject.GetComponent<SexEventItem>();
            itemObject.transform.localScale = new Vector3(0.5f, 0.5f, 1);
            if (item == null)
            {
                Destroy(itemObject);
                continue;
            }

            bool isLocked = false;//!GameDataManager.unlocked_H_Stages.Contains(stageId);
            item.SetUp(isLocked, roleType, unlockIndex);
            itemObject.SetActive(true);
        }
    }
}
