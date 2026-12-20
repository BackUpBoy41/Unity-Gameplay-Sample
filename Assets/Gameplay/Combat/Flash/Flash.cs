using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Flash : MonoBehaviour
{
    [SerializeField] private SpriteRenderer sprite;
    [SerializeField] public Material SpriteMaterial;
    [SerializeField] private Material FlashMaterial;
    public void PlayFlashAnimation(Color color)
    {
        sprite.color = color;
        sprite.material = FlashMaterial;
        StartCoroutine(FlashAnimationStop());

    }
    public IEnumerator FlashAnimationStop()
    {
        yield return new WaitForSeconds(0.125f);
        sprite.color = Color.white;
        sprite.material = SpriteMaterial;
    }
    public void ResetFlash()
    {
        StopAllCoroutines();
        sprite.color = Color.white;
        sprite.material = SpriteMaterial;
    }
}
