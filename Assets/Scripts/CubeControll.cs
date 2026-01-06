using UnityEngine;
using UnityEngine.InputSystem;


public class CubeControll : MonoBehaviour
{

    private Rigidbody rb;
    private Vector3 firstPos;
    private bool cld = false;
    private bool fnsh = false;

    void Start()
    {
        rb = GetComponent<Rigidbody>();

        rb.useGravity = false;
        rb.freezeRotation = true;
    }

    void FixedUpdate()
    {
        if ((Mouse.current == null) | fnsh) return;

        Vector2 mouseScreenPos = Mouse.current.position.ReadValue();

        Vector3 screenPos = new Vector3(mouseScreenPos.x, mouseScreenPos.y, 0f);
        screenPos.z = -Camera.main.transform.position.z;

        Vector3 worldPos = Camera.main.ScreenToWorldPoint(screenPos);

        firstPos = transform.position;


        transform.position = new Vector3(worldPos.x, worldPos.y, 0f);


        if (cld)
        {
            transform.position = new Vector3(firstPos.x, firstPos.y, 0f);
            cld = false;
          
        }

        if(Input.GetMouseButtonDown(0))
        {
            fnsh = true;
            rb.useGravity = true;
            rb.freezeRotation = false;
        }




    }

    void OnCollisionEnter(Collision other)
    {
        cld = true;
    }
}

