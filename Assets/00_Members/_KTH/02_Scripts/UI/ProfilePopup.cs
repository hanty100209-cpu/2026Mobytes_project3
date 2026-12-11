using Firebase.Auth;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace _00_Members._KTH._02_Scripts.UI
{
    public sealed class ProfilePopup : MonoBehaviour
    {
        [SerializeField] private GameObject infoContent;
        [SerializeField] private GameObject settingsContent;
        [SerializeField] private Image infoTab;
        [SerializeField] private Image settingsTab;
        [SerializeField] private TMP_Text nickname;
        [SerializeField] private TMP_Text userId;
        [SerializeField] private Button copyButton;
        [SerializeField] private TMP_Text inputName;
        [SerializeField] private Panels panels;

        private static readonly Color32 SelectedColor = new(0, 209, 224, 255);
        private static readonly Color32 IdleColor = new(30, 68, 115, 255);
        private string accountId;

        private void OnEnable()
        {
            ShowInfo();
        }

        public void ShowInfo()
        {
            SelectTab(true);
            FirebaseUser account = null;
            try
            {
                account = FirebaseAuth.DefaultInstance.CurrentUser;
            }
            catch (System.InvalidOperationException)
            {
                // Firebase may be unavailable when entering Main 1 directly in the Editor.
            }
            catch (Firebase.FirebaseException)
            {
                // The profile can still open when authentication is unavailable.
            }

            accountId = account?.UserId;
            nickname.text = !string.IsNullOrWhiteSpace(account?.DisplayName)
                ? account.DisplayName
                : account == null ? L10n.Get("profile_no_login", "로그인 정보 없음") : L10n.Get("profile_player", "플레이어");
            userId.text = string.IsNullOrEmpty(accountId) ? "—" : accountId;
            copyButton.interactable = !string.IsNullOrEmpty(accountId);
        }

        public void ShowSettings()
        {
            SelectTab(false);
        }

        public void CopyUserId()
        {
            if (!string.IsNullOrEmpty(accountId))
                GUIUtility.systemCopyBuffer = accountId;
        }

        private void SelectTab(bool showInfo)
        {
            infoContent.SetActive(showInfo);
            settingsContent.SetActive(!showInfo);
            infoTab.color = showInfo ? SelectedColor : IdleColor;
            settingsTab.color = showInfo ? IdleColor : SelectedColor;
        }

        public void NickNameSet()
        {
            if (inputName != null && inputName.text.Length <= 7)
            {
               nickname.text = inputName.text;
            }
            else
            {
                panels.Open((int)PopupType.NickName);
            }
        }
    }
}

