using _KTH.Sample_1._02.Scripts.Modules.Effect;
using _KTH.Sample_1._02.Scripts.Modules.Pool;
using UnityEngine;

namespace _KTH.Sample_1._02.Scripts.Modules.Feedback
{
    public class PlayEffectFeedback : AbstractFeedback
    {
        [SerializeField] protected PoolItemSO effect;

        public override void CreateFeedback()
        {
            var effectPlayer = PoolManager.Instance.Pop(effect.ItemName) as EffectPlayer;
            effectPlayer?.SetPositionAndPlay(transform.position);
        }

        public override void FinishFeedback()
        {
        }
    }
}