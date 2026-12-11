using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    TextMeshProUGUI gameText;
    // Win or Lose States
    public bool GameOver = false;
    public bool GameLost = false;
    public int applianceIndex = 0;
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
    private AudioSource ass;
    public AudioClip loseSFX;
    public AudioClip winSFX;
    // Connection to Kitchen Objects
    public GameObject Toaster;
    public GameObject Blender;
    public GameObject Microwave;
    void Start()
    {
        gameText = GameObject.Find("GameType").GetComponent<TextMeshProUGUI>();
        winOrLoseText = GameObject.Find("WinText").GetComponent<TextMeshProUGUI>();
        backgroundOfWinText = GameObject.Find("WinTextBacking");
        backgroundOfLoseText = GameObject.Find("LoseTextBacking");
        backgroundOfWinText.SetActive(false);
        backgroundOfLoseText.SetActive(false);
        ass = GetComponent<AudioSource>();
        Toaster = GameObject.Find("Toaster");
        Microwave = GameObject.Find("Microwave");
        Blender = GameObject.Find("Mixer");
    }

    void Update()
    {
        switch (type)
        {
            case GameType.TIMED:
                if (GameOver == true)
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
        if (GameOver == true)
        {
            CheckWinorLose();
        }
    }

    public void CheckWinorLose()
    {
        // Save the current Scene for Later so it can be reset
        levelToReset = SceneManager.GetActiveScene().name;
        if (GameLost == true)
        {
            backgroundOfLoseText.SetActive(true);
            if (particlesOn == false)
            {
                winOrLoseText.text = "You Ran Out of Time!\nTry Again? (Press Space)";
                Instantiate(loseParticles, Toaster.transform);
                particlesOn = true;
                Debug.Log("You Lost the Game!!!");

                // Play Lose Sound
                ass.clip = loseSFX;
                ass.Play();
            }
        }
        else
        {
            backgroundOfWinText.SetActive(true);
            if (particlesOn == false)
            {
                CheckApplianceIndex(applianceIndex);
                particlesOn = true;
                Debug.Log("You Won the Game!!!");
                // Play Win Sound
                ass.Play();
            }

        }
        // Reset Scene
        if (Input.GetKeyDown(KeyCode.Space))
        {
            SceneManager.LoadScene(levelToReset);
        }
    }

    public void CheckApplianceIndex(int app)
    {
        // Check where the Player Threw the Bread into
        if (app == 0) // Toaster
        {
            winOrLoseText.text = "You made Toast!\nTry Again? (Press Space)";
            Instantiate(winParticles, Toaster.transform);
            ass.clip = winSFX;
        }
        if (app == 1) // Blender
        {
            winOrLoseText.text = "You made Toast!\nTry Again? (Press Space)";
            Instantiate(winParticles, Blender.transform);
            ass.clip = winSFX;
        }
        if (app == 2) // Microwave
        {
            winOrLoseText.text = "You made Toast!\nTry Again? (Press Space)";
            Instantiate(winParticles, Microwave.transform);
            ass.clip = winSFX;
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
