using UnityEngine;

namespace _KTH.Sample_1._02.Scripts.Game.Board
{
    public class Tile : MonoBehaviour
    {
        public bool HasTower { get; private set; }

        private void Awake()
        {
            HasTower = false;
        }

        public void HasTowerCheck()
        {
            HasTower = true;
        }
    }
}