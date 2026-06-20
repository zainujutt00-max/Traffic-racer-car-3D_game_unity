using UnityEngine;
using UnityEngine.SceneManagement;

public class CarSelection : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    
   [SerializeField] GameObject[] cars;
   int currentCarIndex = 0;
   
    void Start()
    {
        Time.timeScale=1f;
        ShowCar(currentCarIndex);
    }

    public void NextCar()
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayButtonClick();
        }

        currentCarIndex++;
        if(currentCarIndex>cars.Length-1)
        {
                currentCarIndex=0;

        }
        ShowCar(currentCarIndex);
    }

        public void PreviousCar()
        {
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.PlayButtonClick();
            }

                    currentCarIndex--;
                    if(currentCarIndex<0)
        {
             currentCarIndex=cars.Length-1;
              ShowCar(currentCarIndex);

        }

        }


void ShowCar(int index)
{
for (int i=0; i<cars.Length; i++)
        {

            cars[i].SetActive(i==currentCarIndex);
        }

}


public void SelectCar()
{
   if (AudioManager.Instance != null)
   {
       AudioManager.Instance.PlayButtonClick();
   }
   PlayerPrefs.SetInt("CarIndexValue", currentCarIndex);
}

}




