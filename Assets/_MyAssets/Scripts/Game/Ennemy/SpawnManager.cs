using System.Collections;
using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    [Header("Ennemis")]
    [Tooltip("Prefab de l'ennemi à créer")]
    [SerializeField] private Ennemy _enemyPrefab;
    [Tooltip("Parent des ennemis créés, pour garder la Hierarchy lisible")]
    [SerializeField] private Transform _enemyContainer;
    [Tooltip("Délai avant le premier ennemi, en secondes")]
    [SerializeField] private float _firstEnemyDelay = 3f;
    [Tooltip("Délai minimal entre deux ennemis, en secondes")]
    [SerializeField] private float _minEnemyDelay = 4f;
    [Tooltip("Délai maximal entre deux ennemis, en secondes")]
    [SerializeField] private float _maxEnemyDelay = 7f;

    [SerializeField] private float _spawnPositionMargin = 5f;

    
    private bool _isSpawning = true;


    private void Start()
    {
        StartCoroutine(SpawnEnemyCoroutine());
    }

    private IEnumerator SpawnEnemyCoroutine()
    {
        yield return new WaitForSeconds(_firstEnemyDelay);

        while (_isSpawning == true)
        {
           

            float Xposition = Random.Range(-_spawnPositionMargin, _spawnPositionMargin);
            float Yposition = Random.Range(-_spawnPositionMargin, _spawnPositionMargin);

            Vector2 position = new Vector2(gameObject.transform.position.x + Xposition, gameObject.transform.position.y + Yposition);

            Instantiate(_enemyPrefab, position, Quaternion.identity, _enemyContainer);
            float delay = Random.Range(_minEnemyDelay, _maxEnemyDelay);
            yield return new WaitForSeconds(delay);
        }
    }
}
