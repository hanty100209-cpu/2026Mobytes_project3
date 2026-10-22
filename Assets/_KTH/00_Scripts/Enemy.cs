using System.Collections;
using UnityEngine;

namespace _00_Scripts
{
    public class Enemy : MonoBehaviour
    {
        private Transform[] wayPoints;
        private int _wayPointCount;
        private int _currentIndex;
        [SerializeField] private float duration;
        private float percent;
        
        public int CurrentIndex => _currentIndex;
        public float Percent => percent;

        public void SetUp(Transform[] _wayPoints)
        {
            _wayPointCount = _wayPoints.Length;
            wayPoints = new Transform[_wayPointCount];
            wayPoints = _wayPoints;
            
            transform.position = wayPoints[_currentIndex].position;
            _currentIndex++;

            StartCoroutine(ProcessTask());
        }

        private IEnumerator ProcessTask()
        {
            while (true)
            {
                yield return StartCoroutine(MoveToB(transform.position, wayPoints[_currentIndex].position));

                if (_currentIndex < wayPoints.Length - 1)
                    _currentIndex++;
                else
                {
                    Destroy(gameObject);
                    break;
                }
            }
        }

        private IEnumerator MoveToB(Vector3 start, Vector3 end)
        {
            percent = 0;
            float moveTime = Vector3.Distance(start, end) * duration;

            while (percent < 1)
            {
                percent += Time.deltaTime / moveTime;
                transform.position = Vector3.Lerp(start, end, percent);
                yield return null;
            }
        }
    }
}