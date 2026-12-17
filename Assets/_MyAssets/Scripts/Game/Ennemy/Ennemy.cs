using UnityEngine;

/// <summary>
/// Classe de référence pour qu'est-ce que chaque ennemies ont dans leur scripts
/// </summary>
public class Ennemy : MonoBehaviour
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



    /// <summary>
    /// Méthode pour mettre à jour l'animation de mouvement de l'ennemi en fonction de la direction de déplacement et de l'état de mouvement. Elle ajuste également les particules de marche en fonction du mouvement.
    /// </summary>
    /// <param name="moveDir">La direction de déplacement de l'ennemi.</param>
    /// <param name="isMoving">Indique si l'ennemi est en train de se déplacer.</param>
    /// <param name="_animator">L'Animator de l'ennemi.</param>
    /// <param name="_walkingParticle">Le système de particules de marche de l'ennemi.</param>
    /// <param name="_lastDirection">La dernière direction de déplacement de l'ennemi.</param>
    /// <param name="MovingWest">Le nom de l'animation pour se déplacer vers l'ouest.</param>
    /// <param name="MovingEast">Le nom de l'animation pour se déplacer vers l'est.</param>
    /// <param name="MovingSouth">Le nom de l'animation pour se déplacer vers le sud.</param>
    /// <param name="MovingNorth">Le nom de l'animation pour se déplacer vers le nord.</param>
    /// <param name="_isMoving">Indique si l'ennemi est en train de se déplacer.</param>
    public void UpdateMovementAnimator(Vector2 moveDir, bool isMoving, Animator _animator, ParticleSystem _walkingParticle, string _lastDirection,
        string MovingWest, string MovingEast, string MovingSouth, string MovingNorth, bool _isMoving)
    {
        if (_animator == null) return;

        bool west = false;
        bool east = false;
        bool south = false;
        bool north = false;

        if (isMoving)
        {
            if (moveDir.x < -0.1f)
            {
                west = true;
                _lastDirection = MovingWest;
            }
            else if (moveDir.x > 0.1f)
            {
                east = true;
                _lastDirection = MovingEast;
            }
            else if (moveDir.y < -0.1f)
            {
                south = true;
                _lastDirection = MovingSouth;
            }
            else if (moveDir.y > 0.1f)
            {
                north = true;
                _lastDirection = MovingNorth;
            }
        }

        _isMoving = moveDir.x != 0 || moveDir.y != 0;

        if (_isMoving && !_walkingParticle.isPlaying)
        {
            _walkingParticle.Play();
        }
        else if (!_isMoving && _walkingParticle.isPlaying)
        {
            _walkingParticle.Stop();
        }

        _animator.SetBool(MovingWest, west);
        _animator.SetBool(MovingEast, east);
        _animator.SetBool(MovingSouth, south);
        _animator.SetBool(MovingNorth, north);
    }


}
