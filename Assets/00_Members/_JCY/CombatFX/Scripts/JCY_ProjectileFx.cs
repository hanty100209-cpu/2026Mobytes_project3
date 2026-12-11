using System;
using UnityEngine;

namespace JCY.CombatFX
{
    /// <summary>
    /// 날아가는 발사체 하나. JCY_BasicAttackFx 가 만들어서 재사용한다.
    /// 쿼드는 회전하지 않고, 머리 끝 위치를 따라 움직이며 셰이더가 방향에 맞춰 모양을 그린다.
    /// </summary>
    public class JCY_ProjectileFx : MonoBehaviour
    {
        private static readonly int Ramp2Id = Shader.PropertyToID("_Ramp2");
        private static readonly int Ramp3Id = Shader.PropertyToID("_Ramp3");
        private static readonly int Ramp4Id = Shader.PropertyToID("_Ramp4");
        private static readonly int Ramp6Id = Shader.PropertyToID("_Ramp6");
        private static readonly int AccentId = Shader.PropertyToID("_Accent");
        private static readonly int DirId = Shader.PropertyToID("_Dir");
        private static readonly int ShapeId = Shader.PropertyToID("_Shape");
        private static readonly int HeadLenId = Shader.PropertyToID("_HeadLen");
        private static readonly int TrailLenId = Shader.PropertyToID("_TrailLen");
        private static readonly int SizePxId = Shader.PropertyToID("_SizePx");

        private const float HeadGrowTime = 0.045f; // 머리가 다 자라는 시간
        private const float TrailRatio = 0.13f;    // 꼬리 길이 = 전체 비행 거리의 13%
        private const float DirectionRatio = 0.085f;

        private MeshRenderer _renderer;
        private MaterialPropertyBlock _block;
        private Vector3 _from;
        private Vector3 _to;
        private JCY_BasicShotStyle _style;
        private float _travel;
        private float _age;
        private Action _onArrive;

        public bool IsFlying { get; private set; }

        public void Init(MeshRenderer meshRenderer)
        {
            _renderer = meshRenderer;
            _block = new MaterialPropertyBlock();
        }

        public void Launch(Vector3 from, Vector3 to, JCY_BasicShotStyle style, float travel, Action onArrive)
        {
            _from = from;
            _to = to;
            _style = style;
            _travel = Mathf.Max(0.01f, travel);
            _age = 0f;
            _onArrive = onArrive;
            IsFlying = true;

            var ramp = JCY_CombatFxPalette.Ramp(style.Tone);
            _renderer.GetPropertyBlock(_block);
            _block.SetColor(Ramp2Id, ramp[2]);
            _block.SetColor(Ramp3Id, ramp[3]);
            _block.SetColor(Ramp4Id, ramp[4]);
            _block.SetColor(Ramp6Id, ramp[6]);
            _block.SetColor(AccentId, JCY_CombatFxPalette.Ramp("plum")[4]);
            _block.SetFloat(ShapeId, (float)style.Shape);
            _renderer.SetPropertyBlock(_block);

            gameObject.SetActive(true);
            UpdateVisual();
        }

        private Vector3 Location(float q)
        {
            var p = Vector3.Lerp(_from, _to, q);
            p.y += Mathf.Sin(q * Mathf.PI) * _style.ArcPx / JCY_CombatFxPalette.FxPixelsPerUnit;
            return p;
        }

        private void Update()
        {
            if (!IsFlying) return;
            _age += Time.deltaTime;
            if (_age >= _travel)
            {
                IsFlying = false;
                gameObject.SetActive(false);
                var callback = _onArrive;
                _onArrive = null;
                callback?.Invoke();
                return;
            }
            UpdateVisual();
        }

        private void UpdateVisual()
        {
            float ppu = JCY_CombatFxPalette.FxPixelsPerUnit;
            float q = Mathf.Clamp01(_age / _travel);
            var tip = Location(q);
            var back = Location(Mathf.Max(0f, q - DirectionRatio));
            Vector2 dir = tip - back;
            if (dir.sqrMagnitude < 1e-8f) dir = _to - _from;
            dir = dir.sqrMagnitude > 1e-8f ? dir.normalized : Vector2.right;

            float trail = Vector2.Distance(tip, Location(Mathf.Max(0f, q - TrailRatio))) * ppu;
            float head = Mathf.Clamp01(_age / HeadGrowTime) * _style.HeadLengthPx;
            float size = Mathf.Ceil(trail + head + 10f) * 2f;

            transform.position = JCY_CombatFxPalette.Snap(tip);
            transform.localScale = new Vector3(size / ppu, size / ppu, 1f);

            _renderer.GetPropertyBlock(_block);
            _block.SetVector(DirId, dir);
            _block.SetFloat(HeadLenId, head);
            _block.SetFloat(TrailLenId, trail);
            _block.SetFloat(SizePxId, size);
            _renderer.SetPropertyBlock(_block);
        }

        public void Cancel()
        {
            IsFlying = false;
            _onArrive = null;
            gameObject.SetActive(false);
        }
    }
}
