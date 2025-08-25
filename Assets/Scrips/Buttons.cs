using UnityEngine;
using UnityEngine.SceneManagement;

public class Buttons : MonoBehaviour
{
    public void playButton()
    {
        SceneManager.LoadScene("1");
    }
    public void QuitButton()
    {
        Application.Quit();
    }
}
