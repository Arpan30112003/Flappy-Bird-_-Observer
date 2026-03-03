using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class UIManager : MonoBehaviour {


    [SerializeField] private Text scoreText;
    [SerializeField] private GameObject gameOverImage;
    [SerializeField] private GameObject startGameImage;
    [SerializeField] private GameObject playButton;
    [SerializeField] private GameObject restartButton;


    private float score;



    private void Start() {
        Time.timeScale = 0f;
        gameOverImage.SetActive(false);
        restartButton.SetActive(false);
        scoreText.enabled = false;

        PlayerController.Instance.OnScoring += Player_OnScoring;
        PlayerController.Instance.OnColliding += Player_OnColliding;
    }

    private void Player_OnColliding(object sender, System.EventArgs e) {
        gameOverImage.SetActive(true);
        restartButton.SetActive(true);
        Time.timeScale = 0f;
    }

    private void Player_OnScoring(object sender, System.EventArgs e) {
        score++;
        scoreText.text = score.ToString();
        //scoreText.text = "Score : " + score;
    }

    public void Play() {
        Time.timeScale = 1.0f;
        playButton.SetActive(false);
        startGameImage.SetActive(false);
        scoreText.enabled = true;
    }

    public void Restart() {
        Time.timeScale = 1.0f;
        restartButton.SetActive(false);
        gameOverImage.SetActive(false);
        SceneManager.LoadScene(0);
    }
}
