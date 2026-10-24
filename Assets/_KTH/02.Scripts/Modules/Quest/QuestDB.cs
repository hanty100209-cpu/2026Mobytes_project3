using System.Collections.Generic;
using System.Linq;
#if UNITY_EDITOR
using UnityEditor;
#endif
using UnityEngine;

namespace QuestModule
{
    [CreateAssetMenu(fileName = "QuestDB", menuName = "Quest/QuestDB")]
    public class QuestDB : ScriptableObject
    {
        [SerializeField] private List<Quest> quests;
        public IReadOnlyList<Quest> Quests => quests;
        
        public Quest FindQuestBy(string codeName) => quests.FirstOrDefault(x => x.CodeName == codeName);
        
        #if UNITY_EDITOR
        [ContextMenu("FindQuests")]
        private void FindQuests()
        {
            FindQuestsBy<Quest>();
        }

        [ContextMenu("FindAchievements")]
        private void FIndAchievements()
        {
            FindQuestsBy<Achievement>();
        }
        
        private void FindQuestsBy<T>() where T : Quest
        {
            quests = new List<Quest>();
            
            // FindAssets: Assets에서 Filter에 맞는 Asset의 GUID를 가져오는 함수
            // GUID: Unity가 Asset을 관리하기 위해서 내부적으로 사용하는 ID
            string[] guids = AssetDatabase.FindAssets($"t:{typeof(T)}");

            foreach (string guid in guids)
            {
                string assetPath = AssetDatabase.GUIDToAssetPath(guid);
                var quest = AssetDatabase.LoadAssetAtPath<T>(assetPath);
                
                // 만약에 T가 Quest 클래스 라면 Achievement class가 Quest class를 상속받고 있기 때문에
                // FindAssets에서 Quest 객체와 Achievement 객체를 다 찾아와 버리기 때문에
                // 한 번 더 객체의 Type이 T와 같은지 확인해주는 것
                if (quest.GetType() == typeof(T))
                    quests.Add(quest);

                // SetDirty(): QuestDataBase 객체가 가진 Serialize 변수가 변화가 생겼으니
                // Asset을 저장할 때 반영하라는 의미
                EditorUtility.SetDirty(this);
                AssetDatabase.SaveAssets();
            }
        }
        #endif
    }
}
