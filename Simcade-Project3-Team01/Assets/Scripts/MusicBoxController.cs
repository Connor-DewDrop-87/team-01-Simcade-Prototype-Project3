using UnityEngine;

public class MusicBoxController : MonoBehaviour
{
    // References to the music GameObjects
    public GameObject inGameMusic;
    public GameObject winMusic;

    // Reference to the Toaster script
    public GameManager musicControl;

    void Start()
    {
        // Ensure that the in-game music starts playing at the beginning
        inGameMusic.SetActive(true);
        musicControl = GameObject.Find("GameManager").GetComponent<GameManager>();
    }
    void FixedUpdate()
    {
        // Check if the game is over and play the appropriate win music
        if (musicControl.GameOver == true && musicControl.GameLost == false)
        {
            // Stop In-Game Music
            inGameMusic.SetActive(false);

            // Play Win Music
            winMusic.SetActive(true);
        }
        // Check if the game is lost and stop the in-game music
        else if (musicControl.GameOver == true && musicControl.GameLost == true)
        {
            // Stop In-Game Music
            inGameMusic.SetActive(false);
        }
    }
}