using UnityEngine;

namespace JCY.CombatFX
{
    /// <summary>
    /// 맞는 순간 화면을 1픽셀 정도 좌우로 짧게 떠는 연출. 카메라(또는 화면 루트)에 붙인다.
    /// 다른 스크립트가 같은 트랜스폼을 움직여도 되도록, 자기가 더한 만큼만 빼고 다시 더한다.
    /// </summary>
    public class JCY_ScreenKick : MonoBehaviour
    {
        private float _kickPx;
        private float _length;
        private float _age = -1f;
        private Vector3 _applied;

        /// <param name="kickPx">떨림 크기(연출 픽셀). 평타 1.1, 스킬 2.4.</param>
        public void Kick(float kickPx = JCY_CombatFxPalette.BasicKickPx, float length = JCY_CombatFxPalette.KickLength)
        {
            _kickPx = kickPx;
            _length = Mathf.Max(0.01f, length);
            _age = 0f;
        }

        private void LateUpdate()
        {
            transform.localPosition -= _applied;
            _applied = Vector3.zero;
            if (_age < 0f) return;

            _age += Time.deltaTime;
            if (_age >= _length)
            {
                _age = -1f;
                return;
            }
            float kick = (1f - _age / _length) * _kickPx;
            float offsetPx = Mathf.Round(Mathf.Sin(Time.time * 112f) * kick);
            _applied = new Vector3(offsetPx / JCY_CombatFxPalette.FxPixelsPerUnit, 0f, 0f);
            transform.localPosition += _applied;
        }

        private void OnDisable()
        {
            transform.localPosition -= _applied;
            _applied = Vector3.zero;
            _age = -1f;
        }
    }
}
