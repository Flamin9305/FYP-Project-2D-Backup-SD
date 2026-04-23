using UnityEngine;
using UnityEngine.SceneManagement;

public class BacktoMenu : MonoBehaviour
{
    public void OnBackMenu()
    {
        SceneManager.LoadScene("Main Menu");
    }
}
