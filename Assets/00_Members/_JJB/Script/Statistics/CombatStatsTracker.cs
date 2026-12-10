using System;
using System.Collections.Generic;
using _00_Members._JJB.Script.Wave;
using _00_Members._KTH._02_Scripts.Data;
using _00_Members._KTH._02_Scripts.Units;
using _JHY.Scripts;
using UnityEngine;

namespace _00_Members._JJB.Script.Statistics
{
    public class CombatStatsTracker : MonoBehaviour
    {
        public event Action OnStatsUpdated;

        private readonly Dictionary<UnitDataSO, (long damage, int kills)> unitStats = new();
        private float waveStartedAt = -1f;
        private float combatSeconds;
        private bool isTracking = true;

        private void Start()
        {
            JHY_HealthModule.DamageApplied += TrackDamage;
            
            if (JJBWaveManager.Instance != null)
            {
                JJBWaveManager.Instance.SpawnRequested += TrackWaveStart;
                JJBWaveManager.Instance.OnWaveCleared += TrackWaveEnd;
                JJBWaveManager.Instance.WaveCompleted += HandleWaveCompleted;
            }
        }

        private void OnDestroy()
        {
            JHY_HealthModule.DamageApplied -= TrackDamage;

            if (JJBWaveManager.Instance != null)
            {
                JJBWaveManager.Instance.SpawnRequested -= TrackWaveStart;
                JJBWaveManager.Instance.OnWaveCleared -= TrackWaveEnd;
                JJBWaveManager.Instance.WaveCompleted -= HandleWaveCompleted;
            }
        }

        public float GetCombatSeconds()
        {
            float active = waveStartedAt >= 0f ? Time.time - waveStartedAt : 0f;
            return combatSeconds + active;
        }

        public List<UnitCombatStat> GetSortedStats()
        {
            double seconds = GetCombatSeconds();
            var result = new List<UnitCombatStat>(unitStats.Count);

            foreach (var entry in unitStats)
            {
                var (damage, kills) = entry.Value;
                double dps = seconds > 0d ? damage / seconds : 0d;
                result.Add(new UnitCombatStat(entry.Key, damage, kills, dps));
            }

            result.Sort((a, b) =>
            {
                int cmp = b.Damage.CompareTo(a.Damage);
                if (cmp != 0) return cmp;
                cmp = b.Kills.CompareTo(a.Kills);
                if (cmp != 0) return cmp;
                return a.Unit.ID.CompareTo(b.Unit.ID);
            });

            return result;
        }

        private void TrackWaveStart(JJBSpawnGroup group)
        {
            if (waveStartedAt < 0f)
                waveStartedAt = Time.time;
        }

        private void TrackWaveEnd(int stage, int wave)
        {
            StopWaveTimer();
        }

        private void HandleWaveCompleted(bool isVictory)
        {
            isTracking = false;
            StopWaveTimer();
            OnStatsUpdated?.Invoke();
        }

        private void StopWaveTimer()
        {
            if (waveStartedAt < 0f) return;
            combatSeconds += Time.time - waveStartedAt;
            waveStartedAt = -1f;
        }

        private void TrackDamage(GameObject dealer, int damage, bool killed)
        {
            if (!isTracking || dealer == null) return;

            var unit = dealer.GetComponentInParent<Unit>();
            if (unit == null || unit.Data == null) return;

            unitStats.TryGetValue(unit.Data, out var stats);
            stats.damage += damage;
            if (killed) stats.kills++;
            unitStats[unit.Data] = stats;

            OnStatsUpdated?.Invoke();
        }
    }
}