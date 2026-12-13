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
    private bool isBusy;      // 중복 로그인 방지
    private bool isLinking;   // true면 로그인 대신 게스트 계정에 구글 연동
    
    public TextMeshProUGUI noticeText;     // 유저에게 보여줄 안내 문구
    [SerializeField] private GameObject noticePanel;
    public GameObject linkGoogleButton;    // "구글 연동" 버튼 (게스트일 때만 표시)

    [Header("팝업 (PopUpManager로 띄움)")]
    public PopUp previousLoginPopUp;   // "이전 계정으로 로그인 하시겠어요?" (예/아니오)
    public PopUp noticePopUp;          // 안내 문구 팝업 (확인 버튼만). 비어 있으면 noticeText에 표시

    private void Awake()
    {
        if (previousLoginPopUp != null) previousLoginPopUp.gameObject.SetActive(false);
        if (noticePopUp != null) noticePopUp.gameObject.SetActive(false);

        configuration = new GoogleSignInConfiguration { WebClientId = webClientId, RequestEmail = true, RequestIdToken = true };
        CheckFirebaseDependencies();
    }
    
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
        if (auth == null) { ShowLoginError(); return; }
        isBusy = true;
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
                    try
                    {
                        GoogleSignIn.Configuration = configuration;   // 이번 실행에서 구글 로그인을 안 했을 수 있으므로 설정
                        GoogleSignIn.DefaultInstance.SignOut();
                    }
                    catch (Exception e)
                    {
                        AddToInformation("Google SignOut Skipped = " + e.Message);
                    }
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
    
   
    
    private async void CheckFirebaseDependencies()
    {
        try
        {
            DependencyStatus status = await FirebaseApp.CheckAndFixDependenciesAsync();
            if (status != DependencyStatus.Available)
            {
                AddToInformation("Could not resolve all Firebase dependencies: " + status);
                return;
            }

            auth = FirebaseAuth.DefaultInstance;

            RefreshButtons();
            // 이전 계정 팝업은 시작할 때 띄우지 않고, 구글 로그인 버튼을 눌렀을 때 띄움 (SignInWithGoogle)
        }
        catch (Exception e)
        {
            AddToInformation("Dependency check was not completed. Error : " + e.Message);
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

        try
        {
            GoogleSignIn.Configuration = configuration;
            GoogleSignIn.DefaultInstance.SignOut();
        }
        catch (Exception e)
        {
            AddToInformation("Google SignOut Skipped = " + e.Message);
        }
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

    public void SignOutFromGoogle()
    {
        if (auth != null && auth.CurrentUser != null && auth.CurrentUser.IsAnonymous)
        {
            ShowNotice(L10n.Get("login_guest_logout_warning", "게스트 계정은 로그아웃하면 데이터가 사라집니다. 구글 계정을 연동한 뒤 이용해주세요."));
            return;
        }
        OnSignOut();
    }
 
    public void SignInWithGoogle()
    {
        if (isBusy) return;
        if (auth == null) { ShowLoginError(); return; }

        // 이전에 로그인한 구글 계정이 남아 있으면 먼저 물어봄 (팝업이 연결돼 있을 때만)
        FirebaseUser user = auth.CurrentUser;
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
            GoogleSignIn.Configuration = configuration;
            GoogleSignIn.Configuration.UseGameSignIn = false;
            GoogleSignIn.Configuration.RequestIdToken = true;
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

        GoogleSignIn.DefaultInstance.SignOut();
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
                await auth.CurrentUser.LinkWithCredentialAsync(credential);
                AddToInformation("Link Successful.");
                ShowNotice(L10n.Get("login_link_success", "구글 계정 연동이 완료되었습니다."));
                RefreshButtons();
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
                    ShowNotice(L10n.Get("login_link_already_used", "이미 다른 계정에 연결된 구글 계정입니다."));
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
        FirebaseException fe = e as FirebaseException
                               ?? (e as AggregateException)?.Flatten().InnerExceptions.OfType<FirebaseException>().FirstOrDefault();

        if (fe == null) return false;

        AuthError code = (AuthError)fe.ErrorCode;
        return code == AuthError.CredentialAlreadyInUse
               || code == AuthError.AccountExistsWithDifferentCredentials
               || code == AuthError.EmailAlreadyInUse;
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
    }
}
