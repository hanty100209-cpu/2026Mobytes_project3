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
        private static readonly int PoisonBladeTexture = Shader.PropertyToID("_PoisonBladeTexture");
        private static readonly int PoisonBladeActive = Shader.PropertyToID("_PoisonBladeActive");
        private static Texture2D poisonBladeTexture;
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
        private EffekseerHandle aura = new(-1);
        private int auraStage;
        private bool hasPoisonBlade;
        private float poisonBladeUntil;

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
        }

        private void PlayAura()
        {
            int index = auraStage - 1;
            if (AuraEffects[index] == null)
                AuraEffects[index] = Resources.Load<EffekseerEffectAsset>($"ByproductAura/ByproductAura_Stage{auraStage}");

            var effect = AuraEffects[index];
            if (effect == null || EffekseerSystem.Instance == null) return;

            effect.LoadEffect();
            aura = EffekseerSystem.PlayEffect(effect, characterSprite.bounds.center);
            aura.layer = gameObject.layer;
            var size = characterSprite.bounds.size;
            aura.SetScale(Vector3.one * Mathf.Max(size.x, size.y) / 1.47f);
        }

        private void LateUpdate()
        {
            if (aura.enabled && characterSprite != null)
                aura.SetLocation(characterSprite.bounds.center);
            if (poisonBladeUntil > 0f && Time.time >= poisonBladeUntil)
                SetPoisonBlade(false);
        }

        private void OnEnable()
        {
            if (auraStage > 0 && characterSprite != null) PlayAura();
        }

        private void OnDisable()
        {
            StopAura();
            if (poisonBladeUntil > 0f) SetPoisonBlade(false);
        }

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

        public void Init(GameObject visualPrefab, SpriteRenderer fallbackRenderer, Sprite fallbackSprite, bool usePoisonBlade = false)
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

            hasPoisonBlade = usePoisonBlade && outlineMaterial != null;
        }

        private void SetPoisonBlade(bool active)
        {
            poisonBladeUntil = 0f;
            if (characterSprite == null) return;

            characterSprite.GetPropertyBlock(outlineProperties);
            if (active)
            {
                if (poisonBladeTexture == null)
                    poisonBladeTexture = Resources.Load<Texture2D>("CombatVfx/DuskPoisonBlade");
                if (poisonBladeTexture == null) return;

                outlineProperties.SetTexture(PoisonBladeTexture, poisonBladeTexture);
                poisonBladeUntil = Time.time + 0.38f;
            }
            outlineProperties.SetFloat(PoisonBladeActive, active ? 1f : 0f);
            characterSprite.SetPropertyBlock(outlineProperties);
        }

        public void PlayAttack()
        {
            if (poisonBladeUntil > 0f) SetPoisonBlade(false);
            if (animator != null)
                animator.SetTrigger(AttackTrigger);
        }

        public void PlaySkill()
        {
            if (hasPoisonBlade) SetPoisonBlade(true);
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
