using UnityEngine;

public class Cubos : MonoBehaviour
{
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Jugador"))
        {
       
            GameManaguer.instance.SumarPunto();


            Destroy(gameObject);
        }
    }
}

