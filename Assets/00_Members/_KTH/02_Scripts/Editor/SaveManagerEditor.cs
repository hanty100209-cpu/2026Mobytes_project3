using _KTH._02_Scripts;
using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(SaveManager))]
public class SaveManagerEditor : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();

        if (!GUILayout.Button("저장 데이터 초기화"))
            return;

        bool confirmed = EditorUtility.DisplayDialog(
            "저장 데이터 초기화",
            "SaveGame.json의 모든 저장 데이터를 삭제할까요?",
            "초기화",
            "취소");

        if (confirmed)
            ((SaveManager)target).ResetSaveData();
    }
}