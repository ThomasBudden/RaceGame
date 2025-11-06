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
    public bool check1Check;
    public bool check2Check;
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
        /*if (Keyboard.current.aKey.isPressed != true && rb.angularVelocity > 0)
        {
            rb.AddTorque((-rb.angularVelocity) / 10);
        }
        if (Keyboard.current.dKey.isPressed != true && rb.angularVelocity < 0)
        {
            rb.AddTorque((rb.angularVelocity) / 10);
        }*/
        Debug.Log(rb.angularVelocity);
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == ("FinishLine") && check1Check == true && check2Check == true)
        {
            EventManagerScript.current.onFinishLap();
        }
        if (collision.gameObject.tag == ("Check1"))
        {
            EventManagerScript.current.onCheck1();
            check1Check = true;
        }
        if (collision.gameObject.tag == ("Check2"))
        {
            EventManagerScript.current.onCheck2();
            check2Check = true;
        }
    }
    private void OnFinishLap()
    {
        check1Check = false;
        check2Check = false;
    }
}
