using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoaderRadar : MonoBehaviour
{
    public string[] scenesToLoad;
    public string[] scenesToUnload;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        scenesToLoad = collision.GetComponent<SceneMarkScript>()?.scenesToLoad;
        scenesToUnload = collision.GetComponent<SceneMarkScript>()?.scenesToUnload;

        if (collision.CompareTag("SceneMark"))
        {
            // Charger les scènes additivement
            if (scenesToLoad != null)
            {
                foreach (string sceneName in scenesToLoad)
                {
                    if (!SceneManager.GetSceneByName(sceneName).isLoaded)
                    {
                        SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Additive);
                    }
                }
            }

            // Décharger les scènes
            if (scenesToUnload != null)
            {
                foreach (string sceneName in scenesToUnload)
                {
                    if (SceneManager.GetSceneByName(sceneName).isLoaded)
                    {
                        SceneManager.UnloadSceneAsync(sceneName);
                    }
                }
            }
        }
    }
}
