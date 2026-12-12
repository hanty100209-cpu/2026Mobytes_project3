using _00_Members._JJB.Script;
using _00_Members._KTH._02_Scripts.Data;
using _JHY.Scripts;
using _KTH._02_Scripts.Loading;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace _00_Members._Tutorial
{
    public static class TutorialBattleHelper
    {
        public static RectTransform FindCard(UnitDataSO unit)
        {
            RectTransform result = null;

            foreach (UnitSpawn_HTY card in Object.FindObjectsByType<UnitSpawn_HTY>(FindObjectsSortMode.None))
            {
                if (card._currentUnit != unit) continue;

                RectTransform rect = (RectTransform)card.transform;
                if (result == null || rect.position.x < result.position.x)
                    result = rect;
            }
            return result;
        }

        public static RectTransform FindMapSkillButton()
        {
            SkillUseManager_HTY skillManager = SkillUseManager_HTY.Instance;
            if (skillManager == null || skillManager._uiParent == null || skillManager._uiParent.childCount == 0)
            {
                Debug.LogWarning("[Tutorial] 맵 스킬 버튼을 찾지 못함");
                return null;
            }

            Transform first = skillManager._uiParent.GetChild(0);
            Button button = first.GetComponentInChildren<Button>();
            return (RectTransform)(button != null ? button.transform : first);
        }

        public static Vector3 GetCellCenter(Vector2Int cell)
        {
            Vector3 center = TileMap_HTY.Instance.CellToWord(cell);
            return new Vector3(center.x + 0.5f, center.y + 0.5f, 0f);
        }

        public static void ShowSilhouette(GameObject silhouette, Vector2Int cell)
        {
            if (silhouette == null) return;

            silhouette.transform.position = GetCellCenter(cell);
            silhouette.SetActive(true);

            foreach (SpriteRenderer sprite in silhouette.GetComponentsInChildren<SpriteRenderer>())
                sprite.DOFade(0.2f, 0.6f).SetLoops(-1, LoopType.Yoyo).SetUpdate(true);
        }

        public static void HideSilhouette(GameObject silhouette)
        {
            if (silhouette == null) return;

            foreach (SpriteRenderer sprite in silhouette.GetComponentsInChildren<SpriteRenderer>())
                sprite.DOKill();
            silhouette.SetActive(false);
        }
    }
}
