using UnityEngine;

namespace JCY.CombatFX
{
    /// <summary>
    /// 적 스프라이트에 붙이는 피격 연출.
    /// Play 를 부르면 잠깐 피격 셰이더 머티리얼로 바꿔 색을 덮고 빛 띠를 훑은 뒤, 원래 머티리얼로 되돌린다.
    /// 밀림도 셰이더에서 처리하므로 트랜스폼(이동 로직)은 건드리지 않는다.
    /// </summary>
    [RequireComponent(typeof(SpriteRenderer))]
    public class JCY_HitFlashFx : MonoBehaviour
    {
        [SerializeField] private Material hitMaterial;
        [Tooltip("색 덮기 + 빛 띠가 지나가는 시간(초)")]
        [SerializeField] private float hitLength = JCY_CombatFxPalette.HitLength;
        [Tooltip("밀림이 돌아오는 시간(초)")]
        [SerializeField] private float pushLength = JCY_CombatFxPalette.PushLength;

        private static readonly int TintId = Shader.PropertyToID("_Tint");
        private static readonly int DirectionId = Shader.PropertyToID("_Direction");
        private static readonly int PhaseId = Shader.PropertyToID("_Phase");
        private static readonly int StrengthId = Shader.PropertyToID("_Strength");
        private static readonly int SpriteRectId = Shader.PropertyToID("_SpriteRect");
        private static readonly int SpritePixelsId = Shader.PropertyToID("_SpritePixels");
        private static readonly int PushId = Shader.PropertyToID("_PushWS");

        private SpriteRenderer _renderer;
        private MaterialPropertyBlock _block;
        private Material _originalMaterial;
        private bool _playing;
        private float _age;
        private Color _tint;
        private Vector2 _direction;
        private float _strength;
        private float _pushPx;
        private Vector2 _pushDirection;

        public bool IsPlaying => _playing;
        public SpriteRenderer Renderer => _renderer != null ? _renderer : (_renderer = GetComponent<SpriteRenderer>());

        private void Awake()
        {
            _renderer = GetComponent<SpriteRenderer>();
            _block = new MaterialPropertyBlock();
        }

        /// <param name="tint">덮을 색. 평타는 흰색.</param>
        /// <param name="direction">빛 띠가 훑는 방향(월드 기준). (0,0) 이면 가운데에서 원형으로 퍼진다.</param>
        /// <param name="strength">세기 0~1.</param>
        /// <param name="pushDirection">밀려나는 방향(월드 기준). 보통 공격자 -> 적.</param>
        /// <param name="pushPx">밀리는 거리(연출 픽셀). 평타 4.</param>
        public void Play(Color tint, Vector2 direction, float strength, Vector2 pushDirection, float pushPx = JCY_CombatFxPalette.BasicPushPx)
        {
            if (hitMaterial == null)
            {
                Debug.LogWarning($"[{nameof(JCY_HitFlashFx)}] hitMaterial 이 비어 있어요: {name}", this);
                return;
            }
            if (_block == null) Awake();

            if (!_playing)
            {
                _originalMaterial = _renderer.sharedMaterial;
                _renderer.sharedMaterial = hitMaterial;
            }

            _playing = true;
            _age = 0f;
            _tint = tint;
            _direction = direction;
            _strength = Mathf.Clamp01(strength);
            _pushPx = pushPx;
            _pushDirection = pushDirection.sqrMagnitude > 1e-6f ? pushDirection.normalized : Vector2.zero;
            Apply();
        }

        /// <summary>발사체가 꽂힐 위치. 몸 가운데에서 공격자 쪽으로 살짝.</summary>
        public Vector3 HitPoint(Vector3 from)
        {
            var center = Renderer.bounds.center;
            float toward = Mathf.Sign(from.x - center.x);
            center.x += toward * 6f / JCY_CombatFxPalette.FxPixelsPerUnit;
            return center;
        }

        public void Stop()
        {
            if (!_playing) return;
            _playing = false;
            _renderer.GetPropertyBlock(_block);
            _block.SetVector(PushId, Vector4.zero);
            _block.SetFloat(StrengthId, 0f);
            _renderer.SetPropertyBlock(_block);
            if (_renderer.sharedMaterial == hitMaterial) _renderer.sharedMaterial = _originalMaterial;
            _originalMaterial = null;
        }

        // ---------------------------------------------------------------- 외부 조종 (스킬 연출 재생기용)

        private object _externalOwner;
        private bool _externalActive;

        public Material HitMaterial
        {
            get => hitMaterial;
            set => hitMaterial = value;
        }

        /// <summary>
        /// 재생기가 매 프레임 직접 값을 넣는다 (스킬처럼 피격이 여러 번이거나 상태 이상 박자가 있을 때).
        /// active 가 false 면 원래 머티리얼로 돌아간다.
        /// </summary>
        public void SetExternal(object owner, bool active, Color tint, Vector2 direction, float phase, float strength, Vector2 offsetWorld)
        {
            if (hitMaterial == null) return;
            if (_block == null) Awake();
            if (active && !isActiveAndEnabled) return; // 풀에 들어간(꺼진) 적은 건드리지 않는다

            if (!active)
            {
                if (_externalOwner == owner) ClearExternal(owner);
                return;
            }

            _externalOwner = owner;
            _externalActive = true;
            if (!_playing)
            {
                _originalMaterial = _renderer.sharedMaterial;
                _renderer.sharedMaterial = hitMaterial;
                _playing = true;
            }
            Write(tint, direction, phase, strength, offsetWorld);
        }

        public void ClearExternal(object owner)
        {
            if (_externalOwner != owner) return;
            _externalOwner = null;
            _externalActive = false;
            Stop();
        }

        private void LateUpdate()
        {
            if (!_playing || _externalActive) return;
            _age += Time.deltaTime;
            if (_age >= Mathf.Max(hitLength, pushLength))
            {
                Stop();
                return;
            }
            Apply();
        }

        private void Apply()
        {
            float phase = Mathf.Clamp01(_age / hitLength);
            float strength = _age < hitLength ? _strength : 0f;
            // 밀림: 처음에 최대로 밀렸다가 pushLength 동안 픽셀 단위로 돌아온다.
            float flash = (1f - Mathf.Clamp01(_age / pushLength)) * _strength;
            float pushUnits = Mathf.Round(flash * _pushPx) / JCY_CombatFxPalette.FxPixelsPerUnit;
            Write(_tint, _direction, phase, strength, _pushDirection * pushUnits);
        }

        private void Write(Color tint, Vector2 direction, float phase, float strength, Vector2 offsetWorld)
        {
            var sprite = _renderer.sprite;
            _renderer.GetPropertyBlock(_block);

            if (sprite != null)
            {
                var b = sprite.bounds;
                _block.SetVector(SpriteRectId, new Vector4(b.min.x, b.min.y, b.size.x, b.size.y));
                // 타이트 메시면 bounds 가 프레임보다 작으므로, 픽셀 수도 bounds 기준으로 잡는다.
                float ppu = sprite.pixelsPerUnit;
                _block.SetVector(SpritePixelsId, new Vector4(Mathf.Round(b.size.x * ppu), Mathf.Round(b.size.y * ppu), 0f, 0f));
            }

            // 셰이더는 스프라이트(뒤집기 전) 기준으로 계산하므로, 월드 방향을 스프라이트 기준으로 바꿔 넘긴다.
            var dir = direction;
            if (dir.sqrMagnitude > 1e-6f)
            {
                Vector3 local = transform.InverseTransformVector(new Vector3(dir.x, dir.y, 0f)); // 음수 스케일 뒤집기도 반영
                dir = new Vector2(local.x, local.y).normalized;
                if (_renderer.flipX) dir.x = -dir.x;
                if (_renderer.flipY) dir.y = -dir.y;
            }

            _block.SetColor(TintId, tint);
            _block.SetVector(DirectionId, dir);
            _block.SetFloat(PhaseId, phase);
            _block.SetFloat(StrengthId, strength);
            _block.SetVector(PushId, (Vector4)offsetWorld);
            _renderer.SetPropertyBlock(_block);
        }

        private void OnDisable()
        {
            _externalOwner = null;
            _externalActive = false;
            Stop();
        }
    }
}
