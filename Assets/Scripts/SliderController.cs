using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class SliderController : MonoBehaviour
{
    public Slider slider;
    private int sliderValue = 5;
   
    void Start()
    {
        slider.value = sliderValue;
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Obstacle"))
        {
            sliderValue--;
            slider.value = sliderValue;
            Debug.Log("Obstacle");

        }
    }
}
