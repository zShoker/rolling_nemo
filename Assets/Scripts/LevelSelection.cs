using UnityEngine;
using UnityEngine.UI;

public class LevelSelection : MonoBehaviour
{
    public Button[] levelButtons;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        int levelAt = PlayerPrefs.GetInt("levels", 1);

        for (int i = 0; i < levelButtons.Length; i++)
        {
            if (i + 1 <= levelAt)
            {
                levelButtons[i].interactable = true;
            }
            else
            {
                levelButtons[i].interactable = false;
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        //int levelAt = PlayerPrefs.GetInt("levels", GameManager.instance.currentLevelIndex);

        //for (int i = 0; i < levelButtons.Length; i++)
        //{
        //    if (i  > levelAt)
        //    {
        //        levelButtons[i].interactable = true;
        //    }
        //}
    }
}
