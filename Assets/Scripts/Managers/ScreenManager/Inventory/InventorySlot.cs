using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

public class InventorySlot : MonoBehaviour
{
    [field:SerializeField] public GameObject currentSlotItem;
    private ItemData ItemData;
    [SerializeField] public Image SlotItemRenderer;
    public string ItemGUID { get; set; }
}
