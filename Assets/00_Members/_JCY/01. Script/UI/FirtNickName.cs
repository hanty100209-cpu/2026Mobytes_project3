using _00_Members._KTH._02_Scripts.UI;
using TMPro;
using UnityEngine;

public class FirtNickName : MonoBehaviour
{
    [SerializeField] private TMP_InputField inputName;
    [SerializeField] private TMP_Text nickname;
    [SerializeField] private Panels panels;
    public void NickNameSet()
    {
        if (inputName != null && ProfilePopup.TrySaveNickname(inputName.text, nickname))
        {
            panels.Close();
        }
        else
        {
            // 확인 버튼 OnClick에 입력창 SetActive(false)가 먼저 걸려 있어도 다시 켜서 남겨둔다.
            if (!gameObject.activeSelf) gameObject.SetActive(true);

            // 입력창은 열어둔 채로 경고창만 위에 띄운다.
            panels.OpenOverlay((int)PopupType.NickName);
        }
    }
}
