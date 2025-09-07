using UnityEngine;

public class PropellerX : MonoBehaviour
{
    public float propellerSpeed = 700f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.Rotate(Vector3.right * propellerSpeed * Time.deltaTime);
    }
}
