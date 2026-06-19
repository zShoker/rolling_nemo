using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [SerializeField]public float playerSpeed = 8;
    [SerializeField] InGameMenuUI ingamemenuUI;
    [SerializeField] Vector3 respawnPosition;

    Rigidbody rb;
    Animator anim;
    Vector3 playerDir;
    Vector3 adjustedDir;

    Transform mainCamera;

    GameObject quizzAppear;

    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        rb = GetComponent<Rigidbody>();
        anim = GetComponent<Animator>();

        mainCamera = Camera.main.transform;
        respawnPosition = transform.position;

        quizzAppear = GameObject.FindGameObjectWithTag("QuizzPanel");
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        MovePlayer();
        //Debug.Log(adjustedDir.magnitude);
    }

    public void OnMove(InputValue movementValue)
    {
        Vector2 inputDir = movementValue.Get<Vector2>();
        playerDir = new Vector3(inputDir.x, 0, inputDir.y);   //前に進みたくて　z軸のところに　inputDir,y と書く　（x軸も同じ）
    }

    void MovePlayer()
    {
        Vector3 cameraForward = Vector3.Scale(mainCamera.forward, new Vector3(1, 0, 1)).normalized;
        Vector3 cameraRight = Vector3.Scale(mainCamera.right, new Vector3(1, 0, 1)).normalized;

        Vector3 adjustedDir = cameraRight * playerDir.x + cameraForward * playerDir.z;

        rb.AddForce(adjustedDir * playerSpeed * 100 * Time.deltaTime);

        anim.SetFloat("magnitude", playerDir.magnitude);   //０と１によってanimation が違う
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Coin"))
        {
            AudioManager.instance.PlaySFX("Coin");
            
            other.gameObject.SetActive(false);
            ingamemenuUI.coin++;
            if (ingamemenuUI.coin >= ingamemenuUI.totalCoin)
            {
                ingamemenuUI.flag.SetActive(true);
            }
        }

        if (other.gameObject.CompareTag("Flag"))
        {
            AudioManager.instance.PlaySFX("GameWin");

            ingamemenuUI.ShowGameWinUI();


        }

        if(other.gameObject.CompareTag("Checkpoint"))
        {
            respawnPosition=other.transform.position;
            other.gameObject.SetActive(false);
        }

        if (other.gameObject.CompareTag("Respawn"))
        {
            RespawnPlayer();
        }

        if (other.gameObject.CompareTag("Enemy"))
        {
            AudioManager.instance.PlaySFX("Explosion");

            ingamemenuUI.ShowGameLoseUI();
            gameObject.SetActive(false);
            // GameManager.instance.LoadMainMenu();

        }

        if (other.gameObject.CompareTag("RedBarrier"))
        {
            AudioManager.instance.PlaySFX("Explosion");

            ingamemenuUI.ShowGameLoseUI();
            gameObject.SetActive(false);
            // GameManager.instance.LoadMainMenu();

        }

        if (other.gameObject.CompareTag("Quizz"))
        {

            AudioManager.instance.PlaySFX("GameWin");
            ingamemenuUI.QuizzAppear();

        }

        if (other.gameObject.CompareTag("Trap"))
        {
            GameManager.instance.CheckCurrentLevel();
            if (GameManager.instance.currentLevelIndex == 6 || GameManager.instance.currentLevelIndex == 5) { 
            AudioManager.instance.PlaySFX("Explosion");

            RespawnPlayer();
            }

            else
            {
                AudioManager.instance.PlaySFX("Explosion");
                ingamemenuUI.ShowGameLoseUI();
                gameObject.SetActive(false);
            }


               
        }

    }

    public void RespawnPlayer()
    {
        rb.Sleep();
        rb.linearVelocity = Vector3.zero;
        transform.position = respawnPosition;

    }

}
