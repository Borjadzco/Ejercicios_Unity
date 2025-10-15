using UnityEngine;
using UnityEngine.InputSystem;

public class Jugador : MonoBehaviour
{
    private Rigidbody rb;
    public float velocidad = 10f;
    public Vector2 moveInput;
    public float movementX;
    public float movementY;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void OnMove(InputValue movementValue){
        moveInput = movementValue.Get<Vector2>();
        movementX = moveInput.x;
        movementY = moveInput.y;
    }
    private void FixedUpdate() {
        Vector3 movement = new Vector3(movementX, 0.0f, movementY);
        rb.AddForce(movement * velocidad);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
