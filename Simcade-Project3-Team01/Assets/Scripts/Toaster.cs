using NUnit.Framework;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;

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
    void Start()
    {
        gameText = GameObject.Find("GameType").GetComponent<TextMeshProUGUI>();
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
            if (GameLost == true)
            {
                Debug.Log("You lost the Game!!!");
            }
            else
            {
                Debug.Log("You Won the Game!!!");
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
