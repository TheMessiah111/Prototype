using UnityEngine;

public class PlayerController : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private float speed = 20f;
    private float turnSpeed = 45f;
    private float horizontalInput;
    private float forwardInput;
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        PlaneMovement();
    }
    private void PlaneMovement(){
     forwardInput = Input.GetAxis("Vertical"); 
        horizontalInput = Input.GetAxis("Horizontal");
        transform.Translate(Vector3.forward *Time.deltaTime *speed * forwardInput);
        transform.Rotate(Vector3.up , Time.deltaTime * horizontalInput * turnSpeed);
}
    
}
