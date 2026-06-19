using Unity.Cinemachine;
using UnityEngine;

public class trap : MonoBehaviour
{
    [SerializeField]public  float rotationSpeed=100;
    [SerializeField] Vector3 axis = new Vector3(0, 1, 0);
    Rigidbody rb;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
        float angle=rotationSpeed* Time.deltaTime;
        
        transform.Rotate(axis, angle);
    }

}
