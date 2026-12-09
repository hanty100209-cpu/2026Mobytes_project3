using _00_Members._JCY._01._Script.Gacha;
using _00_Members._KTH._02_Scripts.Data;
using GoogleMobileAds.Api;
using TMPro;
using UnityEngine;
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
    [SerializeField] private UnitDataSO rewardSo;

    // ── 내부 상태 ──
    private RewardedAd _rewardedAd;
    private bool _isLoading;
    // 로드된 광고를 보관하는 변수

    // ─────────────────────────────────────────────
    // 2) 초기화: 앱 시작 시 딱 한 번
    // ─────────────────────────────────────────────
    private void Start()
    {
        // 광고 이벤트를 Unity 메인 스레드에서 실행 (UI·GameObject를 안전하게 다룰 수 있음)
        MobileAds.RaiseAdEventsOnUnityMainThread = true;

        MobileAds.Initialize((InitializationStatus initStatus) =>
        {
            Debug.Log("Google Mobile Ads 초기화 완료");
            LoadRewardedAd();   // 초기화가 끝난 뒤에 첫 광고를 미리 로드
        });
    }

    // ─────────────────────────────────────────────
    // 3) 광고 로드
    // ─────────────────────────────────────────────
    public void LoadRewardedAd()
    {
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
            if (error != null || ad == null)
            {
                Debug.LogError("보상형 광고 로드 실패: " + error);
                return;
            }

            Debug.Log("보상형 광고 로드 성공: " + ad.GetResponseInfo());

            _rewardedAd = ad;                 // ★ 꼭 저장해야 나중에 Show 가능
            RegisterEventHandlers(_rewardedAd);
        });
    }

    // ─────────────────────────────────────────────
    // 4) 광고 표시 (버튼 OnClick 등에 연결)  
    // ─────────────────────────────────────────────
    public void ShowRewardedAd()
    {   
        if (_rewardedAd != null && _rewardedAd.CanShowAd())
        {
            _rewardedAd.Show((AdReward  reward) =>
            {
                // 사용자가 광고를 끝까지 봐서 보상을 받을 자격이 생김
                Debug.Log($"보상 획득: {reward.Amount} {reward.Type}");
                GiveReward(reward);
            });
        }
        else
        {
            Debug.Log("광고가 아직 준비되지 않았습니다.");
        }
    }

    // 실제 게임 보상 처리
    private void GiveReward(AdReward  reward)
    { 
        GachaManager_JCY.Instance._charactorCollector.Collect(rewardSo);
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
            LoadRewardedAd();
        };
        // 광고 표시에 실패했을 때 → 다시 로드
        ad.OnAdFullScreenContentFailed += (AdError error) =>
        {
            Debug.LogError("광고 표시 실패: " + error);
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

