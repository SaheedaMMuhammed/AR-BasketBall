using UnityEngine;

public class quitPanelButtons : MonoBehaviour
{
    public GameObject panel;
    public void NoButton()
    {
        panel.SetActive(false); 
    }
    public void quitButton()
    {
        Application.Quit();
    }
    public void settingsButton()
    {
        panel.SetActive(true);
    }
}
