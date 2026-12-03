using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace _00_Members._KTH._02_Scripts.Units
{
    public class AgentRenderer : MonoBehaviour
    {
        private static readonly int AttackTrigger = Animator.StringToHash("Attack");
        private static readonly int SkillTrigger = Animator.StringToHash("Skill");
        private Animator animator;

        private readonly Dictionary<SpriteRenderer, Color> selectionColors = new();

        private Coroutine tintPulse;

        public void FlashSelectionTint(Color tint, float duration)
        {
            if (tintPulse != null)
                StopCoroutine(tintPulse);

            SetSelectionTint(tint);
            tintPulse = StartCoroutine(ClearTintAfter(duration));
        }

        private IEnumerator ClearTintAfter(float duration)
        {
            yield return new WaitForSeconds(duration);
            tintPulse = null;
            ClearSelectionTint();
        }

        public bool ContainsWorldPoint(Vector2 position)
        {
            foreach (var sprite in GetComponentsInChildren<SpriteRenderer>())
            {
                if (!sprite.enabled || sprite.sprite == null) continue;

                var bounds = sprite.bounds;
                if (bounds.Contains(new Vector3(position.x, position.y, bounds.center.z)))
                    return true;
            }

            return false;
        }

        public void SetSelectionTint(Color tint)
        {
            foreach (var sprite in GetComponentsInChildren<SpriteRenderer>())
            {
                if (!sprite.enabled || sprite.sprite == null) continue;

                if (!selectionColors.TryGetValue(sprite, out Color original))
                {
                    original = sprite.color;
                    selectionColors.Add(sprite, original);
                }

                sprite.color = original * tint;
            }
        }

        public void ClearSelectionTint()
        {
            foreach (var entry in selectionColors)
            {
                if (entry.Key != null)
                    entry.Key.color = entry.Value;
            }

            selectionColors.Clear();
        }

        private void OnDisable()
        {
            if (tintPulse != null)
                StopCoroutine(tintPulse);

            tintPulse = null;
            ClearSelectionTint();
        }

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
