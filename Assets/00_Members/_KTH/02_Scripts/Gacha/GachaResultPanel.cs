using System.Collections;
using System.Collections.Generic;
using System.Linq;
using _00_Members._KTH._02_Scripts.Data;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace _00_Members._KTH._02_Scripts.Gacha
{
    public class GachaResultPanel : MonoBehaviour
    {
        [SerializeField] private GachaCard singleCard;
        [SerializeField] private List<GachaCard> tenCards = new();
        [SerializeField] private UnitDataListSO unitList;
        [SerializeField] private Button actionButton;
        [SerializeField] private TMP_Text actionLabel;
        [SerializeField] private UnityEvent onDrawFinished = new();
        [SerializeField] private float appearInterval = 0.145f;
        [SerializeField] private float revealInterval = 0.068f;

        private IReadOnlyList<GachaCard> activeCards;
        private UnityAction currentAction;

        private void OnDisable()
        {
            if (currentAction == null)
                return;

            actionButton.onClick.RemoveListener(currentAction);
            currentAction = null;
        }

        public void Show(IReadOnlyList<UnitDataSO> results)
        {
            StopAllCoroutines();
            SceneAudio.PlayButtonFeedback("GachaStart");

            singleCard.Hide();
            tenCards.ForEach(c => c.Hide());

            activeCards = results.Count == 1 ? new[] { singleCard } : tenCards;
            SetAction(L10n.Get("gacha_reveal_all", "한 번에 뽑기"), RevealAll, false);

            for (int i = 0; i < results.Count; i++)
            {
                var unit = results[i];
                activeCards[i].Initialize(unit, unitList.UnitFrame(unit));
            }

            StartCoroutine(PlayResults());
        }

        private IEnumerator PlayResults()
        {
            var delay = new WaitForSeconds(appearInterval);
            for (int i = 0; i < activeCards.Count; i++)
            {
                if (i > 0)
                    yield return delay;

                activeCards[i].Appear();
            }

            yield return new WaitUntil(() => activeCards.All(card => card.HasAppeared));
            actionButton.interactable = true;

            yield return new WaitUntil(() => activeCards.All(card => card.HasRevealed));
            SetAction(L10n.Get("gacha_finish", "뽑기 종료"), onDrawFinished.Invoke, true);
        }

        private void RevealAll()
        {
            SceneAudio.ReserveButtonFeedback();
            actionButton.interactable = false;
            StartCoroutine(OpenRemainingCards());
        }

        private IEnumerator OpenRemainingCards()
        {
            var batchSounds = new HashSet<string>();
            var delay = new WaitForSeconds(revealInterval);
            foreach (var card in activeCards)
            {
                if (!card.CanOpen)
                    continue;

                card.OpenInBatch(batchSounds);
                yield return delay;
            }
        }

        private void SetAction(string label, UnityAction action, bool interactable)
        {
            if (currentAction != null)
                actionButton.onClick.RemoveListener(currentAction);

            currentAction = action;
            actionButton.onClick.AddListener(currentAction);
            actionLabel.SetText(label);
            actionButton.interactable = interactable;
        }
    }
}
