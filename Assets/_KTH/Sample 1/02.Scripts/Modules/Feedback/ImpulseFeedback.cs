using Unity.Cinemachine;
using UnityEngine;

namespace _KTH.Sample_1._02.Scripts.Modules.Feedback
{
    public class ImpulseFeedback : AbstractFeedback
    {
        [SerializeField] private Vector3 velocity;
        [SerializeField] private CinemachineImpulseSource impulser;

        public override void CreateFeedback()
        {
            impulser.GenerateImpulseWithVelocity(velocity);
        }

        public override void FinishFeedback()
        {
        }
    }
}