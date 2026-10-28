using _KTH.Sample_1._02.Scripts.Game;
using CSILib.SoundManager.RunTime;
using System;
using TMPro;
using UnityEngine;

public class JHY_WaveManager : MonoSingleton<JHY_WaveManager>
{
    //wave시작전 준비시간에는 WaveStart라는 bool을 false로 해서 벽 설치할수있게 하고 준비시간 끝나면 bool값을
    //true로 바꿔서 벽 더이상 설치하지 못하게 하고 적 소환 이벤트를 호출 시켜서 적을 소환한다

    private float waveCurrentTime;
    public bool waveStart { get; private set; } = false;
    [SerializeField] private float readyTime = 10f;
    public int waveCount { get; private set; } = 1;
    public event Action StartWave;
    [SerializeField] private TMP_Text waveText;
    [SerializeField] private TMP_Text readyTimeText;
    private BuildWall wall;
    private void Awake()
    {
        wall = GetComponent<BuildWall>();
    }
    private void Start()
    {
        waveText.enabled = false;
        wall.canBuild = true;
        readyTimeText.text = "Left Times : " + readyTime;
    }
    private void Update()
    {
        if (!waveStart)
        {
            readyTime -= Time.deltaTime;
            readyTimeText.text = "Left Times : " + readyTime;

            if (readyTime <= 0)
            {
                wall.canBuild = false;
                readyTimeText.enabled = false;

                waveStart = true;
                waveCurrentTime = 0f;

                waveText.text = "Wave : " + waveCount;
                waveText.enabled = true;

                StartWave?.Invoke();
            }
        }
        else
        {
            waveCurrentTime += Time.deltaTime;

            if (waveCurrentTime >= 30)
            {
                waveCount++;
                waveStart = false;
                readyTime = 10f;

                waveText.enabled = false;
                readyTimeText.enabled = true;
                wall.canBuild = true;

                Debug.Log("웨이브 끝");
            }
        }
    }
}
