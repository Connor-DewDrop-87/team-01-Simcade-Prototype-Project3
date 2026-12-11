using NUnit.Framework;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class KitchenAppliance : MonoBehaviour
{
    GameManager GM;
    public enum appliance
    {
        TOASTER,
        BLENDER,
        MICROWAVE
    }
    public appliance type;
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
            // Set the "Appliance Index" to whatever the Appliance is
            // The Index Starts at 0, with 0 being the Toaster
            GM.applianceIndex = (int)type;
            Destroy(other.gameObject);
        }
        
    }
    
}
