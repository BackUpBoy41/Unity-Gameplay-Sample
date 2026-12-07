using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

[CreateAssetMenu(fileName ="TreasureData",menuName ="Data/TreasureData")]
public class TreasureData : ScriptableObject
{
    [field:SerializeField] public Sprite CloseTreasureSprite { get; private set; }
    [field:SerializeField] public Sprite OpenTreasureSprite { get; private set;}
}
