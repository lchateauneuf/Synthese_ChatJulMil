using System.Collections;
using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    [Header("Ennemis")]
    [Tooltip("Prefab de l'ennemi à créer")]
    [SerializeField] private EnnemyTower _enemyPrefab;
    [Tooltip("Parent des ennemis créés, pour garder la Hierarchy lisible")]
    [SerializeField] private Transform _enemyContainer;
    [Tooltip("Délai avant le premier ennemi, en secondes")]
    

    [SerializeField] private float _spawnPositionMargin = 5f;


    public void SpawnEnemy()
    {
        float Xposition = Random.Range(-_spawnPositionMargin, _spawnPositionMargin);
        float Yposition = Random.Range(-_spawnPositionMargin, _spawnPositionMargin);

        Vector2 position = new Vector2(gameObject.transform.position.x + Xposition, gameObject.transform.position.y + Yposition);

        Instantiate(_enemyPrefab, position, Quaternion.identity, _enemyContainer);
    }
}
