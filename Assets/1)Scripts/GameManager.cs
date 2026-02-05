using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public float timer;
    public float curretTimer;
    public static UnityAction GameOverEvent;
    public Canvas gameOverCanvas;
    private void OnEnable()
    {
        GameOverEvent += GameOver;
    }
    private void OnDisable()
    {
        GameOverEvent -= GameOver;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        curretTimer = timer;
    }

    // Update is called once per frame
    void Update()
    {
        /*curretTimer-=Time.deltaTime;
        if (curretTimer<=0)
        {
           BuildingManager.waterRequiredEvent?.Invoke();    
           curretTimer= timer;
        }*/
    }
    public void GameOver()
    {   
        gameOverCanvas.gameObject.SetActive(true);
        Time.timeScale=0;
    }
    public void RestartGame()
    {
        Time.timeScale=1;
        UnityEngine.SceneManagement.SceneManager.LoadScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex);
    }

}
