using _00_Members._KTH._02_Scripts.Data;
using UnityEngine;

namespace _00_Members._JCY.Save
{
    // 전투 중 배치된 캐릭터·벽에 자동으로 붙는 표시. 이어하기 저장 때 이걸 모아서 배치를 기록한다.
    public class PlacedUnitMarker_JCY : MonoBehaviour
    {
        public UnitDataSO Data { get; private set; }

        private Vector2Int placedAnchor;
        private UnitChangeWall_HTY mover;

        public void Init(UnitDataSO data, Vector2Int anchor)
        {
            Data = data;
            placedAnchor = anchor;
        }

        // 캐릭터는 드래그로 옮길 수 있으므로 옮긴 위치를 우선 사용
        public Vector2Int Anchor
        {
            get
            {
                if (mover == null)
                    mover = GetComponentInChildren<UnitChangeWall_HTY>();
                return mover != null ? mover.TilePos : placedAnchor;
            }
        }
    }
}
