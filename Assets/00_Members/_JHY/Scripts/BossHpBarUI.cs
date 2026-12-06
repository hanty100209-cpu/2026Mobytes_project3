using _JHY.Scripts;
using DG.Tweening;
using TMPro;
using UnityEngine;

/// <summary>
/// 상단 보스 체력바.
/// 보스가 소환(경고 연출이 끝난 뒤)되면 나타나고, 보스 체력에 맞춰 줄어들며, 보스가 죽으면 사라진다.
/// 항상 켜져 있는 오브젝트(BossWarningRoot)에 붙이고, barGroup에는 처음에 꺼져 있는 체력바 패널을 연결한다.
/// </summary>
public class BossHpBarUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private CanvasGroup barGroup;
    [SerializeField] private RectTransform fill;       // 현재 체력 (빨강)
    [SerializeField] private RectTransform fillDelay;  // 깎인 만큼 늦게 따라오는 잔상
    [SerializeField] private TMP_Text hpText;

    [Header("Animation")]
    [SerializeField] private float showDuration = 0.4f;
    [SerializeField] private float slideOffset = 60f;
    [SerializeField] private float delayFollowDuration = 0.45f;
    [SerializeField] private float delayFollowWait = 0.15f;
    [SerializeField] private float hideDelay = 0.8f;
    [SerializeField] private float hideDuration = 0.3f;

    private RectTransform barRect;
    private Vector2 barBasePosition;
    private EnemyFSM boss;
    private JHY_HealthModule bossHealth;
    private Sequence showSequence;
    private Tween delayTween;

    private void Awake()
    {
        barRect = (RectTransform)barGroup.transform;
        barBasePosition = barRect.anchoredPosition;
        barGroup.gameObject.SetActive(false);
    }

    private void OnEnable() => EnemyFSM.OnBossSpawned += HandleBossSpawned;

    private void OnDisable()
    {
        EnemyFSM.OnBossSpawned -= HandleBossSpawned;
        Unbind();
        KillTweens();
    }

    private void Update()
    {
        // 보스가 죽지 않고 풀로 돌아간 경우(스테이지 종료 등) 정리
        if (boss != null && !boss.gameObject.activeInHierarchy)
        {
            Unbind();
            Hide(0f);
        }
    }

    private void HandleBossSpawned(EnemyFSM spawnedBoss)
    {
        Unbind();

        boss = spawnedBoss;
        bossHealth = spawnedBoss.HealthCompo;
        if (bossHealth == null) return;

        bossHealth.OnDamaged += Refresh;
        bossHealth.OnHealed += Refresh;
        bossHealth.OnDead += HandleBossDead;

        SetRatioImmediate(1f);
        UpdateText();
        Show();
    }

    private void HandleBossDead()
    {
        Refresh();
        Unbind();
        Hide(hideDelay);
    }

    private void Refresh()
    {
        if (bossHealth == null) return;

        float ratio = bossHealth.MaxHealth > 0 ? (float)bossHealth.Health / bossHealth.MaxHealth : 0f;
        SetAnchorX(fill, ratio);
        UpdateText();

        delayTween?.Kill();
        if (fillDelay.anchorMax.x < ratio)
        {
            SetAnchorX(fillDelay, ratio); // 회복은 바로 반영
            return;
        }

        delayTween = DOTween.To(() => fillDelay.anchorMax.x, x => SetAnchorX(fillDelay, x), ratio, delayFollowDuration)
            .SetDelay(delayFollowWait)
            .SetEase(Ease.OutQuad);
    }

    private void UpdateText()
    {
        if (hpText == null || bossHealth == null) return;
        hpText.SetText("{0} / {1}", bossHealth.Health, bossHealth.MaxHealth);
    }

    private void Show()
    {
        KillTweens();
        barGroup.gameObject.SetActive(true);
        barGroup.alpha = 0f;
        barRect.anchoredPosition = barBasePosition + new Vector2(0f, slideOffset);

        showSequence = DOTween.Sequence()
            .Join(barGroup.DOFade(1f, showDuration))
            .Join(barRect.DOAnchorPos(barBasePosition, showDuration).SetEase(Ease.OutBack));
    }

    private void Hide(float delay)
    {
        if (!barGroup.gameObject.activeSelf) return;

        showSequence?.Kill();
        showSequence = DOTween.Sequence()
            .AppendInterval(delay)
            .Append(barGroup.DOFade(0f, hideDuration))
            .OnComplete(() =>
            {
                barGroup.gameObject.SetActive(false);
                barRect.anchoredPosition = barBasePosition;
            });
    }

    private void Unbind()
    {
        if (bossHealth != null)
        {
            bossHealth.OnDamaged -= Refresh;
            bossHealth.OnHealed -= Refresh;
            bossHealth.OnDead -= HandleBossDead;
        }

        bossHealth = null;
        boss = null;
    }

    private void SetRatioImmediate(float ratio)
    {
        delayTween?.Kill();
        SetAnchorX(fill, ratio);
        SetAnchorX(fillDelay, ratio);
    }

    private static void SetAnchorX(RectTransform rect, float ratio)
    {
        Vector2 max = rect.anchorMax;
        max.x = Mathf.Clamp01(ratio);
        rect.anchorMax = max;
    }

    private void KillTweens()
    {
        showSequence?.Kill();
        delayTween?.Kill();
    }
}
