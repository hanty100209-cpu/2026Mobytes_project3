using Combat.Effects;
using _00_Scripts.Combat.PoolingSystem;
using _00_Scripts.Combat.PoolingSystem.Data;
using UnityEngine;

namespace Combat.FeedbackSystem
{
    public class PlayEffectFeedback : AbstractFeedback
    {
        [SerializeField] protected PoolItemSO effect;
        
        public override void CreateFeedback()
        {
            EffectPlayer effectPlayer = PoolManager.Instance.Pop(effect.ItemName) as EffectPlayer;
            effectPlayer?.SetPositionAndPlay(transform.position);
        }

        public override void FinishFeedback()
        {
            
        }
    }
}