using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class InGameMenuUI : MonoBehaviour
{
    
    public int coin;
    public int totalCoin;

    public TMP_Text coinText;
    public GameObject flag;

    public GameObject pausePanel;
    public GameObject winPanel;
    public GameObject losePanel;
    public GameObject inGamePanel;
    public GameObject quizzPanel;

     GameObject barrier;
    GameObject redBarrier;

    GameObject quizz;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        coin = 0;
        totalCoin = GameObject.FindGameObjectsWithTag("Coin").Length;　　　　　//coinいくつあるかを調べる
        AudioManager.instance.PlayMusic("GameMusic");

        barrier = GameObject.FindGameObjectWithTag("Barrier");
        redBarrier = GameObject.FindGameObjectWithTag("RedBarrier");


        
        GameManager.instance.CheckCurrentLevel();
        if (GameManager.instance.currentLevelIndex == 1)    //quizzpanel を開く
        {
            GameManager.instance.OnGamePause();
            inGamePanel.SetActive(false);
            quizzPanel.SetActive(true);
        }


    }

    // Update is called once per frame
    void Update()
    {
        SetCoinText();
        BarrierDisppear();
    }

    public void SetCoinText()
    {
        coinText.text = "    "+(coin) + "/" + (totalCoin);
    }

    public void QuizzAppear()
    {
        GameManager.instance.OnGamePause();
        GameManager.instance.CheckCurrentLevel();
        if (GameManager.instance.currentLevelIndex >= 2)    //今どこにあるかを最初に確認してからquizzpanel を開く
        {
            inGamePanel.SetActive(false);
            quizzPanel.SetActive(true);
        }

        
    }

    public void QuizzBackButton()
    {
        GameManager.instance.OnGameResume();
        inGamePanel.SetActive(true);
        quizzPanel.SetActive(false);
    }

    public void ShowGameWinUI()
    {
        inGamePanel.SetActive(false);                   //In Game内のテキストとをオフーにする
        winPanel.SetActive(true);                       //winpanel を開く
        GameManager.instance.OnGameWin();               //instance は書かないといけない


    }

    public void ShowGameLoseUI()
    {
        inGamePanel.SetActive(false);
        losePanel.SetActive(true);
        GameManager.instance.OnGameLose();

    }

    public void ShowGamePauseUI()
    {
        inGamePanel.SetActive(false);
        pausePanel.SetActive(true);
        GameManager.instance.OnGamePause();

    }

    public void ShowGameResumeUI()
    {
        pausePanel.SetActive(false);
        inGamePanel.SetActive(true);
        GameManager.instance.OnGameResume();
    }

    public void MainMenuButton()
    {
        GameManager.instance.LoadScene(0);
    }

    public void NextLevelButton()
    {
        GameManager.instance.LoadNextLevel();
    }

    public void RestartButton()
    {
        
        GameManager.instance.OnGameRestart();
    }

    public void BarrierDisppear()            //coinを集め終わったらbarrierがなくなる
    {
        if (coin >= totalCoin)
        {
            barrier.SetActive(false);
        }
    }

   


}
