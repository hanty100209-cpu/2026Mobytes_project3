using System.Collections;
using System.Collections.Generic;
using csiimnida.CSILib.SoundManager.RunTime;
using _00_Members._KTH._02_Scripts.Data;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace _00_Members._KTH._02_Scripts.Gacha
{
    public class GachaCard : MonoBehaviour
    {
        [SerializeField] private Button cardButton;
        [SerializeField] private CanvasGroup visibility;
        [SerializeField] private GameObject result;
        [SerializeField] private CanvasGroup resultGroup;
        [SerializeField] private Image revealGlow;
        [SerializeField] private Material ssrShockwaveMaterial;
        [SerializeField] private Image background;
        [SerializeField] private Material closedTintMaterial;
        [SerializeField] private Sprite rBackground;
        [SerializeField] private Sprite srBackground;
        [SerializeField] private Sprite ssrBackground;
        [SerializeField] private Image rankBadge;
        [SerializeField] private Image icon;
        [SerializeField] private TextMeshProUGUI rankText;
        [SerializeField] private TextMeshProUGUI unitNameText;

        private Animator anim;
        private Sprite closedBackground;
        private Sprite openedBackground;
        private Material openedBackgroundMaterial;
        private Color openedBackgroundColor;
        private Color revealColor;
        private float revealDuration;
        private Material normalRevealMaterial;
        private Vector3 normalRevealScale;
        private bool isSsr;
        private string revealSound;
        private HashSet<string> batchSounds;

        private void PlayRevealSound()
        {
            if (batchSounds == null || batchSounds.Add(revealSound))
                SoundManager.Instance?.PlaySound(revealSound);
        }

        private static readonly int SsrShow = Animator.StringToHash("Base Layer.SSRShow");
        // SSR 공개 진동: 짧게 "톡" 한 번, 잠깐 쉬고 길게 "쿵" (밀리초)
        private static readonly long[] SsrVibrationPattern = { 0, 80, 60, 250 };
        private const float SsrFaceTime = 0.50f / 1.39f;
        private const float SsrImpactTime = 0.97f / 1.39f;

        public bool HasAppeared { get; private set; }
        public bool HasRevealed { get; private set; }
        public bool CanOpen => cardButton.interactable;

        private void Awake()
        {
            cardButton.onClick.AddListener(Open);
            cardButton.interactable = false;

            anim = GetComponent<Animator>();
            normalRevealMaterial = revealGlow.material;
            normalRevealScale = revealGlow.rectTransform.localScale;
            closedBackground = background.sprite;
            openedBackgroundMaterial = background.material;
            openedBackgroundColor = background.color;
        }

        private void OnDestroy()
        {
            cardButton.onClick.RemoveListener(Open);
        }

        public void Initialize(UnitDataSO unit, Sprite badge)
        {
            cardButton.interactable = false;
            result.SetActive(false);
            background.sprite = closedBackground;
            isSsr = unit.Rank == UnitRank.SSR;
            batchSounds = null;
            revealSound = unit.Rank.ToString();

            icon.sprite = unit.Visual.Icon;
            rankText.SetText(unit.Rank.ToString());
            unitNameText.SetText(unit.LocalizedName);

            openedBackground = unit.Rank switch
            {
                UnitRank.SR => srBackground,
                UnitRank.SSR => ssrBackground,
                _ => rBackground
            };
            rankBadge.sprite = badge;

            Color closedTint;
            (revealColor, revealDuration, closedTint) = unit.Rank switch
            {
                UnitRank.R => (new Color32(58, 157, 255, 255), 0.46f, new Color32(210, 210, 210, 255)),
                UnitRank.SR => (new Color32(188, 97, 255, 255), 0.71f, new Color32(202, 133, 255, 255)),
                _ => (new Color32(255, 214, 67, 255), 0.93f, new Color32(255, 218, 96, 255))
            };
            closedTint.a = openedBackgroundColor.a;
            background.color = closedTint;
            background.material = closedTintMaterial;
        }

        public void Hide()
        {
            StopAllCoroutines();
            HasAppeared = false;
            HasRevealed = false;
            ResetRevealGlow();
            visibility.alpha = 0f;
            visibility.blocksRaycasts = false;
            cardButton.interactable = false;
            anim.enabled = false;
            transform.localRotation = Quaternion.identity;
        }

        public void Appear()
        {
            anim.enabled = true;
            anim.Play("Open", 0, 0f);
            visibility.alpha = 1f;
        }

        public void OnAppearFinish()
        {
            HasAppeared = true;
            cardButton.interactable = true;
            visibility.blocksRaycasts = true;
        }

        public void Open()
        {
            if (!CanOpen) return;
            // SSR의 전용음은 버튼을 누른 직후가 아니라 애니메이션의 강조 시점에 재생한다.
            SceneAudio.ReserveButtonFeedback();
            OpenInBatch(null);
        }

        public void OpenInBatch(HashSet<string> sounds)
        {
            if (!CanOpen)
                return;

            batchSounds = sounds;
            cardButton.interactable = false;
            StartCoroutine(isSsr ? RevealSsr() : Reveal());
        }

        private IEnumerator RevealSsr()
        {
            if (ssrShockwaveMaterial != null)
            {
                revealGlow.material = ssrShockwaveMaterial;
                // Scale around the centered RectTransform pivot before UI batching.
                revealGlow.rectTransform.localScale = Vector3.Scale(normalRevealScale,
                    new Vector3(1.8f, 1.8f, 1f));
            }

            anim.Play(SsrShow, 0, 0f);
            yield return null;

            bool faceShown = false;
            bool impactPlayed = false;
            var state = anim.GetCurrentAnimatorStateInfo(0);
            while (state.fullPathHash == SsrShow && state.normalizedTime < 1f)
            {
                float progress = state.normalizedTime;
                if (!faceShown && progress >= SsrFaceTime)
                {
                    ShowOpenedBackground();
                    resultGroup.alpha = 1f;
                    result.SetActive(true);
                    faceShown = true;
                }

                if (progress >= SsrImpactTime && !impactPlayed)
                {
                    PlayRevealSound();
                    Vibration_JCY.Vibrate(SsrVibrationPattern, -1);
                    impactPlayed = true;
                }

                if (ssrShockwaveMaterial != null && progress >= SsrImpactTime)
                {
                    revealGlow.color = new Color(1f, 1f, 1f,
                        Mathf.InverseLerp(SsrImpactTime, 1f, progress));
                    revealGlow.enabled = true;
                }

                yield return null;
                state = anim.GetCurrentAnimatorStateInfo(0);
            }

            if (!impactPlayed)
            {
                PlayRevealSound();
                Vibration_JCY.Vibrate(SsrVibrationPattern, -1);
            }
            ResetRevealGlow();
            ShowOpenedBackground();
            resultGroup.alpha = 1f;
            result.SetActive(true);
            HasRevealed = true;
        }

        private void ResetRevealGlow()
        {
            revealGlow.enabled = false;
            revealGlow.material = normalRevealMaterial;
            revealGlow.rectTransform.localScale = normalRevealScale;
        }

        private IEnumerator Reveal()
        {
            PlayRevealSound();
            resultGroup.alpha = 0f;
            result.SetActive(true);
            revealGlow.color = new Color(revealColor.r, revealColor.g, revealColor.b, 0f);
            revealGlow.enabled = true;

            anim.Play("Pop");
            for (float elapsed = 0f; elapsed < revealDuration; elapsed += Time.deltaTime)
            {
                float progress = elapsed / revealDuration;
                // CardReveal reads vertex alpha as the animation progress.
                revealGlow.color = new Color(revealColor.r, revealColor.g, revealColor.b, progress);
                if (progress >= 0.12f && background.sprite != openedBackground)
                    ShowOpenedBackground();

                resultGroup.alpha = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.12f, 0.58f, progress));
                yield return null;
            }

            revealGlow.enabled = false;
            ShowOpenedBackground();
            resultGroup.alpha = 1f;
            HasRevealed = true;
        }

        private void ShowOpenedBackground()
        {
            background.sprite = openedBackground;
            background.material = openedBackgroundMaterial;
            background.color = openedBackgroundColor;
        }
    }
}
