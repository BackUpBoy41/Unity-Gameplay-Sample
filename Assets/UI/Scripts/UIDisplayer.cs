using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UIDisplayer : MonoBehaviour
{
    [SerializeField] private Image image;
    [SerializeField] private Sprite keyboardSprite;
    [SerializeField] private Sprite gamepadSprite;

    public void UpdateSprite(string controlScheme)
    {
        image.sprite = controlScheme == "Gamepad"
            ? gamepadSprite
            : keyboardSprite;
    }
}