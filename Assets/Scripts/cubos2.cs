using UnityEngine;

public class cubos2 : MonoBehaviour
{
    private void OnCollisionEnter(Collision collision)
    {
        // Verifica que el objeto que colisiona tenga el tag "Jugador"
        if (collision.gameObject.CompareTag("Jugador"))
        {
            // Sumar punto en GameManaguer2
            if (GameManaguer2.instance != null)
            {
                GameManaguer2.instance.SumarPunto();
            }
            else
            {
                Debug.LogWarning("⚠️ GameManaguer2 no está en la escena!");
            }

            // Destruir el cubo
            Destroy(gameObject);
        }
    }
}

