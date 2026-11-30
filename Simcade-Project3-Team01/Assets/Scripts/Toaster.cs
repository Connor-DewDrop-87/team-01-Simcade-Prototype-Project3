using Unity.VisualScripting;
using UnityEngine;

public class Toaster : MonoBehaviour
{
   
        
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Bread")
        {
            Debug.Log("You Won!!!");
            Destroy(other.gameObject);
        }
        
    }
}
