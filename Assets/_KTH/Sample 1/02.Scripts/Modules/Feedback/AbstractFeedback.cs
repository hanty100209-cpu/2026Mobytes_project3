using UnityEngine;

namespace _KTH.Sample_1._02.Scripts.Modules.Feedback
{
    public abstract class AbstractFeedback : MonoBehaviour
    {
        private void OnDisable()
        {
            FinishFeedback();
        }

        public abstract void CreateFeedback();
        public abstract void FinishFeedback();
    }
}