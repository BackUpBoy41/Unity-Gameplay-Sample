using System.Collections;
using System.Collections.Generic;
using System.IO;
using Unity.VisualScripting;
using UnityEngine;

public class InteractableRadar : MonoBehaviour
{
    public List<GameObject> CloseInteractable = new List<GameObject>();
    public GameObject nearestInteractableObject;
    public IInteractable nearestInteractable;

    private void Update()
    {
        UpdateInteractability();
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.layer == LayerMask.NameToLayer("Interactable"))
        {
            
            if (!CloseInteractable.Contains(collision.gameObject))
            {
                CloseInteractable.Add(collision.gameObject);
            }
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        
        if (collision.gameObject.layer == LayerMask.NameToLayer("Interactable"))
        {
            if (CloseInteractable.Contains(collision.gameObject))
            {
                CloseInteractable.Remove(collision.gameObject);
                collision.GetComponent<IInteractable>().StopDisplayingAsInteractable();
            }
            
        }
    }


    private void UpdateInteractability()
    {

        float shortestDistance = float.MaxValue;

        // Trouver l'objet interactable le plus proche
        for (int i = 0; i < CloseInteractable.Count; i++)
        {
            GameObject interactableObject = CloseInteractable[i];
            float distance = Vector2.Distance(transform.position, interactableObject.transform.position);

            if (distance < shortestDistance)
            {
                shortestDistance = distance;
                nearestInteractableObject = interactableObject;
            }
        }

        // Mettre à jour l'affichage d'interactabilité
        for (int i = 0; i < CloseInteractable.Count; i++)
        {
            GameObject interactableObject = CloseInteractable[i];

            if (interactableObject == nearestInteractableObject)
            {
                nearestInteractable = nearestInteractableObject.GetComponent<IInteractable>();
                nearestInteractable.DisplayAsInteractable();
            }
            else
            {
                interactableObject.GetComponent<IInteractable>()?.StopDisplayingAsInteractable();
            }
        }


    }


}
