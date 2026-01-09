using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public float delay = 1f;
    bool hasGameEnded = false;
    public GameObject completeLevelUI;
    public void CompleteLevel()
    {
        Debug.Log("Level Complete!");
        completeLevelUI.SetActive(true);
    }
    public void EndGame()
    {
        if (hasGameEnded == false)
        {
            hasGameEnded = true;
            Debug.Log("Game Over!");
            Invoke("Restart", delay);
        }
    }
    void Restart()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene().name);
    }
}
