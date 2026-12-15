using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Displayer : MonoBehaviour
{
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private Sprite keyboardSprite;
    [SerializeField] private Sprite gamepadSprite;

    public void UpdateSprite(string controlScheme)
    {
        spriteRenderer.sprite = controlScheme == "Gamepad" ? gamepadSprite : keyboardSprite;
    }
}