using _KTH._02_Scripts;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// 버튼을 누르면 저장한 뒤 타이틀 신으로 이동
[RequireComponent(typeof(Button))]
public class GoToTitleButton_JCY : MonoBehaviour
{
    [SerializeField] private string titleSceneName = "JCY_Title";   // Build Settings에 등록된 타이틀 신 이름

    private bool isMoving;

    private void Awake()
    {
        GetComponent<Button>().onClick.AddListener(GoToTitle);
    }

    public async void GoToTitle()
    {
        if (isMoving) return;   // 연타 방지
        isMoving = true;

        SaveManager save = FindAnyObjectByType<SaveManager>();
        if (save != null) await save.SaveAsync();   // 이동 전에 저장

        Time.timeScale = 1f;
        SceneManager.LoadScene(titleSceneName);
    }
}
