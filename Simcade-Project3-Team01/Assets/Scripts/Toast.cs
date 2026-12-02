using UnityEngine;

public class Toast : MonoBehaviour
{
    Rigidbody rb;
    public Vector3 force;
    public float despawnTime = 5;
    float timer;
    Toaster toasterReference;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.AddForceAtPosition(force, Vector3.zero);
        Debug.Log($"Starting Point: {transform.position}");
        toasterReference = GameObject.Find("Toaster").GetComponent<Toaster>();
    }

    // Update is called once per frame
    void Update()
    {
        if (timer<despawnTime)
        {
            timer += Time.deltaTime;
        }
        else
        {
            if (toasterReference.type == Toaster.GameType.LIMIT && toasterReference.amountOfToasts == 0)
            {
                toasterReference.GameOver = true;
                toasterReference.GameLost = true;
            }
            Destroy(this.gameObject);
        }
    }
}
