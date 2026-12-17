using System.Collections;
using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    //[Header("Ennemis")]
    //[Tooltip("Prefab de l'ennemi va attaquer la tour")]
    //[SerializeField] private GameObject _enemyTowerPrefab;
    //[Tooltip("Prefab de l'ennemi qui va attaquer le joueur")]
    //[SerializeField] private GameObject _enemyPlayerPrefab;
    [Tooltip("Parent des ennemis créés, pour garder la Hierarchy lisible")]
    [SerializeField] private Transform _enemyContainer;
    

    [Tooltip("Délai avant le premier ennemi, en secondes")]
    [SerializeField] private float _spawnPositionMargin = 5f;


    public void SpawnEnemy(EnemyData p_enemyData)
    {
        if (p_enemyData == null)
        {
            Debug.LogError("Le prefab de l'ennemi tour n'est pas assigné dans l'inspecteur.");
        }

        GameObject enemyPrefab = p_enemyData.EnemyPrefab;
        SpawnEnemyPrefab(enemyPrefab);
    }

    public void SpawnEnemyPrefab(GameObject p_enemyPrefab)
    {
        if (p_enemyPrefab == null)
        {
            Debug.LogError("Le prefab de l'ennemi joueur n'est pas assigné dans l'inspecteur.");
        }

        float Xposition = Random.Range(-_spawnPositionMargin, _spawnPositionMargin);
        float Yposition = Random.Range(-_spawnPositionMargin, _spawnPositionMargin);

        Vector2 position = new Vector2(gameObject.transform.position.x + Xposition, gameObject.transform.position.y + Yposition);

        Instantiate(p_enemyPrefab, position, Quaternion.identity, _enemyContainer);
    }
}
