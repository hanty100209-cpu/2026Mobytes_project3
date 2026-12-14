using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using _KTH._02_Scripts;
using _KTH._02_Scripts.Loading;
using _00_Members._Tutorial;
using Firebase;
using Firebase.Auth;
using Google;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
public class GoogleLogeIn : MonoBehaviour
{
    [SerializeField] private int mainSceneIndex = 1;   // 로그인 후 이동할 신 번호 (Build Settings 기준)
    public TextMeshProUGUI infoText;
    public string webClientId = "570383027657-ao9nc3rnvrqnka6shemo093qu1mnoipl.apps.googleusercontent.com";

    private FirebaseAuth auth;
    private GoogleSignInConfiguration configuration;
    private Task<bool> firebaseInitTask;  
    private const int FirebaseInitTimeoutMs = 15000;   
    private bool isBusy;    
    private bool isLinking;   
    
    public TextMeshProUGUI noticeText;    
    [SerializeField] private GameObject noticePanel;
    public GameObject linkGoogleButton;    

    [Header("팝업 (PopUpManager로 띄움)")]
    public PopUp previousLoginPopUp;   
    public PopUp noticePopUp;

    [Header("게스트 → 구글 연동 팝업")]
    [Tooltip("게스트 상태에서 구글 로그인 시: 예 = 연동(데이터 유지), 아니오 = 전환 경고 팝업으로")]
    public PopUp linkAskPopUp;
    [Tooltip("연동 없이 구글 계정으로 전환할 때 경고: 예 = 전환(게스트 데이터 사라짐), 아니오 = 취소")]
    public PopUp switchWarnPopUp;

    [Header("계정 삭제 팝업")]
    [Tooltip("계정 삭제 경고: 예 = 삭제, 아니오 = 취소. 비워두면 switchWarnPopUp을 대신 사용")]
    public PopUp deleteWarnPopUp;
    [Tooltip("계정 삭제 버튼. 게스트든 구글이든 로그인된 계정이 있을 때만 보임")]
    public GameObject deleteAccountButton;

    private void Awake()
    {
        if (deleteAccountButton != null) deleteAccountButton.SetActive(false);   // Firebase 준비 후 RefreshButtons에서 결정
        if (deleteWarnPopUp != null) deleteWarnPopUp.gameObject.SetActive(false);
        if (previousLoginPopUp != null) previousLoginPopUp.gameObject.SetActive(false);
        if (noticePopUp != null) noticePopUp.gameObject.SetActive(false);
        if (linkAskPopUp != null) linkAskPopUp.gameObject.SetActive(false);
        if (switchWarnPopUp != null) switchWarnPopUp.gameObject.SetActive(false);

        configuration = new GoogleSignInConfiguration
        {
            WebClientId = webClientId,
            RequestEmail = true,
            RequestIdToken = true,
            UseGameSignIn = false
        };
        firebaseInitTask = InitFirebaseAsync();
    }

    // auth가 준비될 때까지 기다림. 앱을 켜자마자 버튼을 눌러도 오류 대신 준비가 끝난 뒤 진행됨
    private async Task<bool> WaitForAuthReady()
    {
        if (auth != null) return true;

        // 이전 준비가 실패했으면 다시 시도
        if (firebaseInitTask == null || (firebaseInitTask.IsCompleted && !firebaseInitTask.Result))
            firebaseInitTask = InitFirebaseAsync();

        Task finished = await Task.WhenAny(firebaseInitTask, Task.Delay(FirebaseInitTimeoutMs));
        if (finished != firebaseInitTask)
        {
            AddToInformation("Firebase init timeout.");
            return false;
        }

        return firebaseInitTask.Result && auth != null;
    }

    // 구글 플러그인이 기억하고 있는 마지막 계정을 지워서, SignIn() 때 계정 선택 창이 항상 뜨게 함
    // (Firebase 로그인 상태는 건드리지 않음)
    private void ForgetCachedGoogleAccount()
    {
        try
        {
            GoogleSignIn.Configuration = configuration;
            GoogleSignIn.DefaultInstance.SignOut();   // 플러그인 내부에서 Configuration을 null로 비움
        }
        catch (Exception e)
        {
            AddToInformation("Google SignOut Skipped = " + e.Message);
        }
        GoogleSignIn.Configuration = configuration;   // 비워진 설정을 다시 넣음
    }
    // 게스트 계정에 구글 계정을 붙임. UserId가 그대로라 Firestore 세이브도 그대로 유지됨
    // (다른 씬의 "구글 계정 연동" 버튼에서도 이 함수를 연결해서 쓸 수 있음)
    public void LinkGoogleAccount()
    {
        if (auth == null || isBusy) return;
        if (auth.CurrentUser == null || !auth.CurrentUser.IsAnonymous) return;  // 게스트만 연동 가능

        isLinking = true;
        OnSignIn();
    }
    
    public async void SignInAsGuest()
    {
        if (isBusy) return;
        isBusy = true;

        // Firebase 준비 전에 눌렀으면 준비가 끝날 때까지 기다림
        if (!await WaitForAuthReady())
        {
            isBusy = false;
            ShowLoginError();
            return;
        }

        if (previousLoginPopUp != null) PopUpManager.Instance.Close(previousLoginPopUp);

        try
        {
            FirebaseUser current = auth.CurrentUser;

            if (current != null && current.IsAnonymous)
            {
                // 기존 게스트 계정이 남아 있으면 새로 만들지 않고 그대로 사용
                AddToInformation("Reuse Existing Guest Account.");
            }
            else
            {
                if (current != null)
                {
                    // 구글 계정이 남아 있는 상태에서 게스트를 선택한 경우: 구글 세션만 정리
                    // (이번 실행에서 세이브를 불러오지 않았으므로 SaveAsync 하지 않음 - 서버 데이터 덮어쓰기 방지)
                    ForgetCachedGoogleAccount();
                    auth.SignOut();
                }

                await auth.SignInAnonymouslyAsync();
                AddToInformation("Guest Sign In Successful.");
            }

            await OnLoginSuccess();
        }
        catch (Exception e)
        {
            AddToInformation("Guest Sign In Error = " + e.Message);
            ShowLoginError();
        }
        finally
        {
            isBusy = false;
        }
    }
    
   
    
    // Firebase 준비. 성공하면 auth를 채우고 true를 돌려줌
    private async Task<bool> InitFirebaseAsync()
    {
        try
        {
            DependencyStatus status = await FirebaseApp.CheckAndFixDependenciesAsync();
            if (status != DependencyStatus.Available)
            {
                AddToInformation("Could not resolve all Firebase dependencies: " + status);
                return false;
            }

            auth = FirebaseAuth.DefaultInstance;
            AddToInformation("Firebase Ready.");

            if (this != null) RefreshButtons();
            // 이전 계정 팝업은 시작할 때 띄우지 않고, 구글 로그인 버튼을 눌렀을 때 띄움 (SignInWithGoogle)
            return true;
        }
        catch (Exception e)
        {
            AddToInformation("Dependency check was not completed. Error : " + e.Message);
            return false;
        }
    }
 
    private void ShowPreviousLoginPopup()
    {
        if (previousLoginPopUp == null)
        {
            Debug.LogWarning("previousLoginPopUp이 연결되지 않았습니다. 이전 계정 자동 로그인을 건너뜁니다.");
            return;
        }

        FirebaseUser user = auth.CurrentUser;
        string account = user.IsAnonymous
            ? L10n.Get("login_guest_account", "게스트 계정")
            : (string.IsNullOrEmpty(user.Email) ? L10n.Get("login_google_account", "구글 계정") : user.Email);

        PopUpManager.Instance.Show(previousLoginPopUp,
            L10n.Get("login_previous_account", "이전 계정({0})으로 로그인 하시겠어요?", account),
            onYes: OnClickPreviousLoginYes,
            onNo: OnClickPreviousLoginNo);   // 아니오: 다른 구글 계정으로 새로 로그인
    }

    // 팝업 "아니오": 이전 구글 세션을 정리하고 계정 선택부터 다시 진행
    // (이번 실행에서 세이브를 불러오지 않았으므로 SaveAsync 하지 않음 - 서버 데이터 덮어쓰기 방지)
    private void OnClickPreviousLoginNo()
    {
        if (auth == null || isBusy) return;

        ForgetCachedGoogleAccount();
        auth.SignOut();

        isLinking = false;
        OnSignIn();
    }

    // 팝업 "예"
    private async void OnClickPreviousLoginYes()
    {
        if (auth == null || auth.CurrentUser == null || isBusy) return;
        isBusy = true;

        try
        {
            await OnLoginSuccess();
        }
        catch (Exception e)
        {
            AddToInformation("Previous Login Error = " + e.Message);
        }
        finally
        {
            isBusy = false;
        }
    }

    // ───────── 게스트 → 구글 연동 팝업 ─────────

    // 게스트 상태에서 구글 로그인 버튼을 눌렀을 때: 연동할지 먼저 물어봄
    private void ShowLinkAskPopup()
    {
        if (linkAskPopUp == null)
        {
            // 팝업이 연결 안 돼 있으면 데이터를 지키는 쪽(연동)으로 진행
            Debug.LogWarning("linkAskPopUp이 연결되지 않았습니다. 바로 연동을 진행합니다.");
            LinkGoogleAccount();
            return;
        }

        PopUpManager.Instance.Show(linkAskPopUp,
            L10n.Get("login_link_ask", "지금 게스트 데이터를 구글 계정에 연동할까요?\n연동하면 데이터가 그대로 유지됩니다."),
            onYes: LinkGoogleAccount,            // 예: 연동 (데이터 유지)
            onNo: ShowSwitchWarnPopup);          // 아니오: 연동 없이 전환할지 한 번 더 확인
    }

    // 연동하지 않고 다른 구글 계정으로 바꿀 때 경고
    private void ShowSwitchWarnPopup()
    {
        if (switchWarnPopUp == null)
        {
            Debug.LogWarning("switchWarnPopUp이 연결되지 않았습니다. 전환을 취소합니다.");
            return;
        }

        PopUpManager.Instance.Show(switchWarnPopUp,
            L10n.Get("login_switch_warning", "연동하지 않고 구글 계정으로 로그인하면\n게스트 데이터는 사라집니다. 계속할까요?"),
            onYes: SwitchToGoogleWithoutLink,    // 예: 게스트 버리고 구글 로그인
            onNo: null);                         // 아니오: 취소 (게스트 그대로)
    }

    // 게스트를 버리고 구글 계정으로 로그인 (SignInWithCredential이 현재 사용자를 바꿈)
    private void SwitchToGoogleWithoutLink()
    {
        if (auth == null || isBusy) return;

        isLinking = false;
        OnSignIn();
    }

    // 연동하려던 구글 계정이 이미 다른 데이터에 연결돼 있을 때: 그 계정으로 로그인할지 물어봄
    private void ShowAlreadyInUsePopup(Credential credential)
    {
        if (switchWarnPopUp == null)
        {
            ShowNotice(L10n.Get("login_link_already_used", "이미 다른 계정에 연결된 구글 계정입니다."));
            return;
        }

        PopUpManager.Instance.Show(switchWarnPopUp,
            L10n.Get("login_link_already_used_switch", "이미 데이터가 있는 구글 계정입니다.\n그 계정으로 로그인하면 게스트 데이터는 사라집니다. 로그인할까요?"),
            onYes: () => SignInWithExistingCredential(credential),
            onNo: null);
    }

    // 계정 선택 창을 다시 띄우지 않고, 방금 고른 구글 계정으로 바로 로그인
    private async void SignInWithExistingCredential(Credential credential)
    {
        if (auth == null || isBusy) return;
        isBusy = true;

        try
        {
            await auth.SignInWithCredentialAsync(credential);
            AddToInformation("Sign In Successful (existing Google account).");
            await OnLoginSuccess();
        }
        catch (Exception e)
        {
            AddToInformation("Existing Account Sign In Error = " + e.Message);
            ShowLoginError();
        }
        finally
        {
            isBusy = false;
        }
    }

    // ───────── 계정 삭제 ─────────

    // "계정 삭제" 버튼에 연결. 경고 팝업을 띄우고 "예"를 누르면 삭제
    public async void DeleteAccount()
    {
        if (isBusy) return;

        isBusy = true;
        bool ready = await WaitForAuthReady();
        isBusy = false;
        if (this == null) return;
        if (!ready) { ShowLoginError(); return; }

        if (auth.CurrentUser == null)
        {
            ShowNotice(L10n.Get("account_delete_no_user", "삭제할 계정이 없습니다."));
            return;
        }

        PopUp popUp = deleteWarnPopUp != null ? deleteWarnPopUp : switchWarnPopUp;
        if (popUp == null)
        {
            Debug.LogWarning("deleteWarnPopUp이 연결되지 않았습니다. 계정 삭제를 취소합니다.");
            return;
        }

        PopUpManager.Instance.Show(popUp,
            L10n.Get("account_delete_warning", "계정을 삭제하면 모든 게임 데이터가 사라지며\n되돌릴 수 없습니다. 정말 삭제할까요?"),
            onYes: ConfirmDeleteAccount,
            onNo: null);
    }

    private async void ConfirmDeleteAccount()
    {
        if (auth == null || auth.CurrentUser == null || isBusy) return;
        isBusy = true;

        try
        {
            FirebaseUser user = auth.CurrentUser;

            // 1) 서버 세이브 삭제 (Auth 계정을 먼저 지우면 권한이 없어 문서를 못 지움)
            await FirestoreSaveService.Instance.DeleteAsync();

            // 2) Auth 계정 삭제. 구글 계정은 로그인한 지 오래되면 재인증이 필요함
            try
            {
                await user.DeleteAsync();
            }
            catch (Exception e) when (!user.IsAnonymous && IsRequiresRecentLogin(e))
            {
                AddToInformation("Delete needs recent login. Reauthenticating...");
                Credential credential = await GetFreshGoogleCredential();
                if (credential == null)
                {
                    ShowNotice(L10n.Get("account_delete_reauth_failed", "본인 확인이 필요합니다. 다시 시도해주세요."));
                    return;
                }
                await user.ReauthenticateAsync(credential);
                await user.DeleteAsync();
            }

            // 3) 로컬 상태 정리 (저장이 다시 일어나지 않도록 ResetData로 막음)
            SaveManager.Instance.ResetData();
            ForgetCachedGoogleAccount();
            auth.SignOut();
            RefreshButtons();

            AddToInformation("Account Deleted.");
            ShowNotice(L10n.Get("account_delete_success", "계정이 삭제되었습니다."));
        }
        catch (Exception e)
        {
            AddToInformation("Delete Account Error = " + e.Message);
            ShowNotice(L10n.Get("account_delete_failed", "계정 삭제에 실패했습니다. 잠시 후 다시 시도해주세요."));
        }
        finally
        {
            isBusy = false;
        }
    }

    // 재인증용: 구글 계정 선택 창을 띄워 새 자격 증명을 받아옴 (취소/실패 시 null)
    private async Task<Credential> GetFreshGoogleCredential()
    {
        ForgetCachedGoogleAccount();
        Task<GoogleSignInUser> task = GoogleSignIn.DefaultInstance.SignIn();
        try { await task; } catch { /* 아래에서 상태로 판단 */ }

        if (task.IsFaulted || task.IsCanceled || task.Result == null) return null;
        return GoogleAuthProvider.GetCredential(task.Result.IdToken, null);
    }

    private static bool IsRequiresRecentLogin(Exception e)
    {
        FirebaseException fe = FindFirebaseException(e);
        return fe != null && (AuthError)fe.ErrorCode == AuthError.RequiresRecentLogin;
    }

    // ─────────────────────────────────────────

    public void SignOutFromGoogle()
    {
        if (auth != null && auth.CurrentUser != null && auth.CurrentUser.IsAnonymous)
        {
            ShowNotice(L10n.Get("login_guest_logout_warning", "게스트 계정은 로그아웃하면 데이터가 사라집니다. 구글 계정을 연동한 뒤 이용해주세요."));
            return;
        }
        OnSignOut();
    }
 
    public async void SignInWithGoogle()
    {
        if (isBusy) return;

        // Firebase 준비 전에 눌렀으면 준비가 끝날 때까지 기다림 (기다리는 동안 중복 클릭 막기)
        isBusy = true;
        bool ready = await WaitForAuthReady();
        isBusy = false;
        if (this == null) return;   // 기다리는 사이 씬이 바뀐 경우
        if (!ready) { ShowLoginError(); return; }

        FirebaseUser user = auth.CurrentUser;

        // 게스트 상태: 연동할지 먼저 물어봄 (데이터 유지 / 전환)
        if (user != null && user.IsAnonymous)
        {
            ShowLinkAskPopup();
            return;
        }

        // 이전에 로그인한 구글 계정이 남아 있으면 먼저 물어봄 (팝업이 연결돼 있을 때만)
        if (user != null && !user.IsAnonymous && previousLoginPopUp != null)
        {
            ShowPreviousLoginPopup();
            return;
        }

        isLinking = false;
        OnSignIn();
    }
    
    private async void OnSignIn()
    {
        if (auth == null || isBusy) return;
        isBusy = true;

        try
        {
            // 플러그인이 기억한 마지막 계정을 지워야 계정 선택 창이 뜸
            // (안 지우면 이전 계정으로 바로 로그인돼서 선택 없이 씬이 넘어감)
            ForgetCachedGoogleAccount();
            AddToInformation("Calling SignIn");
            Task<GoogleSignInUser> task = GoogleSignIn.DefaultInstance.SignIn();
            await Task.WhenAny(task);              
            await OnAuthenticationFinished(task);
        }
        catch (Exception e)
        {
            AddToInformation("Google Sign In Error = " + e.Message);
            ShowLoginError();
        }
        finally
        {
            isBusy = false;
            isLinking = false;
        }
    }
 
    private async void OnSignOut()
    {
        if (auth == null || auth.CurrentUser == null) return;
        AddToInformation("Calling SignOut");

        await SaveManager.Instance.SaveAsync();  
        SaveManager.Instance.ResetData();         

        ForgetCachedGoogleAccount();
        auth.SignOut();
        RefreshButtons();
    }
 
    internal async Task OnAuthenticationFinished(Task<GoogleSignInUser> task)
    {
        if (task.IsFaulted)
        {
            ShowLoginError();
            using (IEnumerator<Exception> enumerator = task.Exception.InnerExceptions.GetEnumerator())
            {
                if (enumerator.MoveNext() && enumerator.Current is GoogleSignIn.SignInException error)
                    AddToInformation("Got Error: " + error.Status + " " + error.Message);
                else
                    AddToInformation("Got Unexpected Exception?!?" + task.Exception);
            }
        }
        else if (task.IsCanceled)
        {
            AddToInformation("Canceled");
        }
        else
        {
            AddToInformation("Welcome: " + task.Result.DisplayName + "!");
            await SignInWithGoogleOnFirebase(task.Result.IdToken);
        }
    }
 
    private async Task SignInWithGoogleOnFirebase(string idToken)
    {
        Credential credential = GoogleAuthProvider.GetCredential(idToken, null);

        try
        {
            if (isLinking)
            {
                // UserId가 그대로 유지되므로 게스트 세이브(Firestore 문서)가 구글 계정 데이터가 됨
                await auth.CurrentUser.LinkWithCredentialAsync(credential);
                AddToInformation("Link Successful.");
                ShowNotice(L10n.Get("login_link_success", "구글 계정 연동이 완료되었습니다."));
                RefreshButtons();

                // 타이틀에서 연동했으면 그 데이터를 불러오고 Main으로 이동
                // (이미 Main 등 게임 안에서 연동했으면 메모리 데이터가 최신이므로 저장만 함)
                if (SceneManager.GetActiveScene().buildIndex == mainSceneIndex)
                    await SaveManager.Instance.SaveAsync();
                else
                    await OnLoginSuccess();
            }
            else
            {
                await auth.SignInWithCredentialAsync(credential);
                AddToInformation("Sign In Successful.");
                await OnLoginSuccess();
            }
        }
        catch (Exception e)
        {
            AddToInformation("\nError = " + e.Message);

            if (isLinking)
            {
                if (IsAlreadyInUse(e))
                    ShowAlreadyInUsePopup(GetUpdatedCredential(e) ?? credential);   // 그 계정으로 로그인할지 물어봄
                else
                    ShowNotice(L10n.Get("login_link_failed", "연동에 실패했습니다. 잠시 후 다시 시도해주세요."));
            }
            else ShowLoginError();
        }
    }
    
    // 로그인이 확정된 뒤 서버에서 세이브를 불러오고 Main 신으로 이동
    private async Task OnLoginSuccess()
    {
        AddToInformation(auth.CurrentUser.IsAnonymous ? "Guest Login" : "Google Login");

        await SaveManager.Instance.LoadAsync();   // 세이브 로드가 끝난 뒤에

        // 이미 Main 신이면 다시 로드하지 않음 (무한 재로딩 방지)
        if (SceneManager.GetActiveScene().buildIndex == mainSceneIndex) return;

        LoadManager loadManager = FindAnyObjectByType<LoadManager>();
        if (loadManager != null && TutorialProgress.Current == TutorialStage.Battle)
        {
            loadManager.LoadTutorial();
            return;
        }

        SceneManager.LoadScene(mainSceneIndex);   // Main 신으로 이동
    }
    
    private void AddToInformation(string str)
    {
        Debug.Log(str);
        if (infoText != null) infoText.text += "\n" + str;
    }
    
    //실패 원인 판별
    private static bool IsAlreadyInUse(Exception e)
    {
        // 연동 충돌 전용 예외 (이미 다른 계정에 연결된 자격 증명)
        if (e is FirebaseAccountLinkException
            || (e as AggregateException)?.Flatten().InnerExceptions.OfType<FirebaseAccountLinkException>().Any() == true)
            return true;

        FirebaseException fe = FindFirebaseException(e);
        if (fe == null) return false;

        AuthError code = (AuthError)fe.ErrorCode;
        return code == AuthError.CredentialAlreadyInUse
               || code == AuthError.AccountExistsWithDifferentCredentials
               || code == AuthError.EmailAlreadyInUse;
    }

    private static FirebaseException FindFirebaseException(Exception e)
    {
        return e as FirebaseException
               ?? (e as AggregateException)?.Flatten().InnerExceptions.OfType<FirebaseException>().FirstOrDefault();
    }

    // 연동 실패 예외에 Firebase가 넣어주는 새 자격 증명 (있으면 이걸로 로그인해야 안전함)
    private static Credential GetUpdatedCredential(Exception e)
    {
        // FirebaseAccountLinkException은 FirebaseException을 상속하지 않으므로 Exception에서 직접 찾음
        FirebaseAccountLinkException le = e as FirebaseAccountLinkException
            ?? (e as AggregateException)?.Flatten().InnerExceptions.OfType<FirebaseAccountLinkException>().FirstOrDefault();
        Credential updated = le?.UserInfo?.UpdatedCredential;
        return updated != null && updated.IsValid() ? updated : null;
    }
    
    private void ShowLoginError()
    {
        if (this != null)
            ShowNotice(L10n.Get("login_try_again", "로그인할 수 없습니다. 잠시 후 다시 시도해 주세요."));
    }

    private void HideNotice()
    {
        if (noticePanel != null) noticePanel.SetActive(false);
    }

    private void ShowNotice(string msg)
    {
        AddToInformation(msg);                       // 로그에도 남김

        if (noticePopUp != null)
            PopUpManager.Instance.Show(noticePopUp, msg);
        else if (noticeText != null)
        {
            noticeText.text = msg;
            if (noticePanel != null)
            {
                noticePanel.SetActive(true);
                CancelInvoke(nameof(HideNotice));
                Invoke(nameof(HideNotice), 3f);
            }
        }
    }

    private void RefreshButtons()
    {
        // 구글 로그인 버튼은 항상 보여줌
        // (처음 실행, 게스트, 이전 구글 계정 모두 이 버튼으로 로그인 / 이전 계정이면 버튼을 누를 때 팝업으로 물어봄)
        if (linkGoogleButton != null) linkGoogleButton.SetActive(true);

        // 계정 삭제 버튼은 로그인된 계정(게스트/구글)이 있을 때만 보여줌
        if (deleteAccountButton != null)
            deleteAccountButton.SetActive(auth != null && auth.CurrentUser != null);
    }
}
