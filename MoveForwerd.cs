using UnityEngine;

public class MoveForwerd : MonoBehaviour
{
    [SerializeField] private float speed = 5f;


    private void Update()
    {
        transform.Translate(Vector3.forward * speed * Time.deltaTime);
    }
}

