using UnityEngine;
using UnityEngine.SceneManagement; 

public class SueloTrampa : MonoBehaviour
{
    private void OnCollisionEnter(Collision collision)
    {
        // Si el jugador toca el suelo trampa
        if (collision.gameObject.CompareTag("Jugador"))
        {
            // Recargar la escena "Level1"
            SceneManager.LoadScene("Level1");
        }
    }
}

