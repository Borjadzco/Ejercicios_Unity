using TMPro; 
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManaguer : MonoBehaviour
{
    public static GameManaguer instance;
    private int puntos = 0;
    private int totalpuntos = 6;
    public TextMeshProUGUI textoPuntos;

    private void Awake()
    {
        
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    
    public void SumarPunto()
    {
        puntos++;
        Debug.Log("Puntos: " + puntos);
        if (textoPuntos != null)
        {
            textoPuntos.text = "Puntos: " + puntos.ToString();
        }
        if (puntos >= totalpuntos) {
            Level2();
        }
    }
    public void Level2()
    {
        SceneManager.LoadScene("Level2");
    }
}


