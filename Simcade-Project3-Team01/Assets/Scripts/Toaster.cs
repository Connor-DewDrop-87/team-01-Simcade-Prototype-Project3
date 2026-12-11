using NUnit.Framework;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Toaster : MonoBehaviour
{
    TextMeshProUGUI gameText;
    public bool GameOver = false;
    public bool GameLost = false;
    public enum GameType
    {
        TIMED,
        LIMIT
    }
    public GameType type;
    // Timed
    public float timeLeft = 60;
    // Limit
    public int amountOfToasts = 10;
    // Win or Lose Particles
    public bool particlesOn = false;
    public GameObject winParticles;
    public GameObject loseParticles;
    // Win or Lose Text
    public GameObject backgroundOfWinText;
    public GameObject backgroundOfLoseText;
    public TextMeshProUGUI winOrLoseText;
    public string levelToReset;

    // Audio Sources for Lose & Win
    public AudioSource loseSFX;
    public AudioSource winSFX;
    void Start()
    {
        gameText = GameObject.Find("GameType").GetComponent<TextMeshProUGUI>();
        winOrLoseText = GameObject.Find("WinText").GetComponent<TextMeshProUGUI>();
        backgroundOfWinText = GameObject.Find("WinTextBacking");
        backgroundOfLoseText = GameObject.Find("LoseTextBacking");
        backgroundOfWinText.SetActive(false);
        backgroundOfLoseText.SetActive(false);
    }

    void Update()
    {
        switch (type)
        {
            case GameType.TIMED:
                if (GameOver==true)
                {
                    // Do Nothing
                    break;
                }
                timeLeft -= Time.deltaTime;
                if (timeLeft <= 0)
                {
                    timeLeft = 0;
                    GameOver = true;
                    GameLost = true;
                }
                gameText.text = "Time Left: " + GetTimeText();
                break;

            case GameType.LIMIT:
                gameText.text = $"Slices Left: {amountOfToasts}";
                // Nothing Else; All Handled by other scripts
                break;
        }
        if (GameOver==true)
        {
            // Save the current Scene for Later so it can be reset
            levelToReset = SceneManager.GetActiveScene().name;
            if (GameLost == true)
            {
                backgroundOfLoseText.SetActive(true);
                if (particlesOn == false)
                {
                    winOrLoseText.text = "You Ran Out of Time!\nTry Again? (Press Space)";
                    Instantiate(loseParticles, transform);
                    particlesOn = true;
                    Debug.Log("You Lost the Game!!!");

                    // Play Lose Sound
                    loseSFX.Play();
                }
            }
            else
            {
                backgroundOfWinText.SetActive(true);
                if (particlesOn == false)
                {
                    winOrLoseText.text = "You made Toast!\nTry Again? (Press Space)";
                    Instantiate(winParticles, transform);
                    particlesOn = true;
                    Debug.Log("You Won the Game!!!");

                    // Play Win Sound
                    winSFX.Play();
                }
                
            }
            // Reset Scene
            if (Input.GetKeyDown(KeyCode.Space))
            {
                SceneManager.LoadScene(levelToReset);
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Bread")
        {
            // Win the Game!!!
            GameOver = true;
            GameLost = false;
            Destroy(other.gameObject);
        }
        
    }
    // Reference used: https://gamedevbeginner.com/how-to-make-countdown-timer-in-unity-minutes-seconds/
    public string GetTimeText()
    {
        float minutes = Mathf.FloorToInt(timeLeft / 60);
        float seconds = Mathf.FloorToInt(timeLeft % 60);

        return string.Format("{0:0}:{1:00}", minutes, seconds);
    }
}
