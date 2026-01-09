using UnityEngine;
using UnityEngine.SceneManagement;
public class Credits : MonoBehaviour
{
    public void Restart()
    {
        Debug.Log("Restart");
        SceneManager.LoadScene(0) ;
    }
}
