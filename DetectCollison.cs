using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DetectCollison : MonoBehaviour
{
    //public static DetectCollison Instance {get; private set; }

    //public static event EventHandler OnPlayerCollided;
    //public static EventHandler OnEnemyCollided;
    [SerializeField] private bool isPlayer;  

    //private void Awake()
    //{
    //    Instance = this;
    //}
    void OnTriggerEnter(Collider other)
    {
        
        if (isPlayer && other.gameObject.TryGetComponent<Animal>(out var animal))
        {
            //OnPlayerCollided?.Invoke(this, EventArgs.Empty);
            GameManager.Instance.PlayerHit();
            Destroy(animal.gameObject); 


        }

        
        else if (!isPlayer && other.gameObject.TryGetComponent<Animal>(out var hitAnimal))
        {
            //if(GameManager.Instance.GetAnimalHealth() > 1)
            //{
            //    GameManager.Instance.AnimalEated();
            //}
            //else
            //{
            //    GameManager.Instance.AddScore(1);
            //    Debug.Log("Hit an animal!");
            //    Destroy(hitAnimal.gameObject); // destroy the animal
            //    Destroy(gameObject);
            //}

            hitAnimal.TakeHit();
            Destroy(gameObject);


        }
    }

}
