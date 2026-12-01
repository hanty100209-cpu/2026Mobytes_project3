using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using _KTH._02_Scripts;
using Firebase;
using Firebase.Auth;
using Google;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
public class GoogleLogeIn : MonoBehaviour
{
    public TextMeshProUGUI infoText;
    public string webClientId = "570383027657-ao9nc3rnvrqnka6shemo093qu1mnoipl.apps.googleusercontent.com";

    private FirebaseAuth auth;
    private GoogleSignInConfiguration configuration;
    private bool isBusy;      // 중복 로그인 방지
    private bool isLinking;   // true면 로그인 대신 게스트 계정에 구글 연동
    
    public TextMeshProUGUI noticeText;     // 유저에게 보여줄 안내 문구
    public GameObject linkGoogleButton;    // "구글 연동" 버튼 (게스트일 때만 표시)

    private void Awake()
    {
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
        if (auth == null || isBusy) return;
        if (auth.CurrentUser != null) return;   // 이미 로그인된 상태면 새로 만들지 않음
        isBusy = true;

        try
        {
            await auth.SignInAnonymouslyAsync();
            AddToInformation("Guest Sign In Successful.");
            await OnLoginSuccess();
        }
        catch (Exception e)
        {
            AddToInformation("Guest Sign In Error = " + e.Message);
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

            // 이전 로그인이 남아 있으면 자동 로그인
            if (auth.CurrentUser != null)
                await OnLoginSuccess();
        }
        catch (Exception e)
        {
            AddToInformation("Dependency check was not completed. Error : " + e.Message);
        }
    }
 
    public void SignOutFromGoogle()
    {
        if (auth != null && auth.CurrentUser != null && auth.CurrentUser.IsAnonymous)
        {
            ShowNotice("게스트 계정은 로그아웃하면 데이터가 사라집니다. 구글 계정을 연동한 뒤 이용해주세요.");
            return;
        }
        OnSignOut();
    }
 
    public void SignInWithGoogle()
    {
        isLinking = false;
        OnSignIn();
    }
    
    private async void OnSignIn()
    {
        if (auth == null || isBusy) return;
        isBusy = true;

        GoogleSignIn.Configuration = configuration;
        GoogleSignIn.Configuration.UseGameSignIn = false;
        GoogleSignIn.Configuration.RequestIdToken = true;
        AddToInformation("Calling SignIn");
        try
        {
            Task<GoogleSignInUser> task = GoogleSignIn.DefaultInstance.SignIn();
            await Task.WhenAny(task);              
            await OnAuthenticationFinished(task);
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
            AddToInformation("Email = " + task.Result.Email);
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
                ShowNotice("구글 계정 연동이 완료되었습니다.");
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
                    ShowNotice("이미 다른 계정에 연결된 구글 계정입니다.");
                else
                    ShowNotice("연동에 실패했습니다. 잠시 후 다시 시도해주세요.");
            }
        }
    }
    
    // 로그인이 확정된 뒤 서버에서 세이브 불러오기
    private async Task OnLoginSuccess()
    {
        AddToInformation(auth.CurrentUser.IsAnonymous ? "Guest Login" : "Google Login");

        await SaveManager.Instance.LoadAsync();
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
    
    private void ShowNotice(string msg)
    {
        AddToInformation(msg);                       // 로그에도 남김
        if (noticeText != null) noticeText.text = msg;
    }

    private void RefreshButtons()
    {
        bool isGuest = auth != null && auth.CurrentUser != null && auth.CurrentUser.IsAnonymous;
        if (linkGoogleButton != null) linkGoogleButton.SetActive(isGuest);
    }
}
