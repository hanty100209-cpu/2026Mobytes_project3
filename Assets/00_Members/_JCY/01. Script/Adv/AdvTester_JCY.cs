using _00_Members._JCY._01._Script.Gacha;
using _00_Members._KTH._02_Scripts.Data;
using _KTH._02_Scripts;
using GoogleMobileAds.Api;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;
using UnityEngine.UI;
using AdReward = GoogleMobileAds.Api.Reward;

//AI 사용했고 , 공삭 문서랑 AI말 들으면서 최대한 이해하려고 노력했다~~ 이해하고있다~~~
public class AdvTester_JCY : MonoBehaviour
{
    // ─────────────────────────────────────────────
    // 1) 광고 단위 ID: 플랫폼마다 다름 (아래는 구글 공식 "테스트" ID)
    // ─────────────────────────────────────────────
#if UNITY_ANDROID
    private const string AdUnitId = "ca-app-pub-3940256099942544/5224354917";
#elif UNITY_IPHONE
    private const string AdUnitId = "ca-app-pub-3940256099942544/1712485313";
#else
    private const string AdUnitId = "unused";
#endif

    [SerializeField] private Button showAdButton;
    [SerializeField] private TextMeshProUGUI statusText;
    [SerializeField] private Image rewardIcon;
    [SerializeField] private UnitDataSO rewardSo;

    [Header("보상 획득 연출")]
    [Tooltip("광고 보상을 받으면 잠깐 켜졌다가 꺼지는 UI (비워두면 연출 없음)")]
    [SerializeField] private GameObject rewardEffectUI;
    [SerializeField] private float rewardEffectDuration = 3f;

    // ── 내부 상태 ──
    private RewardedAd _rewardedAd;
    private bool _isLoading;
    private bool showing;
    private bool received;
    private bool _adWatched; // 광고를 한 번 보면 true → 이후 버튼 비활성화 (계정 세이브에 저장)
    private bool _adsInitialized;
    private SaveManager _saveManager;
    private bool _adOpen;               // 광고 전체화면이 떠 있는 동안 true
    private bool _rewardEffectPending;  // 보상은 받았는데 아직 연출을 못 띄운 상태
    private Coroutine _rewardEffectRoutine;

    private const string AdWatchedKey = "AdRewardWatched";

    private void OnEnable()
    {
        if (showAdButton == null || rewardSo == null) return;
        if (rewardIcon != null) rewardIcon.sprite = rewardSo.Visual.Icon;
        LocalizationSettings.SelectedLocaleChanged += RefreshReward;
        _saveManager = SaveManager.Instance;
        _saveManager.CurrentDataChanged += LoadWatched;
        LoadWatched();
        RefreshReward(null);
    }

    private void OnDisable()
    {
        LocalizationSettings.SelectedLocaleChanged -= RefreshReward;
        // 종료 중 Instance 호출 시 새 오브젝트가 생기므로 받아둔 참조로 해제
        if (_saveManager != null) _saveManager.CurrentDataChanged -= LoadWatched;

        // 연출 도중 꺼지면 코루틴이 멈추므로 UI가 남지 않게 정리
        if (_rewardEffectRoutine != null)
        {
            StopCoroutine(_rewardEffectRoutine);
            _rewardEffectRoutine = null;
        }
        if (rewardEffectUI != null) rewardEffectUI.SetActive(false);
    }

    // 세이브에서 시청 여부를 읽어와 버튼 상태에 반영 (로그인/불러오기 끝났을 때도 다시 호출됨)
    private void LoadWatched()
    {
        if (this == null || _saveManager == null) return;
        _adWatched = _saveManager.CurrentData.Get(AdWatchedKey, false);

        if (_adWatched) SetReady(false);
        else if (_adsInitialized && _rewardedAd == null) LoadRewardedAd();      // 다른 계정 등으로 풀렸으면 광고 다시 준비
        else SetReady(!showing && _rewardedAd != null && _rewardedAd.CanShowAd());
    }

    private void SaveWatched()
    {
        if (_saveManager == null) return;
        _saveManager.CurrentData.Set(AdWatchedKey, true);
        _saveManager.Save();   // 보상으로 받은 유닛도 같이 저장됨
    }

    private void RefreshReward(Locale _)
    {
        if (statusText != null)
            statusText.text = received ? L10n.Get("ad_earned", "획득 완료") : rewardSo.LocalizedName;
    }

    private void SetReady(bool ready)
    {
        if (showAdButton != null) showAdButton.interactable = ready && !received && !_adWatched && rewardSo != null;
    }
    // 로드된 광고를 보관하는 변수

    // ─────────────────────────────────────────────
    // 2) 초기화: 앱 시작 시 딱 한 번
    // ─────────────────────────────────────────────
    private void Start()
    {
        if (showAdButton == null || rewardSo == null) return;
        // 광고 이벤트를 Unity 메인 스레드에서 실행 (UI·GameObject를 안전하게 다룰 수 있음)
        SetReady(false);
        MobileAds.RaiseAdEventsOnUnityMainThread = true;

        MobileAds.Initialize((InitializationStatus initStatus) =>
        {
            Debug.Log("Google Mobile Ads 초기화 완료");
            if (this == null) return;
            _adsInitialized = true;
            LoadRewardedAd();   // 초기화가 끝난 뒤에 첫 광고를 미리 로드
        });
    }

    // ─────────────────────────────────────────────
    // 3) 광고 로드
    // ─────────────────────────────────────────────
    public void LoadRewardedAd()
    {
        if (this == null || _isLoading || _adWatched || showAdButton == null || rewardSo == null) return;
        showing = false;
        SetReady(false);
        _isLoading = true;
        CancelInvoke(nameof(LoadRewardedAd));
        // 이전 광고 객체가 남아 있으면 정리 (메모리 누수 방지)
        if (_rewardedAd != null)
        {
            _rewardedAd.Destroy();
            _rewardedAd = null;
        }

        Debug.Log("보상형 광고 로드 시작");

        // 요청 객체는 로드할 때마다 새로 생성
        var adRequest = new AdRequest();

        RewardedAd.Load(AdUnitId, adRequest, (RewardedAd ad, LoadAdError error) =>
        {
            if (this == null) { ad?.Destroy(); return; }
            _isLoading = false;
            if (error != null || ad == null)
            {
                Invoke(nameof(LoadRewardedAd), 15f);
                Debug.LogError("보상형 광고 로드 실패: " + error);
                return;
            }

            Debug.Log("보상형 광고 로드 성공: " + ad.GetResponseInfo());

            _rewardedAd = ad;                 // ★ 꼭 저장해야 나중에 Show 가능
            RegisterEventHandlers(_rewardedAd);
            SetReady(true);
        });
    }

    // ─────────────────────────────────────────────
    // 4) 광고 표시 (버튼 OnClick 등에 연결)  
    // ─────────────────────────────────────────────
    public void ShowRewardedAd()
    {   
        if (showing || received || _adWatched || rewardSo == null) return;
        if (_rewardedAd != null && _rewardedAd.CanShowAd())
        {
            showing = true;
            _adOpen = true;
            SetReady(false);
            _rewardedAd.Show((AdReward  reward) =>
            {
                // 사용자가 광고를 끝까지 봐서 보상을 받을 자격이 생김
                Debug.Log($"보상 획득: {reward.Amount} {reward.Type}");
                if (this != null) GiveReward(reward);
            });
        }
        else
        {
            LoadRewardedAd();
            Debug.Log("광고가 아직 준비되지 않았습니다.");
        }
    }

    // 실제 게임 보상 처리
    private void GiveReward(AdReward  reward)
    { 
        if (received || _adWatched) return;
        received = true;
        _adWatched = true;
        SetReady(false);
        GachaManager_JCY.Instance._charactorCollector.Collect(rewardSo);
        SaveWatched();
        StartCoroutine(ShowReceipt());

        _rewardEffectPending = true;
        TryShowRewardEffect();
    }

    // 광고 화면이 닫힌 뒤에 연출을 띄움 (광고 뒤에 가려진 채로 3초가 지나가 버리지 않도록)
    private void TryShowRewardEffect()
    {
        if (this == null || !_rewardEffectPending || _adOpen) return;
        _rewardEffectPending = false;
        if (rewardEffectUI == null || !isActiveAndEnabled) return;

        if (_rewardEffectRoutine != null) StopCoroutine(_rewardEffectRoutine);
        _rewardEffectRoutine = StartCoroutine(RewardEffectRoutine());
    }

    private IEnumerator RewardEffectRoutine()
    {
        rewardEffectUI.SetActive(true);
        yield return new WaitForSecondsRealtime(rewardEffectDuration);
        rewardEffectUI.SetActive(false);
        _rewardEffectRoutine = null;
    }

    private IEnumerator ShowReceipt()
    {
        RefreshReward(null);
        yield return new WaitForSecondsRealtime(1.6f);
        received = false;
        RefreshReward(null);
        SetReady(!showing && _rewardedAd != null && _rewardedAd.CanShowAd());
    }

    // ─────────────────────────────────────────────
    // 5) 광고 이벤트 핸들러
    // ─────────────────────────────────────────────
    private void RegisterEventHandlers(RewardedAd ad)
    {
        // 광고로 수익이 발생했을 때
        ad.OnAdPaid += (AdValue adValue) =>
        {
            Debug.Log($"광고 수익: {adValue.Value} {adValue.CurrencyCode}");
        };
        // 노출(임프레션)이 기록됐을 때
        ad.OnAdImpressionRecorded += () => Debug.Log("광고 노출 기록됨");
        // 광고를 클릭했을 때
        ad.OnAdClicked += () => Debug.Log("광고 클릭됨");
        // 전체화면 광고가 열렸을 때 → 게임 일시정지, 사운드 끄기 등
        ad.OnAdFullScreenContentOpened += () => Debug.Log("광고 열림");
        // 광고가 닫혔을 때 → ★ 다음 광고를 미리 로드
        ad.OnAdFullScreenContentClosed += () =>
        {
            Debug.Log("광고 닫힘");
            _adOpen = false;
            TryShowRewardEffect();
            LoadRewardedAd();
        };
        // 광고 표시에 실패했을 때 → 다시 로드
        ad.OnAdFullScreenContentFailed += (AdError error) =>
        {
            Debug.LogError("광고 표시 실패: " + error);
            _adOpen = false;
            TryShowRewardEffect();
            LoadRewardedAd();
        };
    }

    // ─────────────────────────────────────────────
    // 6) 오브젝트가 파괴될 때 정리
    // ─────────────────────────────────────────────
    private void OnDestroy()
    {
        if (_rewardedAd != null)
        {
            _rewardedAd.Destroy();
            _rewardedAd = null;
        }
    }
}

