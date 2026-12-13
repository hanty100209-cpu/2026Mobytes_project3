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
        csiimnida.CSILib.SoundManager.RunTime.SoundManager.Instance?.PlaySound("BossAppear");
        // 보스 경고: 두근두근 세 번 진동
        Vibration_JCY.Vibrate(new long[] { 0, 200, 150, 200, 150, 200 }, -1);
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
