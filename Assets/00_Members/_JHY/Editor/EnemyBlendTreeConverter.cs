using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

/// <summary>
/// Enemy_Base.controller의 WalkDown/Up/Left/Right 4개 상태를
/// MoveX/MoveY 2D Blend Tree 하나(Move)로 합친다. 메뉴에서 한 번만 실행.
/// Override Controller(Enemy_1002~1016)는 같은 원본 클립을 덮어쓰므로 그대로 동작한다.
/// </summary>
public static class EnemyBlendTreeConverter
{
    private const string ControllerPath = "Assets/05_Mobytes/Enemies/Controllers/Enemy_Base.controller";

    private static readonly (string name, Vector2 dir)[] Walks =
    {
        ("WalkDown", Vector2.down),
        ("WalkUp", Vector2.up),
        ("WalkLeft", Vector2.left),
        ("WalkRight", Vector2.right),
    };

    [MenuItem("Tools/Enemy/Convert Enemy_Base Walk To BlendTree")]
    private static void Convert()
    {
        var ctrl = AssetDatabase.LoadAssetAtPath<AnimatorController>(ControllerPath);
        if (ctrl == null)
        {
            Debug.LogError($"컨트롤러를 찾을 수 없습니다: {ControllerPath}");
            return;
        }

        var sm = ctrl.layers[0].stateMachine;
        if (sm.states.Any(s => s.state.name == "Move"))
        {
            Debug.LogWarning("이미 Move 상태가 있습니다. 변환을 건너뜁니다.");
            return;
        }

        var walkStates = new List<AnimatorState>();
        foreach (var w in Walks)
        {
            var st = sm.states.Select(s => s.state).FirstOrDefault(s => s.name == w.name);
            if (st == null)
            {
                Debug.LogError($"{w.name} 상태가 없습니다. 변환을 중단합니다.");
                return;
            }
            walkStates.Add(st);
        }
        var walkSet = new HashSet<AnimatorState>(walkStates);

        // 1) 파라미터 추가
        AddFloat(ctrl, "MoveX", 0f);
        AddFloat(ctrl, "MoveY", -1f);

        // 2) Move 상태 + 2D Blend Tree
        var walkPos = sm.states.First(s => s.state == walkStates[0]).position;
        var move = ctrl.CreateBlendTreeInController("Move", out BlendTree tree, 0);
        tree.blendType = BlendTreeType.SimpleDirectional2D;
        tree.blendParameter = "MoveX";
        tree.blendParameterY = "MoveY";
        for (int i = 0; i < Walks.Length; i++)
            tree.AddChild(walkStates[i].motion, Walks[i].dir);
        SetStatePosition(sm, move, walkPos);

        // 3) 다른 상태 -> Walk 전이를 상태별 하나의 -> Move 전이로 합침 (Facing 조건 제거)
        foreach (var child in sm.states)
        {
            var st = child.state;
            if (walkSet.Contains(st) || st == move) continue;

            var toWalk = st.transitions.Where(t => walkSet.Contains(t.destinationState)).ToArray();
            if (toWalk.Length == 0) continue;

            var nt = st.AddTransition(move);
            CopyTransition(toWalk[0], nt);
            foreach (var t in toWalk) st.RemoveTransition(t);
        }

        var anyToWalk = sm.anyStateTransitions.Where(t => walkSet.Contains(t.destinationState)).ToArray();
        if (anyToWalk.Length > 0)
        {
            var nt = sm.AddAnyStateTransition(move);
            CopyTransition(anyToWalk[0], nt);
            foreach (var t in anyToWalk) sm.RemoveAnyStateTransition(t);
        }

        // 4) Walk -> 다른 상태 전이(Idle, Attack 등)를 Move로 복사 (WalkDown 기준, 목적지별 1개)
        var copied = new HashSet<AnimatorState>();
        foreach (var t in walkStates[0].transitions)
        {
            var dst = t.destinationState;
            if (dst == null || walkSet.Contains(dst) || !copied.Add(dst)) continue;
            var nt = move.AddTransition(dst);
            CopyTransition(t, nt);
        }

        // 5) Walk 상태 삭제, Facing 파라미터 삭제
        foreach (var st in walkStates) sm.RemoveState(st);
        int facing = System.Array.FindIndex(ctrl.parameters, p => p.name == "Facing");
        if (facing >= 0) ctrl.RemoveParameter(facing);

        EditorUtility.SetDirty(ctrl);
        AssetDatabase.SaveAssets();
        Debug.Log("Enemy_Base: Walk 4방향을 Move Blend Tree로 변환했습니다.");
    }

    private static void AddFloat(AnimatorController ctrl, string name, float def)
    {
        if (ctrl.parameters.Any(p => p.name == name)) return;
        ctrl.AddParameter(new AnimatorControllerParameter
        {
            name = name,
            type = AnimatorControllerParameterType.Float,
            defaultFloat = def
        });
    }

    private static void CopyTransition(AnimatorStateTransition src, AnimatorStateTransition dst)
    {
        dst.hasExitTime = src.hasExitTime;
        dst.exitTime = src.exitTime;
        dst.hasFixedDuration = src.hasFixedDuration;
        dst.duration = src.duration;
        dst.offset = src.offset;
        dst.interruptionSource = src.interruptionSource;
        dst.orderedInterruption = src.orderedInterruption;
        dst.canTransitionToSelf = src.canTransitionToSelf;
        foreach (var c in src.conditions)
        {
            if (c.parameter == "Facing") continue;
            dst.AddCondition(c.mode, c.threshold, c.parameter);
        }
    }

    private static void SetStatePosition(AnimatorStateMachine sm, AnimatorState state, Vector3 pos)
    {
        var states = sm.states;
        for (int i = 0; i < states.Length; i++)
        {
            if (states[i].state != state) continue;
            states[i].position = pos;
        }
        sm.states = states;
    }
}
