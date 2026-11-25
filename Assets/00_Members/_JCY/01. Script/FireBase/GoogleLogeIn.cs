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

    private void Awake()
    {
        configuration = new GoogleSignInConfiguration { WebClientId = webClientId, RequestEmail = true, RequestIdToken = true };
        CheckFirebaseDependencies();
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
 
    public void SignOutFromGoogle() { OnSignOut(); }
 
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
            // 연동 시: 이미 다른 계정에서 쓰는 구글 계정이면 여기로 와요
            AddToInformation("\nError = " + e.Message);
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
}
