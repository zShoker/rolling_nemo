using UnityEngine;

public class FishController : MonoBehaviour
{
    public Rigidbody playerRb;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void LateUpdate()
    {
        Vector3 v = playerRb.linearVelocity;   //“®‚¢‚½•ûŒü‚Æ‘¬‚³‚ð‘ã“ü
        v.y = 0f;

        //GameObject player = GameObject.FindGameObjectWithTag("Player");
                     
        //player.GetComponent<Rigidbody>().linearVelocity ;

        if (v.sqrMagnitude < 0.01f)
            return;

        Quaternion cancelParent = Quaternion.Inverse(playerRb.transform.rotation);@@//player ‚Ì‰ñ“]‚ð–³Ž‹
        Quaternion worldRot = Quaternion.LookRotation(v.normalized);

        transform.localRotation = cancelParent * worldRot;
    }
}
