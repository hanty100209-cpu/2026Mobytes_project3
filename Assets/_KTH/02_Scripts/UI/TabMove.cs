using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace _KTH._02_Scripts.UI
{
    public class TabMove : MonoBehaviour
    {
        [SerializeField] private ScrollRect innerScrollRect;
        [SerializeField] private float duration;
        
        private Coroutine transition;

        public void TransitionTo(int page)
        {
            if (transition != null)
                StopCoroutine(transition);
            transition = StartCoroutine(SlideCoroutine(page));
        }

        private IEnumerator SlideCoroutine(float target)
        {
            float start = innerScrollRect.horizontalNormalizedPosition;

            float elapsed = 0f;

            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                innerScrollRect.horizontalNormalizedPosition = Mathf.Lerp(start, target, elapsed / duration);
                yield return null;
            }
            
            innerScrollRect.horizontalNormalizedPosition = target;
            transition = null;
        }
    }
}