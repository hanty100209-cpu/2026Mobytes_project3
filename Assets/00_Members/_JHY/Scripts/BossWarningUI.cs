using _00_Members._JJB.Script;
using DG.Tweening;
using System;
using UnityEngine;

public class BossWarningUI : MonoBehaviour
{
    [SerializeField] private CanvasGroup warningGroup;
    [SerializeField] private float blinkDuration = 0.25f;
    [SerializeField] private int blinkCount = 4;

    private Tween blinkTween;

    private void OnEnable() => JJBWaveManager.Instance.OnBossIncoming += Show;
    private void OnDisable()
    {
        JJBWaveManager.Instance.OnBossIncoming -= Show;
        blinkTween?.Kill();
    }

    private void Show(Action onComplete)
    {
        blinkTween?.Kill();
        warningGroup.gameObject.SetActive(true);
        warningGroup.alpha = 0f;

        blinkTween = warningGroup.DOFade(1f, blinkDuration)
            .SetLoops(blinkCount * 2, LoopType.Yoyo)
            .OnComplete(() =>
            {
                warningGroup.gameObject.SetActive(false);
                onComplete?.Invoke();
            });
    }
}
