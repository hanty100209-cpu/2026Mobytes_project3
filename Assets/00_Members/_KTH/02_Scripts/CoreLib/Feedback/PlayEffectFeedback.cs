using _00_Members._KTH._02_Scripts.CoreLib.Pool;
using _KTH._02_Scripts.CoreLib.Effect;
using _KTH._02_Scripts.CoreLib.Pool;
using UnityEngine;

namespace _KTH._02_Scripts.CoreLib.Feedback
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