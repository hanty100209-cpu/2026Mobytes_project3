using _KTH._02_Scripts.CoreLib;
using UnityEngine;

namespace _00_Members._JJB.Script
{
    public class JJBGameManager : MonoSingleton<JJBGameManager>
    {
        public JJBWaveManager WaveManager { get; private set; }

        protected override void Awake()
        {
            WaveManager = GetComponent<JJBWaveManager>();
            base.Awake();
        }
    }
}