using UnityEngine;

public class Effects : MonoBehaviour
{
    [Tooltip("Durée de vie, en secondes : au moins celle de l'animation et du son")]
    [SerializeField] private float _lifetime = 2.5f;

    private void Start()
    {
        // Destroy accepte un délai : aucune minuterie à écrire
        Destroy(gameObject, _lifetime);
    }
}
