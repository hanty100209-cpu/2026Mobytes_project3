using UnityEngine;

namespace _00_Members._KTH._02_Scripts.Units
{
    public class AgentRenderer : MonoBehaviour
    {
        private static readonly int AttackTrigger = Animator.StringToHash("Attack");
        private static readonly int SkillTrigger = Animator.StringToHash("Skill");
        private Animator animator;

        public void Init(GameObject visualPrefab, SpriteRenderer fallbackRenderer, Sprite fallbackSprite)
        {
            if (fallbackRenderer.TryGetComponent(out animator))
                return;

            if (visualPrefab == null)
            {
                if (fallbackSprite != null)
                    fallbackRenderer.sprite = fallbackSprite;
                return;
            }

            var visual = Instantiate(visualPrefab, transform, false);
            if (!visual.TryGetComponent(out SpriteRenderer characterRenderer))
            {
                Destroy(visual);
                return;
            }
            characterRenderer.sortingLayerID = fallbackRenderer.sortingLayerID;
            characterRenderer.sortingOrder = fallbackRenderer.sortingOrder;
            fallbackRenderer.enabled = false;
            animator = visual.GetComponent<Animator>();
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
