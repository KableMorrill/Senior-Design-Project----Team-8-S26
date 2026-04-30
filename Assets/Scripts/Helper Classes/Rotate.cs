using UnityEngine;

public class Rotate : MonoBehaviour
{
    [SerializeField] public float RotationSpeed;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        //transform.Rotate(Vector3.up * RotationSpeed * Time.deltaTime);
        transform.Rotate(Vector3.forward * RotationSpeed * Time.deltaTime);
    }
}
