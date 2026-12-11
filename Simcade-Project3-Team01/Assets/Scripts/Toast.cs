using UnityEngine;

public class Toast : MonoBehaviour
{
    Rigidbody rb;
    public Vector3 force;
    public float despawnTime = 5;
    float timer;
    GameManager GM;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.AddForceAtPosition(force, Vector3.zero);
        Debug.Log($"Starting Point: {transform.position}");
        GM = GameObject.Find("GameManager").GetComponent<GameManager>();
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
            if (GM.type == GameManager.GameType.TIMED && GM.amountOfToasts == 0)
            {
                GM.GameOver = true;
                GM.GameLost = true;
            }
            Destroy(this.gameObject);
        }
    }
}
