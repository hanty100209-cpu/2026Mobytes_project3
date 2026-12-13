using Firebase.Auth;
using _KTH._02_Scripts;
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
        [SerializeField] private TMP_InputField inputName;
        [SerializeField] private GameObject nicknameEditor;
        [SerializeField] private Panels panels;

        private static readonly Color32 SelectedColor = new(64, 208, 255, 255);
        private static readonly Color32 IdleColor = new(76, 98, 150, 255);
        private const string NicknameKey = "Profile.Nickname";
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
            string defaultName = !string.IsNullOrWhiteSpace(account?.DisplayName)
                ? account.DisplayName
                : account == null ? L10n.Get("profile_no_login", "로그인 정보 없음") : L10n.Get("profile_player", "플레이어");
            nickname.text = SaveManager.Instance.CurrentData.Get(NicknameKey, defaultName);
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
            if (nicknameEditor != null) nicknameEditor.SetActive(false);
            infoContent.SetActive(showInfo);
            settingsContent.SetActive(!showInfo);
            infoTab.color = showInfo ? SelectedColor : IdleColor;
            settingsTab.color = showInfo ? IdleColor : SelectedColor;
        }

        public void EditNickname()
        {
            nicknameEditor.SetActive(true);
            inputName.SetTextWithoutNotify(SaveManager.Instance.CurrentData.Get(NicknameKey, ""));
            inputName.ActivateInputField();
        }

        internal static bool TrySaveNickname(string value, TMP_Text display)
        {
            string name = value?.Trim();
            if (string.IsNullOrEmpty(name) || name.Length > 6) return false;
            var save = SaveManager.Instance;
            save.CurrentData.Set(NicknameKey, name);
            save.Save();
            if (display != null) display.text = name;
            return true;
        }

        public void NickNameSet()
        {
            if (nicknameEditor != null) nicknameEditor.SetActive(false);
            if (inputName == null || !TrySaveNickname(inputName.text, nickname))
                panels.Open((int)PopupType.NickName);
        }
    }
}

