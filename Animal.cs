using System;
using UnityEngine;

public class Animal : MonoBehaviour
{
    public event Action<int, int> OnAnimalHit;

    [SerializeField] private int maxHealth = 3;
    private int currentHits = 0;

    public void TakeHit()
    {
        currentHits++;
        OnAnimalHit?.Invoke(currentHits, maxHealth); // notify UI

        if (currentHits >= maxHealth)
        {
            GameManager.Instance.AddScore(1);
            Destroy(gameObject);
        }
    }
}
