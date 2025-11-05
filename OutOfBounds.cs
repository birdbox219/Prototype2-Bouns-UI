using UnityEngine;

public class OutOfBounds : MonoBehaviour
{
    
    [SerializeField] private float outOfpunds;

    private float range = 25;
    private void Update()
    {
        if (outOfpunds > 0)
        {
            if (transform.position.z >= outOfpunds)
            {
                Destroy(gameObject);
            }
        }

        else if (transform.position.x >= range)
        {
            Destroy(gameObject);
        }
        else if (transform.position.x <= -range)
        {
            Destroy(gameObject);




        }



        else
        {
            if (transform.position.z <= outOfpunds)
            {
                Destroy(gameObject);
            }
        }


    }
}