using UnityEngine;

public class QuizzScript : MonoBehaviour
{
    [SerializeField] GameObject quiz;
    [SerializeField] InGameMenuUI ingamemenuUI;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (ingamemenuUI.coin >= ingamemenuUI.totalCoin)
        {
            GameManager.instance.CheckCurrentLevel();
            if (GameManager.instance.currentLevelIndex >= 2)    //¡‚Ç‚±‚É‚ ‚é‚©‚ğÅ‰‚ÉŠm”F‚µ‚Ä‚©‚çquizzpanel ‚ğŠJ‚­
            {
                quiz.SetActive(true);
            }
        }
    }
}
