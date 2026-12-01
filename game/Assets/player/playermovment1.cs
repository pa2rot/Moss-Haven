using UnityEngine;
using UnityEngine.InputSystem;
public class playermovment : MonoBehaviour
{
    private Rigidbody2D rb;
    public float speed = 5f;
    public float accelerationTime = .5f;
    public float dampening = .5f;
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        
    }
    private void FixedUpdate() {
        if (Keyboard.current.aKey.isPressed)
        {
            rb.AddForce(Vector2.left * speed);
        }
        if (Keyboard.current.dKey.isPressed)
        {
            rb.AddForce(Vector2.right * speed);
        }
    }
    
}
