using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class Displayer : MonoBehaviour
{
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private Sprite keyboardSprite;
    [SerializeField] private Sprite gamepadSprite;

    private void OnEnable()
    {
        if (PlayerInput.all.Count > 0)
        {
            UpdateSprite(PlayerInput.all[0].currentControlScheme);
        }
    }

    public void UpdateSprite(string controlScheme)
    {
        spriteRenderer.sprite = controlScheme == "Gamepad"
            ? gamepadSprite
            : keyboardSprite;
    }
}