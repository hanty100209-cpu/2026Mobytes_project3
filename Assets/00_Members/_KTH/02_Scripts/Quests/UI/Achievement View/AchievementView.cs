using System.Collections;
using System.Collections.Generic;
using _KTH._02_Scripts.Quests;
using UnityEngine;

public class AchievementView : MonoBehaviour
{
    [SerializeField]
    private RectTransform achievementGroup;
    [SerializeField]
    private AchievementDetailView achievementDetailViewPrefab;

    [SerializeField] private ResourceManager shopResourceManager;
    [SerializeField] private QuestListUI listTemplate;

    private void Start()
    {
        var questSystem = QuestSystem.Instance;
        CreateDetailViews(questSystem.ActiveAchievements);
        CreateDetailViews(questSystem.CompletedAchievements);
    }

    private void CreateDetailViews(IReadOnlyList<Quest> achievements)
    {
        foreach (var achievement in achievements)
        {
            var row = Instantiate(listTemplate, achievementGroup);
            row.SetUp(achievement);
        }
    }
    

    private bool TryGiveReward(Reward reward)
    {
        return reward is PointReward point &&
               shopResourceManager != null &&
               shopResourceManager.TryAddAndSaveResource(point.ResourceType, point.Quantity);
    }
}
