using UnityEngine;

namespace QuestModule.QuestConditions
{
    public abstract class QuestCondition : ScriptableObject
    {
        [SerializeField] private string description;
        public abstract bool IsPass(Quest quest);
    }
}