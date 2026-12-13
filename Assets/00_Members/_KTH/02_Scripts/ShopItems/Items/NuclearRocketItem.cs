using System.Collections;
using _JHY.Scripts;
using _KTH._02_Scripts.Shop;
using _KTH._02_Scripts.ShopItems;
using csiimnida.CSILib.SoundManager.RunTime;
using UnityEngine;

namespace _00_Members._KTH._02_Scripts.ShopItems.Items
{
    public class NuclearRocketItem : BtnItem
    {
        [SerializeField] private Material impactMaterial;
        [SerializeField] private Sprite impactSprite;

        private const float FlightDuration = 0.55f;
        private const float ImpactDuration = 0.8f;
        private static readonly int ImpactProgress = Shader.PropertyToID("_Progress");

        private JHY_HealthModule core;
        private ShopItemListSO inventory;
        private ShopItemData data;
        private BattleItemUI slot;
        private GameObject rocket;
        private GameObject impactVisual;
        private Coroutine flight;

        public void Init(JHY_HealthModule target, ShopItemListSO items, ShopItemData item, BattleItemUI itemSlot)
        {
            core = target;
            inventory = items;
            data = item;
            slot = itemSlot;
        }

        public override void Apply()
        {
            if (flight != null || core == null || core.IsDead ||
                inventory == null || !inventory.CanBuy(data) || !HasLivingEnemy()) return;

            var camera = Camera.main;
            if (camera == null) return;

            float depth = camera.WorldToViewportPoint(core.transform.position).z;
            Vector3 start = camera.ViewportToWorldPoint(new Vector3(0.72f, 1.16f, depth));
            Vector3 impact = camera.ViewportToWorldPoint(new Vector3(0.5f, 0.52f, depth));

            slot.Init(data, inventory.SubtractCount(data));
            SceneAudio.ReserveButtonFeedback();
            btn.interactable = false;
            Vector3 left = camera.ViewportToWorldPoint(new Vector3(0f, 0.52f, depth));
            Vector3 right = camera.ViewportToWorldPoint(new Vector3(1f, 0.52f, depth));
            float impactSize = Vector3.Distance(left, right) * 1.55f;
            flight = StartCoroutine(FlyToImpact(start, impact, impactSize));
        }

        private IEnumerator FlyToImpact(Vector3 start, Vector3 impact, float impactSize)
        {
            rocket = new GameObject("NuclearRocket");
            rocket.transform.position = start;
            var sprite = rocket.AddComponent<SpriteRenderer>();
            sprite.sprite = data.iconImage;
            sprite.sortingOrder = 100;
            if (sprite.sprite != null)
                rocket.transform.localScale = Vector3.one * (1.3f / sprite.sprite.bounds.size.magnitude);

            float elapsed = 0f;
            while (elapsed < FlightDuration)
            {
                float progress = elapsed / FlightDuration;
                rocket.transform.position = Vector3.Lerp(start, impact, progress * progress);
                yield return null;
                elapsed += Time.deltaTime;
            }

            Destroy(rocket);
            rocket = null;
            SoundManager.Instance?.PlaySound("RocketImpact");

            foreach (var enemy in FindObjectsByType<EnemyFSM>(FindObjectsSortMode.None))
            {
                var health = enemy.HealthCompo;
                if (health == null || health.IsDead) continue;

                float fraction = enemy.IsBoss ? 0.15f : 0.5f;
                int damage = Mathf.Max(1, Mathf.RoundToInt(health.MaxHealth * fraction));
                health.GetDamage(gameObject, damage);
            }

            yield return ShowImpact(impact, impactSize);

            flight = null;
            btn.interactable = inventory.CanBuy(data);
        }

        private IEnumerator ShowImpact(Vector3 position, float size)
        {
            if (impactMaterial == null || impactSprite == null) yield break;

            impactVisual = new GameObject("NuclearImpact");
            impactVisual.transform.position = position;
            impactVisual.transform.localScale = Vector3.one * (size / impactSprite.bounds.size.x);

            var renderer = impactVisual.AddComponent<SpriteRenderer>();
            renderer.sprite = impactSprite;
            renderer.sharedMaterial = impactMaterial;
            renderer.sortingOrder = 101;

            var properties = new MaterialPropertyBlock();
            for (float elapsed = 0f; elapsed < ImpactDuration; elapsed += Time.deltaTime)
            {
                properties.SetFloat(ImpactProgress, elapsed / ImpactDuration);
                renderer.SetPropertyBlock(properties);
                yield return null;
            }

            Destroy(impactVisual);
            impactVisual = null;
        }

        private static bool HasLivingEnemy()
        {
            foreach (var enemy in FindObjectsByType<EnemyFSM>(FindObjectsSortMode.None))
            {
                if (enemy.HealthCompo != null && !enemy.HealthCompo.IsDead)
                    return true;
            }

            return false;
        }

        private void OnDisable()
        {
            if (flight == null) return;

            StopCoroutine(flight);
            flight = null;
            if (rocket != null) Destroy(rocket);
            if (impactVisual != null) Destroy(impactVisual);
            rocket = null;
            impactVisual = null;
            btn.interactable = inventory != null && inventory.CanBuy(data);
        }
    }
}
