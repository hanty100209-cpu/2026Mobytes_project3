using Coffee.UIExtensions;
using UnityEngine;

// 광고 보상 획득 연출 (집중선 + 반짝이)
// 켜질 때마다 파티클을 처음부터 다시 재생하고, 빛줄기를 천천히 돌린다.
// 메뉴 GameObject > JCY > 보상 집중선 이펙트 추가 로 만들어진다.
[RequireComponent(typeof(UIParticle))]
public class RewardBurstFX : MonoBehaviour
{
    [Tooltip("천천히 돌아갈 빛줄기 묶음")]
    [SerializeField] private Transform rotateTarget;
    [Tooltip("초당 회전 각도 (음수면 반대 방향)")]
    [SerializeField] private float rotateSpeed = 20f;

    private UIParticle _uiParticle;

    private void OnEnable()
    {
        if (_uiParticle == null) _uiParticle = GetComponent<UIParticle>();
        if (rotateTarget != null) rotateTarget.localRotation = Quaternion.identity;

        _uiParticle.Clear();
        _uiParticle.Play();
    }

    private void Update()
    {
        // 게임이 일시정지(timeScale 0)여도 돌도록 실제 시간 사용
        if (rotateTarget != null)
            rotateTarget.Rotate(0f, 0f, rotateSpeed * Time.unscaledDeltaTime, Space.Self);
    }
}
