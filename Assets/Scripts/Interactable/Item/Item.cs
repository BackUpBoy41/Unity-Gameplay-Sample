using System;
using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public abstract class Item : MonoBehaviour, IItem
{

    [SerializeField] private GameObject Displayer;

    [SerializeField] private bool canInteract = false;
    public bool CanInteract { get => canInteract; set => canInteract = value; }

    [field: SerializeField] public ItemData Data { get; protected set; }

    [SerializeField] private GameEvent OnPickItem;

    [SerializeField] private string guid;

    public string GUID => guid;
    public void SetGUID(string value)
    {
        guid = value;
    }
    private void OnValidate()
    {
#if UNITY_EDITOR
        if (UnityEditor.EditorUtility.IsPersistent(this) ||
            UnityEditor.SceneManagement.PrefabStageUtility.GetPrefabStage(gameObject) != null)
        {
            return;
        }

        if (string.IsNullOrEmpty(guid))
        {
            guid = System.Guid.NewGuid().ToString();
        }
#endif
    }

    public void DisplayAsInteractable()
    {
        Displayer.SetActive(true);
        CanInteract = true;
    }

    public void StopDisplayingAsInteractable()
    {
        Displayer.SetActive(false);
        canInteract = false;
    }
    
    public virtual void Interact()
    {
        Pick();
    }
    
    public virtual void Pick()
    {
        OnPickItem.RaiseWithGameObject(this.gameObject);
    }
}
