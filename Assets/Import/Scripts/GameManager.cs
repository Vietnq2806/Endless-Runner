using UnityEngine;
using TMPro;
using System.Collections;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;
    private float gamespeed = 5f;
    [SerializeField] private float speedIncrease = 0.15f;
    [SerializeField] private TextMeshProUGUI scoreText;
    private float score = 0f;
    [SerializeField] private GameObject scoreTextObject;
    [SerializeField] private GameObject gameStart;
    [SerializeField] private GameObject gameOver;
    private bool isGameOver = false;
    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
}
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartGame();
    }

    // Update is called once per frame
    void Update()
    {
        HandleStartGameInput();
        HandleExitToMenuInput();
        if (!isGameOver)
        {
            UpdateGameSpeed();
            UpdateScore();
        }    
    }
    public float GetGameSpeed()
    {
        return gamespeed;
    }
    private void UpdateGameSpeed()
    {
        gamespeed += speedIncrease * Time.deltaTime;
    }
    private void UpdateScore()
    {
        score += Time.deltaTime * 10;
        scoreText.text = "Score: " + Mathf.FloorToInt(score);
    }
    private void StartGame()
    {
        Time.timeScale = 0f;
        scoreTextObject.SetActive(false);
        gameStart.SetActive(true);
        gameOver.SetActive(false);
    }   
    private void HandleStartGameInput()
    {
        if(Input.GetKeyDown(KeyCode.Return))
        {
            Time.timeScale = 1f;
            scoreTextObject.SetActive(true);
            gameStart.SetActive(false);
        }
    }  
    public void GameOver()
    {
        isGameOver = true;
        gameOver.SetActive(true);
        Time.timeScale = 0f;
        StartCoroutine(ReLoadScene());
    }
    private IEnumerator ReLoadScene()
    {
        yield return new WaitForSecondsRealtime(1f);
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
    private void HandleExitToMenuInput()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            LoadMenu();
        }
    }
    public void LoadMenu()
    {
        Time.timeScale = 1f; // reset time
        SceneManager.LoadScene("Menu"); // đổi "Menu" thành tên scene menu của bạn
    }
}
