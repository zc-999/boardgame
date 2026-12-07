using UnityEngine;

public class Movement : MonoBehaviour
{

    public float speed = 2;
    public Rigidbody rb;
    Vector3 moveDirection;

    void Start()
    {
        
    }

    void Update()
    {
        moveDirection = new Vector3(Input.GetAxis("Horizontal"), 0 , Input.GetAxis("Vertical"));
    }

    void FixedUpdate()
    {
        rb.linearVelocity = moveDirection * speed;
    }
}
