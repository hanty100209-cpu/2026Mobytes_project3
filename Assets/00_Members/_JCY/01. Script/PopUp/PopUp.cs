using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 팝업 UI 루트 오브젝트에 붙이는 컴포넌트.
// 표시/닫기/문구 연출은 PopUpManager가 담당하므로 여기서는 참조만 가진다.
public class PopUp : MonoBehaviour
{
    [Tooltip("DOText 효과로 문구가 찍힐 텍스트")]
    public TMP_Text messageText;

    [Tooltip("예 / 확인 버튼 (없으면 비워도 됨)")]
    public Button yesButton;

    [Tooltip("아니오 / 취소 버튼 (없으면 비워도 됨)")]
    public Button noButton;
}
