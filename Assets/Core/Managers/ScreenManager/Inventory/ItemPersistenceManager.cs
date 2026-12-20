using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ItemPersistenceManager : MonoBehaviour
{
    private HashSet<string> collectedItems = new HashSet<string>();

    public void RegisterCollectedItem(string guid)
    {
        collectedItems.Add(guid);
        
    }

    public bool IsItemCollected(string guid)
    {
        return collectedItems.Contains(guid);
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        foreach (GameObject root in scene.GetRootGameObjects())
        {
            foreach (Item item in root.GetComponentsInChildren<Item>(true))
            {
                if (IsItemCollected(item.GUID))
                {
                    Destroy(item.gameObject);
                }
            }
        }
    }


}