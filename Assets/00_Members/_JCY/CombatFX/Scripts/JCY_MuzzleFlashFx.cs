using UnityEngine;

namespace JCY.CombatFX
{
    /// <summary>발사 순간 무기 끝 섬광 하나. JCY_BasicAttackFx 가 만들어서 재사용한다.</summary>
    public class JCY_MuzzleFlashFx : MonoBehaviour
    {
        private static readonly int Ramp4Id = Shader.PropertyToID("_Ramp4");
        private static readonly int Ramp5Id = Shader.PropertyToID("_Ramp5");
        private static readonly int Ramp6Id = Shader.PropertyToID("_Ramp6");
        private static readonly int CoreId = Shader.PropertyToID("_Core");
        private static readonly int AgeId = Shader.PropertyToID("_Age");
        private static readonly int FlashSizeId = Shader.PropertyToID("_FlashSize");
        private static readonly int SizePxId = Shader.PropertyToID("_SizePx");

        // 사이트 값: 0.1초 동안 보이고, 그 사이 섬광 진행도는 0 -> 0.9
        private const float Life = 0.1f;
        private const float AgeScale = 2.8f / 0.31f;

        private MeshRenderer _renderer;
        private MaterialPropertyBlock _block;
        private float _age;

        public bool IsPlaying { get; private set; }

        public void Init(MeshRenderer meshRenderer)
        {
            _renderer = meshRenderer;
            _block = new MaterialPropertyBlock();
        }

        /// <param name="flashSizePx">섬광 크기(연출 픽셀). 평타 4, 스킬 7.</param>
        public void Play(Vector3 position, string tone, float flashSizePx = 4f)
        {
            var ramp = JCY_CombatFxPalette.Ramp(tone);
            float size = Mathf.Ceil(Mathf.Max(flashSizePx * 2f, 4f + flashSizePx * 2f) + 1f) * 2f;
            float ppu = JCY_CombatFxPalette.FxPixelsPerUnit;

            transform.position = JCY_CombatFxPalette.Snap(position);
            transform.localScale = new Vector3(size / ppu, size / ppu, 1f);

            _renderer.GetPropertyBlock(_block);
            _block.SetColor(Ramp4Id, ramp[4]);
            _block.SetColor(Ramp5Id, ramp[5]);
            _block.SetColor(Ramp6Id, ramp[6]);
            _block.SetColor(CoreId, JCY_CombatFxPalette.CoreWhite);
            _block.SetFloat(FlashSizeId, flashSizePx);
            _block.SetFloat(SizePxId, size);
            _block.SetFloat(AgeId, 0f);
            _renderer.SetPropertyBlock(_block);

            _age = 0f;
            IsPlaying = true;
            gameObject.SetActive(true);
        }

        private void Update()
        {
            if (!IsPlaying) return;
            _age += Time.deltaTime;
            if (_age >= Life)
            {
                IsPlaying = false;
                gameObject.SetActive(false);
                return;
            }
            _renderer.GetPropertyBlock(_block);
            _block.SetFloat(AgeId, _age * AgeScale);
            _renderer.SetPropertyBlock(_block);
        }
    }
}
