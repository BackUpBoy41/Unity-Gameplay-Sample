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
        if (collision.CompareTag("SceneMark"))
        {
            Debug.Log(collision.name);
            SceneMarkScript sceneMark = collision.GetComponent<SceneMarkScript>();

            if (sceneMark != null)
            {
                scenesToLoad = sceneMark.scenesToLoad;
                scenesToUnload = sceneMark.scenesToUnload;

                StartCoroutine(UpdateScenes(scenesToLoad, scenesToUnload));
            }
        }
    }

    public IEnumerator UpdateScenes(string[] toLoad, string[] toUnload)
    {
        if (toLoad != null)
        {
            foreach (string sceneName in toLoad)
            {
                if (!SceneManager.GetSceneByName(sceneName).isLoaded)
                {
                    yield return SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Additive);
                }
            }
        }

        if (toUnload != null)
        {
            foreach (string sceneName in toUnload)
            {
                if (SceneManager.GetSceneByName(sceneName).isLoaded)
                {
                    yield return SceneManager.UnloadSceneAsync(sceneName);
                }
            }
        }
    }

    public IEnumerator ResetScenes()
    {
        List<string> toUnload = new List<string>();

        for (int i = 0; i < SceneManager.sceneCount; i++)
        {
            Scene scene = SceneManager.GetSceneAt(i);

            if (scene.name != "InGame" && scene.name != "StartingZone")
            {
                toUnload.Add(scene.name);
            }
        }

        yield return UpdateScenes(new string[] { "StartingZone" }, toUnload.ToArray());
    }
}