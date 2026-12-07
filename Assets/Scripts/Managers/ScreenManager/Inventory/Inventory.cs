using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEditor.Experimental.GraphView;
using UnityEngine;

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
        for (int i = 0; i < Slots.Length; i++)
        {
            if (Slots[i].currentSlotItem == null)
            {
                Item item = go.GetComponent<Item>();
                Slots[i].currentSlotItem = item.Data.ItemPrefab;
                Slots[i].SlotItemRenderer.sprite = item.Data.ItemPic;
                Destroy(go);
                return;
            }

        }

        if (Slots[Slots.Length - 1].currentSlotItem != null)
        {
            Debug.Log("L'inventaire est plein");
        }
    }
    #endregion


}
