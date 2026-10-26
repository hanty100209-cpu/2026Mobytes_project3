using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace _KTH.Sample_1._02.Scripts.Modules.Feedback
{
    public class FeedbackPlayer : MonoBehaviour
    {
        private List<AbstractFeedback> _feedbackToPlay;

        private void Awake()
        {
            _feedbackToPlay = GetComponents<AbstractFeedback>().ToList();
        }

        public void PlayAllFeedback()
        {
            _feedbackToPlay.ForEach(feedback => feedback.CreateFeedback());
        }

        public void StopAllFeedback()
        {
            _feedbackToPlay.ForEach(feedback => feedback.FinishFeedback());
        }
    }
}