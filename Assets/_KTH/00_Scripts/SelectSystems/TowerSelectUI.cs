using System;
using _00_Scripts.SO;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace _00_Scripts.SelectSystems
{
    public class TowerSelectUI : MonoBehaviour
    {
        [SerializeField] private Transform content;
        [SerializeField] private GameObject towerTemplate;
        [SerializeField] private TowerDataList towerDataList;
        [SerializeField] private BatchGhost ghost;

        private void Awake()
        {
            foreach (var towerData in towerDataList.list)
            {
                var obj =  Instantiate(towerTemplate, content);
                obj.transform.GetChild(0).GetComponent<Image>().sprite = towerData.towerIcon;
                obj.transform.GetChild(1).GetComponent<TextMeshProUGUI>().text = towerData.towerPrice.ToString();
                obj.GetComponent<Button>().onClick.AddListener(() =>
                {
                    ghost.gameObject.SetActive(true);
                    BatchSystem.Instance.TowerSpawner.SetTower(towerData.towerPrefab);
                    BatchSystem.Instance.Detector.canDetect = true;
                    ghost.SetGhost(towerData.towerIcon);
                });
            }
        }

        private void Start()
        {
            ghost.gameObject.SetActive(false);
        }
    }
}