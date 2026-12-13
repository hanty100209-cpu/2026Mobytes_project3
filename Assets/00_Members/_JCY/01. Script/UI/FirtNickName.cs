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
            // 입력창은 열어둔 채로 경고창만 위에 띄운다.
            panels.OpenOverlay((int)PopupType.NickName);
        }
    }
}
