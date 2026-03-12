using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class SceneLoader : MonoBehaviour
{
    public void Start() {
        DontDestroyOnLoad(gameObject);
    }

    public void LoadGame() {
        StartCoroutine(_LoadGame());

        IEnumerator _LoadGame() {
            AsyncOperation asyncLoad = SceneManager.LoadSceneAsync("Schmup");
            while (!asyncLoad.isDone) {
                yield return null;
            }
        }
    }

    public void LoadCredits() {
        StartCoroutine(_LoadCredits());

        IEnumerator _LoadCredits() {
            AsyncOperation asyncLoad = SceneManager.LoadSceneAsync("Credits");
            while (!asyncLoad.isDone) {
                yield return null;
            }
            yield return new WaitForSeconds(5f);
            AsyncOperation asyncLoad2 = SceneManager.LoadSceneAsync("Tuesday");
        }
    }
}
