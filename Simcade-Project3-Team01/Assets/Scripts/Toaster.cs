using NUnit.Framework;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Toaster : MonoBehaviour
{
    GameManager GM;
    private void Start()
    {
        GM = GameObject.Find("GameManager").GetComponent<GameManager>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Bread")
        {
            // Win the Game!!!
            GM.GameOver = true;
            GM.GameLost = false;
            Destroy(other.gameObject);
        }
        
    }
    
}
