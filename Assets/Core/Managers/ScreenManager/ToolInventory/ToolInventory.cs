using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Windows;

public class ToolInventory : QuickMenu
{
    
    [field:SerializeField] public ToolInventorySlot[] Slots;
    [SerializeField] private GameManager GM;

    [SerializeField] private bool shouldMoveToFinalPosition = false;
    [SerializeField] private bool shouldMoveBack;

    private Vector2[] slotDestinations;
    public float SlotMoveSpeed;
    public float radius;
    public float offsetZ = -0.1f;
    private float growthFactor = 2f;

    private void Awake()
    {

        Index = 0;
        
    }
    private void Start()
    {

        Slots[0].Tool = new DefaultSword();
        Slots[1].Tool = new PickAxeTool();
        
    }

    private void Update()
    {
        if (shouldMoveToFinalPosition)
        {
            MoveSlotsToDestination();
        }
        if (shouldMoveBack)
        {
            MoveBack();
        }
        if (isScreenOpened)
        {
            if (GM.Input.RMoveInput.magnitude > 0.1f)
            {
                float angle = Mathf.Atan2(GM.Input.RMoveInput.y, -GM.Input.RMoveInput.x) * Mathf.Rad2Deg;

                // Ajuster l'angle pour qu'il soit entre 0° et 360°
                if (angle < 0) angle += 360f;

                // Déterminer le slot actif
                int slot = GetSlotFromAngle(angle);
                if (slot == -1)
                {
                    slot = Slots.Length-1;
                }
                MoveIndex(slot);
            }

        }
    }


    public override void Open()
    {
        isScreenOpened = true;
        foreach (var slot in Slots)
        {
            slot.gameObject.SetActive(true);
        }
        if (slotDestinations == null || slotDestinations.Length != Slots.Length)
        {
            slotDestinations = new Vector2[Slots.Length];
        }

        for (int i = 0; i < Slots.Length; i++)
        {
            Slots[i].transform.position = GM.player.transform.position;
        }

        DefineSlotDestination();
        shouldMoveToFinalPosition = true;
        UpdateSelectedSlotIndex();
    }
    public override void Close()
    {
        isScreenOpened = false;
        for (int i = 0; i < Slots.Length; i++)
        {
            if (Slots[i] == Slots[Index])
            {
                Slots[i].ItemIcon.localScale /= growthFactor;
            }
        }
        shouldMoveBack = true;
    }
    public override void MoveIndex(int newIndex)
    {
        if (Slots[Index] != Slots[newIndex])
        {

            for (int i = 0; i < Slots.Length; i++)
            {
                if (Slots[Index] != Slots[newIndex])
                {

                    if (Slots[i] == Slots[Index])
                    {
                        Slots[i].ItemIcon.localScale /= 2f;
                    }
                }
            }
            Index = newIndex;
            UpdateSelectedSlotIndex();
        }
    }
    public override void UpdateSelectedSlotIndex()
    {
        for (int i = 0; i < Slots.Length; i++)
        {
            if (Slots[i] == Slots[Index])
            {
                Slots[Index].ItemIcon.localScale *= growthFactor;
            }
        }
    }


    private void MoveSlotsToDestination()
    {
        bool allSlotsReached = true;

        for (int i = 0; i < Slots.Length; i++)
        {

            Slots[i].transform.position = Vector2.MoveTowards(
                Slots[i].transform.position,
                slotDestinations[i],
                SlotMoveSpeed * Time.deltaTime);


            if (Vector2.Distance(Slots[i].transform.position, slotDestinations[i]) > 0.1f)
            {
                allSlotsReached = false;
            }
        }


        if (allSlotsReached)
        {
            shouldMoveToFinalPosition = false;
        }
    }
    private void MoveBack()
    {
        for (int i = 0; i < Slots.Length; i++)
        {

            Slots[i].transform.position = Vector2.MoveTowards(
                Slots[i].transform.position,
                new Vector3(GM.player.transform.position.x,
                        GM.player.transform.position.y,
                        GM.player.transform.position.z + 4),
                SlotMoveSpeed * Time.deltaTime);


            if (Vector2.Distance(Slots[i].transform.position, GM.player.transform.position) < 0.1f)
            {

                foreach (var slot in Slots)
                {
                    slot.gameObject.SetActive(false);
                }
                shouldMoveBack = false;
            }
        }
    }

    #region DefineSlotPosition
    int GetSlotFromAngle(float angle)
    {
        // Parcours des slots pour trouver celui qui correspond
        for (int i = 0; i < Slots.Length; i++)
        {
            float slotWidth = 180 / (Slots.Length-1);
            // Calcul de l'angle central de ce slot
            float centralAngle = i * (slotWidth);

            // Calcul des limites de la zone
            float minAngle = centralAngle - (slotWidth / 2);
            float maxAngle = centralAngle + (slotWidth / 2);

            // Ajustement pour gérer les angles négatifs et dépasser 360°
            if (minAngle < 0) minAngle += 360f;
            if (maxAngle >= 360f) maxAngle -= 360f;
 
            // Vérifier si l'angle est dans la zone
            if (IsAngleInRange(angle, minAngle, maxAngle))
            {
                return i; // Retourner le slot correspondant
            }
            
        }
        Debug.Log("la valeur est hors range");
        return -1;

    }
    bool IsAngleInRange(float angle, float min, float max)
    {
        if (min < max)
        {
            return angle >= min && angle <= max;
        }
        else
        {
            // Cas où la zone traverse 0° (ex. 350° à 10°)
            return angle >= min || angle <= max;
        }
    }
    private void DefineSlotDestination()
    {
        
        float angleStep = -180f / (Slots.Length- 1); 
        float startAngle = 180f; 

        for (int i = 0; i < Slots.Length; i++)
        {
            float angle = startAngle + (angleStep * i);
            float radians = angle * Mathf.Deg2Rad; 

            Vector2 slotPosition = new Vector2(
                GM.player.transform.position.x + Mathf.Cos(radians) * radius,
                GM.player.transform.position.y + Mathf.Sin(radians) * radius
            );

            slotDestinations[i] = slotPosition;
        }
    }
    #endregion


    public void UseTool(PlayerScript player)
    {
        Slots[Index].Tool.UseTool(player);
    }
}
