using UnityEngine;

public class SpawnObject : MonoBehaviour
{
    [SerializeField] private GameObject food;
    [SerializeField] private Transform spawnPoint;

    //private GameObject spawnedfood;
    void Start()
    {

    }

    
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            Instantiate(food, spawnPoint.position, food.transform.rotation);
        }

        

    }


    
}