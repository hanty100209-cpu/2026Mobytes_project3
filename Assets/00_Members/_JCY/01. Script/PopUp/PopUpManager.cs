using System;
using _KTH._02_Scripts.CoreLib;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

//간단하고, 기존에ㅣㅆ던 코드 옮기는데 사용해서 AI썼움
public class PopUpManager : MonoSingleton<PopUpManager>
{
    [Tooltip("초당 찍히는 글자 수 (DOText 속도)")]
    [SerializeField] private float charsPerSecond = 30f;

    /// <summary>
    /// 팝업을 띄우고 문구를 DOText 효과로 한 글자씩 출력한다.
    /// 버튼을 누르면 팝업이 닫힌 뒤 해당 콜백이 호출된다.
    /// </summary>
    public void Show(PopUp popUp, string message, Action onYes = null, Action onNo = null)
    {
        if (popUp == null)
        {
            Debug.LogWarning("[PopUpManager] PopUp이 null이라 띄울 수 없습니다: " + message);
            return;
        }

        DOTween.Kill(popUp);                 // 이전에 찍히던 문구가 있으면 정리
        popUp.gameObject.SetActive(true);

        BindButton(popUp, popUp.yesButton, onYes);
        BindButton(popUp, popUp.noButton, onNo);

        if (popUp.messageText != null)
        {
            popUp.messageText.text = string.Empty;
            float duration = Mathf.Max(0.05f, message.Length / Mathf.Max(1f, charsPerSecond));

            DOTween.To(() => popUp.messageText.text, x => popUp.messageText.text = x, message, duration)
                   .SetOptions(true)          // 리치텍스트 태그 유지
                   .SetEase(Ease.Linear)
                   .SetUpdate(true)           // timeScale 0이어도 동작
                   .SetTarget(popUp);
        }
    }

    public void Close(PopUp popUp)
    {
        if (popUp == null) return;

        DOTween.Kill(popUp);
        popUp.gameObject.SetActive(false);
    }

    private void BindButton(PopUp popUp, Button button, Action callback)
    {
        if (button == null) return;

        // 코드로 등록한 리스너만 지워짐 → 인스펙터 OnClick에는 함수를 연결하지 말 것(중복 호출됨)
        button.onClick.RemoveAllListeners();
        button.onClick.AddListener(() =>
        {
            Close(popUp);
            callback?.Invoke();
        });
    }
}
