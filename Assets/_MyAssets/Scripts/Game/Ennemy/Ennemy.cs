using UnityEngine;

public class Ennemy
{

    /// <summary>
    /// Méthode pour obtenir une direction d'évitement des obstacles. Si la direction souhaitée est libre, elle est renvoyée telle quelle. Sinon, la méthode tente de trouver une direction alternative en testant plusieurs angles autour de la direction souhaitée.
    /// </summary>
    /// <param name="p_desiredDir">La direction souhaitée.</param>
    /// <param name="_rb">Le Rigidbody2D de l'ennemi.</param>
    /// <param name="_obstacleRadius">Le rayon utilisé pour vérifier les obstacles.</param>
    /// <param name="_obstacleCheckDistance">La distance maximale pour vérifier les obstacles.</param>
    /// <param name="_obstacleMask">Le LayerMask des obstacles.</param>
    /// <returns>La direction ajustée pour éviter les obstacles.</returns>

    public Vector2 GetAvoidanceDirection(Vector2 p_desiredDir, Rigidbody2D _rb, float _obstacleRadius, float _obstacleCheckDistance, LayerMask _obstacleMask)
    {
        RaycastHit2D hit = Physics2D.CircleCast(_rb.position, _obstacleRadius, p_desiredDir, _obstacleCheckDistance, _obstacleMask);
        if (hit.collider == null)
        {
            return p_desiredDir;
        }

        float[] angles = { 35f, -35f, 70f, -70f, 105f, -105f };
        foreach (float angle in angles)
        {
            Vector2 candidate = Quaternion.Euler(0, 0, angle) * p_desiredDir;
            RaycastHit2D check = Physics2D.CircleCast(_rb.position, _obstacleRadius, candidate, _obstacleCheckDistance, _obstacleMask);
            if (check.collider == null)
            {
                return candidate.normalized;
            }
        }

        return p_desiredDir;
    }


}
