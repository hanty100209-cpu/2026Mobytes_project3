using UnityEngine;

namespace _KTH.Sample_1._02.Scripts.Modules.Quest.Rewards
{
    public abstract class Reward : ScriptableObject
    {
        [SerializeField] private Sprite icon;
        [SerializeField] private string description;
        [SerializeField] private int quantity;

        public Sprite Icon => icon;
        public string Description => description;
        public int Quantity => quantity;

        public abstract void Give(Quest quest);
    }
}