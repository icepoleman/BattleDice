using System.Collections.Generic;
using UnityEngine;

public class RoleEventData
{
    public string[] allSpEventNames;
    public string[] allNormalEventNames;
}

public static class AffinityEventConfig
{
    readonly static Dictionary<string, RoleEventData> _eventDataMap = new Dictionary<string, RoleEventData>
    {
        ["JailerGirl"] = new RoleEventData
        {
            allSpEventNames = new[] { "Affinity_JailerGirl_11", "Affinity_JailerGirl_12", "Affinity_JailerGirl_13", "Affinity_JailerGirl_14", "Affinity_JailerGirl_15", "Affinity_JailerGirl_16" },
            allNormalEventNames = new[] { "Affinity_JailerGirl_1", "Affinity_JailerGirl_2", "Affinity_JailerGirl_3" }
        },
        ["Witch"] = new RoleEventData
        {
            allSpEventNames = new[] { "Affinity_Witch_11", "Affinity_Witch_12", "Affinity_Witch_13", "Affinity_Witch_14", "Affinity_Witch_15", "Affinity_Witch_16" },
            allNormalEventNames = new[] { "Affinity_Witch_1", "Affinity_Witch_2" }
        },
        ["WolfGirl"] = new RoleEventData
        {
            allSpEventNames = new[] { "Affinity_JailerGirl_11", "Affinity_JailerGirl_12", "Affinity_JailerGirl_13", "Affinity_JailerGirl_14" },
            allNormalEventNames = new[] { "Affinity_WolfGirl_1" }
        },
        ["Idol"] = new RoleEventData
        {
            allSpEventNames = new[] { "Affinity_JailerGirl_11", "Affinity_JailerGirl_12", "Affinity_JailerGirl_13", "Affinity_JailerGirl_14" },
            allNormalEventNames = null
        },
    };

    public static RoleEventData GetRoleEventData(string role)
    {
        if (_eventDataMap.TryGetValue(role, out var data))
            return data;

        Debug.LogWarning($"未知的角色ID: {role}，返回空事件資料");
        return new RoleEventData { allSpEventNames = new string[0], allNormalEventNames = new string[0] };
    }
}
