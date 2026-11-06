using UnityEngine;

namespace _KTH._02_Scripts.Loading
{
    public class UIManager : MonoBehaviour
    {
        public void StartGame()
        {
            LoadManager.Instance.LoadStage(1);
        }
    }
}