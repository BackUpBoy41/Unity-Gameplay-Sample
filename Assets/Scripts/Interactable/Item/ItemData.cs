using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

[CreateAssetMenu(fileName ="ItemData", menuName ="Data/ItemData")]
public class ItemData : ScriptableObject
{
    [field:SerializeField] public Sprite ItemPic { get; private set; }
    [field:SerializeField] public GameObject ItemPrefab {  get; private set; }
    [field:SerializeField] public float Weight { get; private set; }
}
