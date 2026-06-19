using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    public int currentLevelIndex;
    public int totalLevelIndex;

    public GameObject explosiveVFX;
    public GameObject confettiVFX;

    //public PlayerController playerController;

    GameObject[] enemies;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;  //thsi so ter d Class ko pyw tr GameManager
        }
        else
        {
            Destroy(gameObject);
        }
        DontDestroyOnLoad(gameObject);   //scene pyg lae tae. a chain mhr d class ko destroy ma loke pho.
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        GameQuit();
    }
    public void OnGameLose()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");           //ïâÇØÇΩÇÁplayerÇ™é©îöÇµÇƒè¡Ç¶ÇÈ
        Instantiate(explosiveVFX,player.transform.position,Quaternion.identity);
        player.SetActive(false);
    }

    public void OnGameWin()
    {
        GameObject flag = GameObject.FindGameObjectWithTag("Flag");               //goalÇ©ÇÁeffectÇ™èoÇƒÇ≠ÇÈ
        Instantiate(confettiVFX, flag.transform.position, Quaternion.identity);  

        GameObject player = GameObject.FindGameObjectWithTag("Player");
        player.GetComponent<PlayerController>().playerSpeed = 0f;                //playerÇ™Ç‡Ç§ìÆÇ©Ç»Ç¢
        player.GetComponent<Rigidbody>().linearVelocity = Vector3.zero;        
        player.GetComponent<Rigidbody>().angularVelocity = Vector3.zero;
        player.GetComponent<Rigidbody>().Sleep();

        //enemies = GameObject.FindGameObjectsWithTag("Enemy");                   //enemyÇ™é©îö
        //if (enemies.Length == 0) { return; };
        //foreach(GameObject enemy in enemies)
        //{
        //    Instantiate(explosiveVFX, enemy.transform.position, Quaternion.identity);
        //    enemy.SetActive(false);
        //}

        CheckCurrentLevel();
        PlayerPrefs.SetInt("levels", currentLevelIndex+1);    //èüÇ¡ÇΩÇÁ éüÇÃlevelÇ‡ï€ë∂Ç∑ÇÈ
    }

    public void OnGameRestart()
    {
        OnGameResume(); 
        CheckCurrentLevel();
        LoadScene(currentLevelIndex);
        /*playerController.RespawnPlayer();  */   //
    }

    public void OnNextLevel()
    {

    }

    public void CheckCurrentLevel()
    {
        currentLevelIndex = SceneManager.GetActiveScene().buildIndex;
    }

    public void LoadNextLevel()
    {

        CheckCurrentLevel();
        LoadScene(currentLevelIndex + 1);                           //éÛÇØéÊÇ¡ÇΩlevelÇ1ëùÇ‚Ç∑
    }

    public void LoadScene(int sceneIndex)                          //LoadScene
    {
       // OnGameResume();
        SceneManager.LoadScene(sceneIndex);
    }

    public void OnGamePause()
    {
        Time.timeScale = 0;             //pause the game
    }

    public void OnGameResume()
    {
        Time.timeScale = 1;             //resume the game
    }

    public void GameQuit()
    {
        if(Input.GetKeyDown(KeyCode.Escape))
        {
            Application.Quit();
        }
    }

}
