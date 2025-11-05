using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    [SerializeField] private GameObject[] animalPrefabs;

    private int index = 0;
    private float xRange = 17;
    private float zRange = 20;

    private float RandomX;
    private float RandomZ;





    private enum RotationDirection
    {
        Down,
        Left,
        Right
    }

    private void Start()
    {
        InvokeRepeating("SpawnRandomAnimal", 1f, 1f);
    }


    private void Update()
    {



    }

    private void SpawnRandomAnimal()
    {
        RandomX = Random.Range(-xRange, xRange);
        
        RandomZ = Random.Range(0, zRange);

        Quaternion spawnRot = animalPrefabs[index].transform.rotation;
        Vector3 spawnPos = Vector3.zero;



        index = Random.Range(0, animalPrefabs.Length);

        RotationDirection side = (RotationDirection)Random.Range(0, 3);

        switch (side)
        {
            case RotationDirection.Left:
                spawnPos = new Vector3(-xRange, 0, RandomZ);
                spawnRot = Quaternion.Euler(0, 90, 0);
                break;
            case RotationDirection.Right:
                spawnPos = new Vector3(xRange, 0, RandomZ);
                spawnRot = Quaternion.Euler(0, -90, 0);
                break;
            case RotationDirection.Down:
                spawnPos = new Vector3(RandomX, 0, zRange);
                spawnRot = Quaternion.Euler(0, 180, 0);
                break;


        }


        Instantiate(animalPrefabs[index], spawnPos, spawnRot);
    }
}