using Effekseer;
using _KTH._02_Scripts.Byproduct;
using UnityEngine;

namespace _00_Members._KTH._02_Scripts.Units
{
    public class AgentRenderer : MonoBehaviour
    {
        private static readonly int AttackTrigger = Animator.StringToHash("Attack");
        private static readonly int SkillTrigger = Animator.StringToHash("Skill");
        private static readonly int OutlineAlpha = Shader.PropertyToID("_OutlineAlpha");
        private static readonly int AuraOutline = Shader.PropertyToID("_AuraOutline");
        private static readonly Color32[] AuraColors =
        {
            new(139, 255, 31, 230), new(61, 173, 255, 230),
            new(169, 90, 255, 230), new(255, 197, 53, 230)
        };
        private static readonly EffekseerEffectAsset[] AuraEffects = new EffekseerEffectAsset[4];
        private static Material outlineMaterial;
        private Animator animator;
        private SpriteRenderer characterSprite;
        private ByproductAbsorbEffect absorbEffect;
        private MaterialPropertyBlock outlineProperties;
        private EffekseerHandle aura;
        private int auraStage;

        public Transform SpriteTransform => characterSprite.transform;

        // 유닛 셰이더(UnitDragOutline)는 깊이를 Z+100 위치로 기록한다. 오라를 그보다 더 뒤에 두면
        // Effekseer 깊이 비교로 유닛 모양만큼 가려져서, 유닛 뒤에 그려진 것처럼 보인다.
        private const float AuraDepthOffset = 200f;
        private Vector3 AuraPosition => characterSprite.bounds.center + Vector3.forward * AuraDepthOffset;

        public void SetByproductAura(int stage)
        {
            auraStage = stage;
            if (characterSprite == null) return;

            characterSprite.GetPropertyBlock(outlineProperties);
            Color color = Color.clear;
            if (stage > 0) color = AuraColors[stage - 1];
            outlineProperties.SetColor(AuraOutline, color);
            characterSprite.SetPropertyBlock(outlineProperties);

            StopAura();
            if (stage > 0 && isActiveAndEnabled) PlayAura();

            absorbEffect.gameObject.SetActive(false);
        }

        private void PlayAura()
        {
            int index = auraStage - 1;
            if (AuraEffects[index] == null)
                AuraEffects[index] = Resources.Load<EffekseerEffectAsset>($"ByproductAura/ByproductAura_Stage{auraStage}");

            var effect = AuraEffects[index];
            if (effect == null || EffekseerSystem.Instance == null) return;

            effect.LoadEffect();
            aura = EffekseerSystem.PlayEffect(effect, AuraPosition);
            aura.layer = gameObject.layer;
            var size = characterSprite.bounds.size;
            aura.SetScale(Vector3.one * Mathf.Max(size.x, size.y) / 1.47f);
        }

        private void LateUpdate()
        {
            if (aura.enabled && characterSprite != null)
                aura.SetLocation(AuraPosition);
        }

        private void Awake() => aura = new EffekseerHandle(-1);

        private void OnEnable()
        {
            if (auraStage > 0 && characterSprite != null) PlayAura();
        }

        private void OnDisable() => StopAura();

        private void StopAura()
        {
            if (!aura.enabled) return;
            aura.Stop();
            aura = new EffekseerHandle(-1);
        }

        public void SetOutlineAlpha(float value)
        {
            if (characterSprite == null) return;

            characterSprite.GetPropertyBlock(outlineProperties);
            outlineProperties.SetFloat(OutlineAlpha, Mathf.Clamp01(value));
            characterSprite.SetPropertyBlock(outlineProperties);
        }

        public void PlayByproductAbsorb(Vector2 dropPoint, int newStage)
        {
            if (characterSprite == null) return;

            if (absorbEffect != null)
                absorbEffect.Play(characterSprite, outlineProperties, dropPoint, newStage);
        }

        public void Init(GameObject visualPrefab, SpriteRenderer fallbackRenderer, Sprite fallbackSprite)
        {
            characterSprite = fallbackRenderer;
            if (!fallbackRenderer.TryGetComponent(out animator))
            {
                if (visualPrefab == null)
                {
                    if (fallbackSprite != null) fallbackRenderer.sprite = fallbackSprite;
                }
                else
                {
                    var visual = Instantiate(visualPrefab, transform, false);
                    if (visual.TryGetComponent(out SpriteRenderer characterRenderer))
                    {
                        characterRenderer.sortingLayerID = fallbackRenderer.sortingLayerID;
                        characterRenderer.sortingOrder = fallbackRenderer.sortingOrder;
                        fallbackRenderer.enabled = false;
                        characterSprite = characterRenderer;
                        animator = visual.GetComponent<Animator>();
                    }
                    else
                    {
                        Destroy(visual);
                    }
                }
            }

            outlineProperties ??= new MaterialPropertyBlock();
            absorbEffect = GetComponentInChildren<ByproductAbsorbEffect>();
            var shaderName = characterSprite.sharedMaterial?.shader.name;
            if (shaderName != "Sprites/Default" &&
                shaderName != "Universal Render Pipeline/2D/Sprite-Unlit-Default") return;

            if (outlineMaterial == null)
                outlineMaterial = Resources.Load<Material>("UnitDragOutline");
            if (outlineMaterial != null)
                characterSprite.sharedMaterial = outlineMaterial;
        }

        public void PlayAttack()
        {
            if (animator != null)
                animator.SetTrigger(AttackTrigger);
        }

        public void PlaySkill()
        {
            if (animator != null)
                animator.SetTrigger(SkillTrigger);
        }
        
        public void FlipController(float xMove)
        {
            if (xMove != 0)
            {
                transform.localEulerAngles = xMove > 0 ? new Vector3(0, 180, 0) : Vector3.zero;
            }
        }
    }
}
