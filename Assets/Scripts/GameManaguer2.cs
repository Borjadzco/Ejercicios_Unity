using TMPro; 
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManaguer2 : MonoBehaviour
{
    public static GameManaguer2 instance;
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
            Victoria();
        }
    }
    public void Victoria()
    {
        SceneManager.LoadScene("Victoria");
    }
}


