using System.Collections;
using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    //[Header("Ennemis")]
    [Header("Apparition")]
    [Tooltip("Parent des ennemis créés, pour garder la Hierarchy lisible")]
    [SerializeField] private Transform _enemyContainer;


    [Tooltip("Délai avant le premier ennemi, en secondes")]
    [SerializeField] private float _spawnPositionMargin = 5f;

    /// <summary>
    /// Fait apparaître l'ennemi associé aux données fournies.
    /// </summary>
    /// <param name="p_enemyData">Données de l'ennemi contenant son prefab.</param>
    public void SpawnEnemy(EnemyData p_enemyData)
    {

        GameObject enemyPrefab = p_enemyData.EnemyPrefab;
        SpawnEnemyPrefab(enemyPrefab);
    }

    /// <summary>
    /// Instancie un prefab d'ennemi à une position aléatoire dans la marge définie autour du spawner.
    /// </summary>
    /// <param name="p_enemyPrefab">Prefab de l'ennemi à faire apparaître.</param>
    public void SpawnEnemyPrefab(GameObject p_enemyPrefab)
    {

        float Xposition = Random.Range(-_spawnPositionMargin, _spawnPositionMargin);
        float Yposition = Random.Range(-_spawnPositionMargin, _spawnPositionMargin);

        Vector2 position = new Vector2(gameObject.transform.position.x + Xposition, gameObject.transform.position.y + Yposition);

        Instantiate(p_enemyPrefab, position, Quaternion.identity, _enemyContainer);
    }
}
