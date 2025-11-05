using UnityEngine;

public class Player : MonoBehaviour
{
    public float speed = 20f;
    public float HInput;
    public float VInput;
    private float range = 17;
    private Vector3 offsetX; 
    private Vector3 offsetXNegative; 

    private void Start()
    {
        offsetX = new Vector3(17f, 0f, 0f);
        offsetXNegative = new Vector3(-17f, 0f, 0f); 
    }

    private void Update()
    {
        HInput = Input.GetAxis("Horizontal");
        VInput = Input.GetAxis("Vertical");

        transform.Translate(Vector3.right * speed * Time.deltaTime * HInput);
        transform.Translate(Vector3.forward * speed * Time.deltaTime * VInput);

        if (transform.position.x >= range)
        {
            transform.position = offsetX;
        }
        else if (transform.position.x <= -range)
        {
            transform.position = offsetXNegative;




        }
    }

    
}

