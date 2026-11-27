using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class SpawnManager : MonoBehaviour
{
    [Header("Ennemis")]
    [Tooltip("Prefab de l'ennemi à créer")]
    [SerializeField] private EnnemyTower _enemyPrefab;
    [Tooltip("Parent des ennemis créés, pour garder la Hierarchy lisible")]
    [SerializeField] private Transform _enemyContainer;
    [Tooltip("Délai avant le premier ennemi, en secondes")]

    [SerializeField] private float _spawnPositionMargin = 5f;
    [Header("NavMesh Spawn")]
    [SerializeField] private float _sampleMaxDistance = 2f;
    [SerializeField] private int _maxAttemps = 8;



    public void SpawnEnemy()
    {
        float Xposition = Random.Range(-_spawnPositionMargin, _spawnPositionMargin);
        float Yposition = Random.Range(-_spawnPositionMargin, _spawnPositionMargin);

        Vector3 candidatePosition = new Vector3(transform.position.x + Xposition, transform.position.y + Yposition, transform.position.z);

        Vector2 position = new Vector2(gameObject.transform.position.x + Xposition, gameObject.transform.position.y + Yposition);

        if (NavMesh.SamplePosition(candidatePosition, out NavMeshHit hit, _sampleMaxDistance, NavMesh.AllAreas))
        {
            Vector3 spawnPos = new Vector3(hit.position.x, hit.position.y, transform.position.z);
            Instantiate(_enemyPrefab, spawnPos, Quaternion.identity, _enemyContainer);
            return;
        }
    }
}
