using UnityEngine;
using UnityEngine.UI;

public class EatingBarUI : MonoBehaviour
{
    [SerializeField] private Image barImage;
    [SerializeField] private Animal animal;

    private void Start()
    {
        barImage.fillAmount = 0f;

        if (animal != null)
        {
            // Optional: reset the bar if animal is new
            animal.OnAnimalHit += HandleAnimalHit;
        }
    }

    private void OnDestroy()
    {
        if (animal != null)
        {
            animal.OnAnimalHit -= HandleAnimalHit;
        }
    }

    private void HandleAnimalHit(int hits, int max)
    {
        barImage.fillAmount = (float)hits / max;
    }





}
