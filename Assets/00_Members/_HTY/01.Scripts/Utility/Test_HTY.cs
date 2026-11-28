using _KTH._02_Scripts.Loading;
using UnityEngine;

public class Test_HTY : MonoBehaviour
{
    [SerializeField] private TileMap_HTY tileMap;
    [SerializeField] private StageData _stageData;

    private void Start()
    {
        tileMap.Init(_stageData);
    }
}
