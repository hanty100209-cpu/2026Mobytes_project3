using System;
using UnityEngine;

[DefaultExecutionOrder(-10)]
public sealed class AttendanceReporter : MonoBehaviour
{
    private static readonly TimeSpan KoreaOffset = TimeSpan.FromHours(9);
    private static AttendanceReporter instance;

    [SerializeField] private Category category;
    [SerializeField] private TaskTarget target;

#if UNITY_EDITOR
    [SerializeField] private bool testOnEveryPlay;
    [SerializeField] private Achievement attendanceAchievement;
#endif

    private bool initialized;
    private double nextCheckTime;

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void Start()
    {
        if (category == null || target == null)
        {
            Debug.LogError("출석 Category와 Target을 연결하세요.", this);
            enabled = false;
            return;
        }

#if UNITY_EDITOR
        if (testOnEveryPlay)
        {
            var quests = QuestSystem.Instance;
            quests.ReceiveReport(category, target, 1);
            quests.Save();

            enabled = false;
            return;
        }
#endif

        initialized = true;
        CheckNow();
    }

    private void Update()
    {
        if (Time.realtimeSinceStartupAsDouble >= nextCheckTime)
            CheckNow();
    }

    private void OnApplicationPause(bool paused)
    {
        if (!paused && initialized)
            CheckNow();
    }

    private void OnApplicationFocus(bool focused)
    {
        if (focused && initialized)
            CheckNow();
    }

    private void OnDestroy()
    {
        if (instance == this)
            instance = null;
    }

    private void CheckNow()
    {
        nextCheckTime = Time.realtimeSinceStartupAsDouble + 1d;
        TryCheckIn(DateTimeOffset.UtcNow);
    }

    private void TryCheckIn(DateTimeOffset now)
    {
        DateTimeOffset koreanTime = now.ToOffset(KoreaOffset);
        int date = koreanTime.Year * 10000 + koreanTime.Month * 100 + koreanTime.Day;
        var quests = QuestSystem.Instance;

        if (quests == null || quests.LastAttendanceDate >= date)
            return;

        quests.ReceiveReport(category, target, 1);
        quests.LastAttendanceDate = date;
        quests.Save();
    }
}
