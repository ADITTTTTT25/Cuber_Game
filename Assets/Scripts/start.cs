using UnityEngine;
using UnityEngine.SceneManagement;

public class start : MonoBehaviour
{
    public void startGame()
    { 
        UnityEngine.SceneManagement.SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }
}
