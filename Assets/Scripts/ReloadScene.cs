using UnityEngine;
using UnityEngine.SceneManagement;

public class ReloadScene : MonoBehaviour
{
    private static bool isReloaded; 

    private void Start()
    {
        /*DontDestroyOnLoad(gameObject);*/ 

        if (!isReloaded)
        {
            isReloaded = true;
            SceneManager.LoadScene(1);
        }
    }
}
