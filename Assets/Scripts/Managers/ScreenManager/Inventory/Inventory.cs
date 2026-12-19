using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using Unity.VisualScripting.Antlr3.Runtime.Misc;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.SceneManagement;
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
    [SerializeField] private QuestManager questManager;
    [SerializeField] private ItemPersistenceManager itemPersistenceManager;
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
        if (Time.time - lastInputTime <= inputDelay)
            return;

        float threshold = 0.5f;

        if (NavigationInput.magnitude < threshold)
            return;

        int movement;

        if (Mathf.Abs(NavigationInput.x) >= Mathf.Abs(NavigationInput.y))
        {
            movement = (int)Mathf.Sign(NavigationInput.x);
        }
        else
        {
            movement = (int)Mathf.Sign(NavigationInput.y) * 3;
        }

        Index = (Index + movement + Slots.Length) % Slots.Length;

        lastInputTime = Time.time;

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
                Slots[i].ItemGUID = item.GUID;
                Slots[i].SlotItemRenderer.sprite = item.Data.ItemPic;
                Slots[i].SlotItemRenderer.enabled = true;

                if (!string.IsNullOrEmpty(item.GUID))
                {
                    itemPersistenceManager.RegisterCollectedItem(item.GUID);
                }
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

        GameObject droppedItem = Instantiate(slot.currentSlotItem, position, Quaternion.identity);SceneManager.MoveGameObjectToScene(droppedItem,SceneManager.GetSceneByName("InGame"));
        droppedItem.GetComponent<Item>().SetGUID(slot.ItemGUID);

        RemoveItem(slot);

        Index = (Index + 1) % Slots.Length;
        UpdateSelectedSlotIndex();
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
        slot.ItemGUID = null;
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
