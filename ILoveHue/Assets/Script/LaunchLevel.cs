using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LaunchLevel : MonoBehaviour
{
    [SerializeField]
    List<LevelScriptable> LevelScriptebles;
    [SerializeField]
    [HideInInspector]
    LevelScriptable currentLevelData;
    LaunchLevel instance;
    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            LoadSettings();
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void LaunchLevel1()
    {
        SceneManager.LoadScene("Game");
    }

    public void LaunchLevel2()
    {
        SceneManager.LoadScene("Game1");
    }

    public void LaunchLevel3()
    {
        SceneManager.LoadScene("Game2");
    }

    public void LaunchLevel4()
    {
        SceneManager.LoadScene("Game3");
    }

    public void LaunchLevel5()
    {
        SceneManager.LoadScene("Game4");
    }

    void LoadSettings()
    {
        GameObject game = GameObject.Find("GameCanvas");
        if (game != null)
        {
            game.GetComponent<CellScript>().LaunchCell();
        }
    }
}
