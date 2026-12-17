using UnityEngine;
using System;
using UnityEngine.InputSystem;

public class MusicManager : MonoBehaviour
{
    private PlayerInputActions _globalInputActions;
    private AudioSource _audioSource;


    private void Awake()
    {
        _globalInputActions = new PlayerInputActions();
        _globalInputActions.Global.Enable();

        _audioSource = GetComponent<AudioSource>();
    }

    private void OnEnable()
    {
        _globalInputActions.Global.Mute.performed += HandleMutePerformed;
    }

    private void OnDisable()
    {
        _globalInputActions.Global.Mute.performed -= HandleMutePerformed;
    }


    private void OnDestroy()
    {
        // Nettoie et libère les ressources de l'Input System à la destruction
        _globalInputActions.Global.Disable();
        _globalInputActions.Dispose();
    }

    // mute les son dans le jeu
    private void HandleMutePerformed(InputAction.CallbackContext context)
    {

        _audioSource.mute = !_audioSource.mute;
    }
}
