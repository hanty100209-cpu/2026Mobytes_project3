using System;
using _KTH.Sample_2._01_Scripts.Resources;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace _KTH.Sample_2._01_Scripts.Buildings
{
    public class BuildingConstruction : MonoBehaviour
    {
        [SerializeField] private Material _startMat;
        [SerializeField] private Material _defaultMat;

        private readonly int constructHash = Shader.PropertyToID("_Progress");
        private Collider2D _col;

        private SpriteRenderer _spriteRenderer;

        public Action OnComplete;

        private void Awake()
        {
            _spriteRenderer = transform.GetChild(1).GetComponent<SpriteRenderer>();
            _col = GetComponent<Collider2D>();
        }


        public void ShowBuilding()
        {
            ShowShader().Forget();
        }

        private async UniTask ShowShader()
        {
            _spriteRenderer.material = _startMat;
            if (TryGetComponent<ResourceGenerator>(out var generator))
                generator.enabled = false;
            _col.enabled = false;

            var time = 2f;
            float currentTime = 0;
            float percent = 0;

            while (percent < 1)
            {
                currentTime += Time.deltaTime * 2;
                percent = currentTime / time;
                var value = Mathf.Lerp(0f, 1f, percent);
                _spriteRenderer.material.SetFloat(constructHash, value);
                await UniTask.Yield();
            }

            _spriteRenderer.material.SetFloat(constructHash, 1f);
            EndShader();
        }

        private void EndShader()
        {
            _spriteRenderer.material = _defaultMat;
            if (TryGetComponent<ResourceGenerator>(out var generator))
                generator.enabled = true;
            _col.enabled = true;
            SoundManager.Instance.PlaySound(SoundType.BuildingPlaced);
            OnComplete?.Invoke();
        }
    }
}