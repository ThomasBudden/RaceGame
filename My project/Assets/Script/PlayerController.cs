using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    private GameObject player;
    private Rigidbody2D rb;
    Vector3 relativeVelocity;
    public float speed;
    public float turnSpeed;
    public float drag;
    public float breaking;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player = this.gameObject;
        rb = this.gameObject.GetComponent<Rigidbody2D>();
        EventManagerScript.current.FinishLap += OnFinishLap;
    }

    // Update is called once per frame
    void Update()
    {
        relativeVelocity = Quaternion.Inverse(transform.rotation) * rb.linearVelocity;
        if (Keyboard.current.wKey.isPressed)
        {
            rb.AddRelativeForceY(speed * Time.deltaTime);
        }
        if (Keyboard.current.aKey.isPressed)
        {
            rb.AddTorque(turnSpeed * Time.deltaTime);
        }
        if (Keyboard.current.dKey.isPressed)
        {
            rb.AddTorque((-turnSpeed) * Time.deltaTime);
        }


        if (Keyboard.current.wKey.isPressed == false)
        {
            rb.AddForce((-(rb.linearVelocity)/ 100)* Time.deltaTime);
        }
        if (Keyboard.current.aKey.isPressed != true && rb.angularVelocity > 0)
        {
            rb.AddTorque((-rb.angularVelocity) / 10);
        }
        if (Keyboard.current.dKey.isPressed != true && rb.angularVelocity < 0)
        {
            rb.AddTorque((rb.angularVelocity) / 10);
        }
        Debug.Log(rb.angularVelocity);
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("FinishLine"))
        {
            EventManagerScript.current.onFinishLap();
        }
    }
    private void OnFinishLap()
    {

    }
}
