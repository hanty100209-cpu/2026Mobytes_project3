using System;
using _KTH._02_Scripts.CoreLib;
using UnityEngine;
using UnityEngine.UI;

//간단하고, 기존에ㅣㅆ던 코드 옮기는데 사용해서 AI썼움
public class PopUpManager : MonoSingleton<PopUpManager>
{
    /// <summary>
    /// 팝업을 띄우고 문구를 바로 표시한다.
    /// 버튼을 누르면 팝업이 닫힌 뒤 해당 콜백이 호출된다.
    /// </summary>
    public void Show(PopUp popUp, string message, Action onYes = null, Action onNo = null)
    {
        if (popUp == null)
        {
            Debug.LogWarning("[PopUpManager] PopUp이 null이라 띄울 수 없습니다: " + message);
            return;
        }

        popUp.gameObject.SetActive(true);

        BindButton(popUp, popUp.yesButton, onYes);
        BindButton(popUp, popUp.noButton, onNo);

        if (popUp.messageText != null)
            popUp.messageText.text = message;
    }

    public void Close(PopUp popUp)
    {
        if (popUp == null) return;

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
