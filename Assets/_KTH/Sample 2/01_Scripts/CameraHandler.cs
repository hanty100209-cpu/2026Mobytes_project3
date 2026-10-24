using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;

namespace _KTH.Sample_2._01_Scripts
{
    public class CameraHandler : MonoBehaviour
    {
        [SerializeField] private float _scrollSpeed = 1f;
        [SerializeField] private float _minOrthoSize = 10f, _maxOrthoSize = 30f;

        private float _orthoSize, _targetSize;

        // 줌인 줌 아웃
        private CinemachineCamera cam;

        private void Awake()
        {
            cam = GetComponent<CinemachineCamera>();
            _orthoSize = cam.Lens.OrthographicSize;
            _targetSize = _orthoSize;
        }

        private void Update()
        {
            Zoom();
        }

        private void Zoom()
        {
            _targetSize -= Mouse.current.scroll.ReadValue().y * _scrollSpeed;
            _targetSize = Mathf.Clamp(_targetSize, _minOrthoSize, _maxOrthoSize);

            _orthoSize = Mathf.Lerp(_orthoSize, _targetSize, Time.deltaTime * 5f);
            cam.Lens.OrthographicSize = _orthoSize;
        }
    }
}