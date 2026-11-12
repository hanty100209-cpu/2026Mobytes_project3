using UnityEngine;

namespace _KTH._02_Scripts.CoreLib.Feedback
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