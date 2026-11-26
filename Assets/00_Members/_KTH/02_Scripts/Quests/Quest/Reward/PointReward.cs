using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Quest/Reward/Point", fileName = "PointReward_")]
public class PointReward : Reward
{
    [SerializeField] private ResourceType resourceType;
    public ResourceType ResourceType => resourceType;
    
    public override void Give(Quest quest)
    {
        if (quest.CodeName == "Attendance" && quest.CurrentReward != this) return;
        ResourceManager.Instance.TryAddAndSaveResource(resourceType, Quantity);
        PlayerPrefs.SetInt("bonusScore", Quantity);
        PlayerPrefs.Save();
    }
}
