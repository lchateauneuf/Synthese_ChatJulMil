using System.Collections;
using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    [Header("Ennemis")]
    [Tooltip("Prefab de l'ennemi va attaquer la tour")]
    [SerializeField] private GameObject _enemyTowerPrefab;
    //[Tooltip("Prefab de l'ennemi qui va attaquer le joueur")]
    //[SerializeField] private GameObject _enemyPlayerPrefab;
    [Tooltip("Parent des ennemis créés, pour garder la Hierarchy lisible")]
    [SerializeField] private Transform _enemyContainer;
    

    [Tooltip("Délai avant le premier ennemi, en secondes")]
    [SerializeField] private float _spawnPositionMargin = 5f;


    public void SpawnEnemyTower()
    {
        if (_enemyTowerPrefab == null)
        {
            Debug.LogError("Le prefab de l'ennemi tour n'est pas assigné dans l'inspecteur.");
        }

        float Xposition = Random.Range(-_spawnPositionMargin, _spawnPositionMargin);
        float Yposition = Random.Range(-_spawnPositionMargin, _spawnPositionMargin);

        Vector2 position = new Vector2(gameObject.transform.position.x + Xposition, gameObject.transform.position.y + Yposition);

        Instantiate(_enemyTowerPrefab, position, Quaternion.identity, _enemyContainer);
    }

    //public void SpawnEnemyPlayer()
    //{
    //    if (_enemyPlayerPrefab == null)
    //    {
    //        Debug.LogError("Le prefab de l'ennemi joueur n'est pas assigné dans l'inspecteur.");
    //    }

    //    float Xposition = Random.Range(-_spawnPositionMargin, _spawnPositionMargin);
    //    float Yposition = Random.Range(-_spawnPositionMargin, _spawnPositionMargin);

    //    Vector2 position = new Vector2(gameObject.transform.position.x + Xposition, gameObject.transform.position.y + Yposition);

    //    Instantiate(_enemyPlayerPrefab, position, Quaternion.identity, _enemyContainer);
    //}
}
