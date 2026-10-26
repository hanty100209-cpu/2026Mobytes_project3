using UnityEngine;

namespace _KTH.Sample_1._02.Scripts.Modules.Quest.Conditions
{
    public abstract class QuestCondition : ScriptableObject
    {
        [SerializeField] private string description;
        public abstract bool IsPass(Quest quest);
    }
}