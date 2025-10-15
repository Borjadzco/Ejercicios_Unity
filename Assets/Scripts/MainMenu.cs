using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
   public GameObject Credito;
    public GameObject mainMenu;
    public void OpenCreditosPanel() { 
        mainMenu.SetActive(false);
        Credito.SetActive(true);
    }
    public void OpenMainMenuPanel()
    {
        mainMenu.SetActive(true);
        Credito.SetActive(false);
    }
    public void QuitGame() { 
        Application.Quit();
    }
    public void PlayGame() {
        SceneManager.LoadScene("Level1");
    }
}
