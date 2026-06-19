using UnityEngine;
using UnityEngine.EventSystems;

public class CameraController : MonoBehaviour
{
    Vector3 offSet;
    public Transform playerPos;
    
    public PlayerController playerController;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        offSet = transform.position - playerPos.position;
        
    }

    // Update is called once per frame
    void Update()
    {
         transform.position = offSet + playerPos.position;
        

    }

  
}
