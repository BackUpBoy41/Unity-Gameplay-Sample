using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using Unity.VisualScripting.Antlr3.Runtime.Misc;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using static UnityEditor.Progress;

public class Inventory : QuickMenu
{
    [field: SerializeField] public InventorySlot[] Slots;
    [SerializeField] private GameObject inventoryScreen;
    [SerializeField] private GameObject SelectedSlotHighlight;

    [SerializeField] private float inputDelay = 0.2f;
    private float lastInputTime = 0;
    [SerializeField] private float XOffset;
    [SerializeField] private float YOffset;
    public void Awake()
    {
        Index = 0;

    }

    public override void Open()
    {
        isScreenOpened = true;
        inventoryScreen.SetActive(true);
        Index = 0;
        UpdateSelectedSlotIndex();
    }
    public override void Close()
    {
        isScreenOpened = false;
        inventoryScreen.SetActive(false);
    }
    public override void MoveIndex(Vector2 NavigationInput)
    {
        if (Time.time - lastInputTime > inputDelay)
        {
            int horizontalMovement = 0;
            int verticalMovement = 0;

            // Utilisation d'un seuil personnalisé
            float threshold = 0.3f;

            // Si la valeur est plus grande que le seuil, on considère le mouvement comme 1, sinon 0
            horizontalMovement = (Mathf.Abs(NavigationInput.x) > threshold) ? (int)Mathf.Sign(NavigationInput.x) : 0;
            verticalMovement = (Mathf.Abs(NavigationInput.y) > threshold) ? (int)Mathf.Sign(NavigationInput.y) : 0;

            int movement = horizontalMovement + (verticalMovement * 3);

            for (int i = 0; i < Slots.Length; i++)
            {
                if (Index == i)
                {
                    int newIndex = (i + movement) % Slots.Length;
                    Index = newIndex;
                    if (Index < 0)
                    {
                        Index += Slots.Length;
                    }
                    break;
                }
            }
            lastInputTime = Time.time;
        }
        UpdateSelectedSlotIndex();
    }

    public override void UpdateSelectedSlotIndex()
    {
        SelectedSlotHighlight.transform.position = new Vector2(Slots[Index].transform.position.x + XOffset,
                                                                Slots[Index].transform.position.y + YOffset);
    }

    #region Inventory Functions
    public void TryToPickItem(GameObject go)
    {
        Item item = go.GetComponent<Item>();

        if (item == null || item.Data == null || item.Data.ItemPrefab == null)
        {
            Debug.LogWarning("Invalid item or missing prefab");
            return;
        }

        for (int i = 0; i < Slots.Length; i++)
        {
            if (Slots[i].currentSlotItem == null)
            {
                Slots[i].currentSlotItem = item.Data.ItemPrefab;
                Slots[i].SlotItemRenderer.sprite = item.Data.ItemPic;
                Slots[i].SlotItemRenderer.enabled = true;

                Destroy(go);
                return;
            }
        }

        Debug.Log("L'inventaire est plein");
    }

    public void DropSelectedItem(Vector3 position)
    {
        InventorySlot slot = Slots[Index];

        if (slot.currentSlotItem == null)
            return;

        Instantiate(slot.currentSlotItem, position, Quaternion.identity);

        RemoveItem(slot);
    }

    public int CountItems(ItemData itemData)
    {
        int count = 0;

        foreach (InventorySlot slot in Slots)
        {
            if (slot.currentSlotItem == null)
                continue;

            Item item = slot.currentSlotItem.GetComponent<Item>();

            if (item != null && item.Data == itemData)
            {
                count++;
            }
        }

        return count;
    }

    private void RemoveItem(InventorySlot slot)
    {
        slot.currentSlotItem = null;
        slot.SlotItemRenderer.sprite = null;
        slot.SlotItemRenderer.enabled = false;
    }
    public int RemoveItems(ItemData itemData, int quantity)
    {
        int removedCount = 0;

        foreach (InventorySlot slot in Slots)
        {
            if (removedCount >= quantity)
                break;

            if (slot.currentSlotItem == null)
                continue;

            Item item = slot.currentSlotItem.GetComponent<Item>();

            if (item != null && item.Data == itemData)
            {
                RemoveItem(slot);
                removedCount++;
            }
        }

        return removedCount;
    }
    #endregion


}
