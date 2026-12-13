using System;
using _00_Members._KTH._02_Scripts.Data;
using UnityEngine;
using UnityEngine.UI;

namespace _00_Members._Tutorial
{
    public enum  TutorialCondition
    {
        Tap,        
        WallPlaced,  
        UnitPlaced, 
        WaveStarted, 
        Delay,
        MapSkillUsed,    
        ButtonClicked,
        TapOrTimeout,
        CameraScrolled,
        ByproductAbsorbed,
        UnitMoved
    }

    [Serializable]
    public class TutorialStep
    {
        public string memo;                        
        [TextArea(2, 4)] public string message;      

        [Header("완료 조건")]
        public TutorialCondition condition;
        public float conditionValue = 1f;           

        [Header("연출")]
        public bool pauseGame;                     
        [Range(0f, 1f)] public float dimStrength = 0.6f; 
        public bool blockOtherInput = true;       

        [Header("손가락이 가리킬 대상")]
        public RectTransform sceneTarget;           
        public UnitDataSO unitCard;                  
        public bool flipFinger;                      
        public bool pointMapSkillButton;            

        [Header("정해진 칸에 설치 (벽/유닛 단계)")]
        public bool useFixedCell;
        public Vector2Int fixedCell;                 
        public GameObject silhouette;                

        [Header("이 단계 동안 못 누르게 할 버튼")]
        public Button[] disableButtons;
    }
}
