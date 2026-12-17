using UnityEngine;
using System;
using UnityEngine.InputSystem;

/// <summary>
/// Script GameInput gère les entrées du joueur et déclenche des événements correspondants. Il est exécuté avant tous les autres scripts pour garantir que les entrées sont traitées en premier.
/// </summary>

//Le script GameInput s'éxécute avant tous les autres scripts pour s'assurer que les entrées sont traitées en premier.
[DefaultExecutionOrder(-100)]
public class GameInput : MonoBehaviour
{

    // Events

    /// <summary>
    /// Déclanche lorsque le joueur appuie sur le bouton d'attaque. Cet événement peut être utilisé pour déclencher des actions liées à l'attaque dans d'autres scripts.
    /// </summary>
    public event Action AttackPressed;

    /// <summary>
    /// Déclanche lorsque le joueur relâche le bouton d'attaque. Cet événement peut être utilisé pour arrêter des actions liées à l'attaque dans d'autres scripts.
    /// </summary>
    public event Action AttackReleased;

    /// <summary>
    /// Déclanche lorsque le joueur appuie sur le bouton de mute. Cet événement peut être utilisé pour déclencher des actions liées au mute dans d'autres scripts.
    /// </summary>
    public event Action MutePressed;

    private PlayerInputActions _playerInputActions;
    
    private void Awake()
    {
        _playerInputActions = new PlayerInputActions();
        _playerInputActions.Player.Enable();
    }

    private void OnEnable()
    {
        _playerInputActions.Player.Attack.performed += HandleFirePerformed;
        _playerInputActions.Player.Attack.canceled += HandleFireCanceled;
        _playerInputActions.Player.Mute.performed += HandleMutePerformed;
    }

    private void OnDisable()
    {
        _playerInputActions.Player.Attack.performed -= HandleFirePerformed;
        _playerInputActions.Player.Attack.canceled -= HandleFireCanceled;
        _playerInputActions.Player.Mute.performed -= HandleMutePerformed;
    }   


    private void OnDestroy()
    {
        _playerInputActions.Player.Disable();
        _playerInputActions.Dispose();
    }

    /// <summary>
    /// Normalise le vecteur d'entrée du joueur pour obtenir une direction unitaire. 
    /// Cela permet de s'assurer que la magnitude du vecteur est toujours égale à 1, ce qui est utile pour les calculs de mouvement et de direction.
    /// </summary>
    /// <returns>Un vecteur 2D normalisé représentant la direction du mouvement du joueur.</returns>
    public Vector2 GetVectorNormalized()
    {
        Vector2 inputVector = _playerInputActions.Player.Move.ReadValue<Vector2>();
        return inputVector.normalized;
    }

    private void HandleFirePerformed(InputAction.CallbackContext context) // CallbackContext est un paramètre qui contient des informations sur l'action d'entrée, comme l'état de l'action et les valeurs associées.
    {
        AttackPressed?.Invoke();
    }

    // canceled : le bouton est relâché
    private void HandleFireCanceled(InputAction.CallbackContext context)
    {
        AttackReleased?.Invoke();
    }

    private void HandleMutePerformed(InputAction.CallbackContext context)
    {
        MutePressed?.Invoke();
    }
}
