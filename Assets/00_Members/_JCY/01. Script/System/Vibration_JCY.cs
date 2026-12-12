using UnityEngine;

// 안드로이드 진동 도우미. 설정의 "진동" 토글이 꺼져 있으면 어떤 진동도 울리지 않는다.
public static class Vibration_JCY
{
    // 설정 값이 저장되는 PlayerPrefs 키 (1 = 켜짐, 0 = 꺼짐, 저장된 적 없으면 켜짐)
    public const string PrefKey = "VibrationEnabled";

    // 길이를 정하지 않고 부를 때의 기본 진동 길이 (밀리초)
    private const long DefaultMilliseconds = 300;

    public static bool IsEnabled
    {
        get => PlayerPrefs.GetInt(PrefKey, 1) == 1;
        set
        {
            PlayerPrefs.SetInt(PrefKey, value ? 1 : 0);
            PlayerPrefs.Save();
            if (!value) Cancel(); // 끄는 순간 울리고 있던 진동도 멈춘다
        }
    }

#if UNITY_ANDROID && !UNITY_EDITOR
    public static AndroidJavaClass AndroidPlayer = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
    public static AndroidJavaObject AndroidcurrentActivity = AndroidPlayer.GetStatic<AndroidJavaObject>("currentActivity");
    public static AndroidJavaObject AndroidVibrator = AndroidcurrentActivity.Call<AndroidJavaObject>("getSystemService", "vibrator");
#endif

    // 기본 길이로 한 번 울림
    public static void Vibrate()
    {
        if (!IsEnabled) return;

#if UNITY_ANDROID && !UNITY_EDITOR
        // 안드로이드 Vibrator에는 인자 없는 vibrate()가 없어서 길이를 꼭 넘겨야 한다
        AndroidVibrator.Call("vibrate", DefaultMilliseconds);
#else
        Handheld.Vibrate();
#endif
    }

    // 정한 길이(밀리초)만큼 한 번 울림. 예) Vibrate(50) = 짧게 "톡"
    public static void Vibrate(long milliseconds)
    {
        if (!IsEnabled) return;

#if UNITY_ANDROID && !UNITY_EDITOR
        AndroidVibrator.Call("vibrate", milliseconds);
#else
        Handheld.Vibrate();
#endif
    }

    // 패턴 진동. pattern = {쉬기, 울리기, 쉬기, 울리기, ...} (밀리초)
    // repeat = 반복을 시작할 pattern 칸 번호, -1이면 한 번만
    public static void Vibrate(long[] pattern, int repeat)
    {
        if (!IsEnabled) return;

#if UNITY_ANDROID && !UNITY_EDITOR
        AndroidVibrator.Call("vibrate", pattern, repeat);
#else
        Handheld.Vibrate();
#endif
    }

    // 울리고 있는 진동을 멈춤
    public static void Cancel()
    {
#if UNITY_ANDROID && !UNITY_EDITOR
        AndroidVibrator.Call("cancel");
#endif
    }
}
