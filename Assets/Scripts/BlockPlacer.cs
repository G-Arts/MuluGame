using System.Runtime.CompilerServices;
using System.Xml.Schema;
using UnityEngine;
using UnityEngine.InputSystem;

public class BlockPlacer : MonoBehaviour
{
    [SerializeField]
    private float xMax,xMin;
    [SerializeField]
    private GameObject Block;

    [SerializeField]
    private Vector3 placePos;

    private GameObject CurrentBlock;

    private Rigidbody rb;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    private void Update()
    {
        if(Input.GetMouseButtonDown(0))
        {
            if(CurrentBlock == null)
            {
                CurrentBlock = createBlock(Block, placePos);
                return;
            }

            chainObject(CurrentBlock);
            CurrentBlock = null;
            
        }
    }

    void FixedUpdate()
    {
        if (CurrentBlock == null) return;

        Vector2 mouseScreenPos = Mouse.current.position.ReadValue();

        Vector3 screenPos = new Vector3(mouseScreenPos.x, mouseScreenPos.y, 0f);
        screenPos.z = -Camera.main.transform.position.z;

        Vector3 worldPos = Camera.main.ScreenToWorldPoint(screenPos);

        CurrentBlock.transform.position = new Vector3(minMax(worldPos.x,xMin,xMax), CurrentBlock.transform.position.y, 0f);
    }

    private GameObject createBlock(GameObject block, Vector3 pos)
    {
        GameObject temp;
        temp = Instantiate(Block, pos, block.transform.rotation);
        chainObject(temp);


        return temp;
    }

    private void chainObject(GameObject obj)
    {
        Rigidbody rb = obj.GetComponent<Rigidbody>();

        rb.useGravity = !rb.useGravity;
    }

    private float minMax (float value,float min, float max)
    {
        if (value > max) return max;
        if(value < min) return min;
        return value;
    }
}
