using System;
using System.Collections;
using _00_Members._KTH._02_Scripts.Data;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public sealed class TenCardOpenPreview : MonoBehaviour
{
    private const float DealDuration = 0.35f;
    private const float RevealInterval = 0.068f;
    private static readonly Color OpenBase = new Color32(19, 27, 48, 255);

    [SerializeField] private RectTransform[] cards;
    [SerializeField] private UnitDataSO[] previewUnits;
    [SerializeField] private Button actionButton;
    [SerializeField] private TMP_Text actionLabel;
    [SerializeField, Min(0.01f)] private float interval = 0.145f;

    private Card[] previews;
    private bool canReveal;
    private int openedCount;

    private sealed class Card
    {
        public RectTransform Rect;
        public Vector3 BaseScale;
        public CanvasGroup Group, Result;
        public Image Face, Glow;
        public Color ClosedColor;
        public UnitRank Rank;
        public bool Opened;
    }

    private void Awake()
    {
        previews = new Card[cards.Length];
        for (int i = 0; i < cards.Length; i++)
        {
            var r = cards[i];
            if (r.TryGetComponent(out Animator anim)) anim.enabled = false;

            var face = r.GetComponent<Image>();
            var result = r.Find("Result").GetComponent<CanvasGroup>();
            var card = previews[i] = new Card
            {
                Rect = r, BaseScale = r.localScale,
                Group = r.GetComponent<CanvasGroup>(), Result = result,
                Face = face, Glow = r.Find("Reveal Glow").GetComponent<Image>(),
                ClosedColor = face.color
            };

            if (i < previewUnits.Length && previewUnits[i] != null)
            {
                var u = previewUnits[i];
                card.Rank = u.Rank;
                var icon = result.transform.Find("Icon").GetComponent<Image>();
                icon.sprite = u.Visual.Icon != null ? u.Visual.Icon : u.Visual.VisualSprite;
                var rankText = result.transform.Find("Rank").GetComponent<Text>();
                rankText.text = u.Rank.ToString();
                rankText.color = RankColor(u.Rank);
                result.transform.Find("Name").GetComponent<Text>().text = u.LocalizedName;
            }
        }

        ResetCards();
        SetAction(L10n.Get("gacha_draw_count", "{0}회 뽑기", 10), true);
    }

    public void OpenAll()
    {
        if (canReveal && openedCount < previews.Length)
        {
            StartCoroutine(RevealAll());
            return;
        }

        StopAllCoroutines();
        ResetCards();
        StartCoroutine(DealCards());
    }

    public void OpenCard(int index)
    {
        if (!canReveal || (uint)index >= (uint)previews.Length || previews[index].Opened) return;

        previews[index].Opened = true;
        previews[index].Group.blocksRaycasts = false;
        StartCoroutine(Reveal(previews[index]));
    }

    private void ResetCards()
    {
        canReveal = false;
        openedCount = 0;
        foreach (var c in previews)
        {
            c.Opened = false;
            c.Rect.localScale = c.BaseScale;
            c.Group.alpha = 0f;
            c.Group.blocksRaycasts = false;
            c.Face.color = c.ClosedColor;
            c.Result.gameObject.SetActive(false);
            c.Glow.enabled = false;
        }
    }

    private IEnumerator DealCards()
    {
        SetAction(L10n.Get("gacha_placing_cards", "카드 배치 중"), false);
        var wait = new WaitForSecondsRealtime(interval);

        foreach (var c in previews)
        {
            StartCoroutine(Tween(DealDuration, t =>
            {
                float rem = 1f - t;
                c.Rect.localScale = c.BaseScale * (1f + 4f * rem * rem * rem);
                c.Group.alpha = Mathf.Lerp(0.62f, 1f, Mathf.SmoothStep(0f, 1f, t * 2f));
            }, () => { c.Rect.localScale = c.BaseScale; c.Group.alpha = 1f; }));
            yield return wait;
        }

        yield return new WaitForSecondsRealtime(Mathf.Max(0f, DealDuration - interval));
        canReveal = true;
        foreach (var c in previews) c.Group.blocksRaycasts = true;
        SetAction(L10n.Get("gacha_check_all", "모두 확인"), true);
    }

    private IEnumerator RevealAll()
    {
        canReveal = false;
        SetAction(L10n.Get("gacha_revealing", "카드 공개 중"), false);
        var wait = new WaitForSecondsRealtime(RevealInterval);

        for (int i = 0; i < previews.Length; i++)
        {
            if (previews[i].Opened) continue;
            previews[i].Opened = true;
            previews[i].Group.blocksRaycasts = false;
            StartCoroutine(Reveal(previews[i]));
            yield return wait;
        }
    }

    private IEnumerator Reveal(Card c)
    {
        Color tint = RankColor(c.Rank);
        Color openColor = Color.Lerp(tint, OpenBase, 0.79f);
        float duration = c.Rank == UnitRank.R ? 0.46f : c.Rank == UnitRank.SR ? 0.71f : 0.93f;

        c.Result.alpha = 0f;
        c.Result.gameObject.SetActive(true);
        c.Glow.color = new Color(tint.r, tint.g, tint.b, 0f);
        c.Glow.enabled = true;

        yield return Tween(duration, p =>
        {
            c.Glow.color = new Color(tint.r, tint.g, tint.b, p);
            float reveal = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.12f, 0.58f, p));
            c.Face.color = Color.Lerp(c.ClosedColor, openColor, reveal);
            c.Result.alpha = reveal;
        }, () => { c.Glow.enabled = false; c.Face.color = openColor; c.Result.alpha = 1f; });

        if (++openedCount == previews.Length)
        {
            canReveal = false;
            SetAction(L10n.Get("gacha_draw_again", "다시 뽑기"), true);
        }
    }

    private static IEnumerator Tween(float duration, Action<float> onUpdate, Action onDone)
    {
        for (float t = 0f; t < duration; t += Time.unscaledDeltaTime)
        {
            onUpdate(t / duration);
            yield return null;
        }
        onDone();
    }

    private void SetAction(string text, bool interactable)
    {
        actionButton.interactable = interactable;
        actionLabel.text = text;
    }

    private static Color RankColor(UnitRank rank) => rank switch
    {
        UnitRank.R => new Color32(58, 157, 255, 255),
        UnitRank.SR => new Color32(188, 97, 255, 255),
        _ => new Color32(255, 214, 67, 255)
    };
}