using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader
{
    public void Load(string nameScene)
    {
        SceneManager.LoadScene(nameScene);
    }

    public IEnumerator LoadAsync(string nameScene)
    {
        AsyncOperation waitLoading = SceneManager.LoadSceneAsync(nameScene);

        yield return waitLoading;
    }

    public void ReloadCurrentScene()
    {
        string sceneName = SceneManager.GetActiveScene().name;

        Load(sceneName);
    }
}