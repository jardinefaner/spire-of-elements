using UnityEngine;
using System.Collections.Generic;

namespace SpireOfElements.Enemies
{
    public class WaveManager : MonoBehaviour
    {
        [SerializeField] private List<GameObject> enemyPrefabs;
        [SerializeField] private int enemiesPerWave = 5;
        [SerializeField] private float spawnRadius = 8f;

        private int currentWave;
        private int enemiesRemaining;

        public System.Action OnWaveCleared;

        public void StartWave()
        {
            currentWave++;
            enemiesRemaining = enemiesPerWave + currentWave;
            SpawnEnemies(enemiesRemaining);
        }

        private void SpawnEnemies(int count)
        {
            for (int i = 0; i < count; i++)
            {
                Vector2 spawnPos = (Vector2)transform.position + Random.insideUnitCircle * spawnRadius;
                int prefabIndex = Random.Range(0, enemyPrefabs.Count);
                Instantiate(enemyPrefabs[prefabIndex], spawnPos, Quaternion.identity);
            }
        }

        public void OnEnemyKilled()
        {
            enemiesRemaining--;
            if (enemiesRemaining <= 0)
                OnWaveCleared?.Invoke();
        }
    }
}
