using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ExtractionPoint : MonoBehaviour
{
    [SerializeField] private GameObject firstTimeScreen;
    [SerializeField] private SteeringController drone;
    [SerializeField] private float droneStartDelay = 1;

    private static bool firstTime = false;

    void Start()
    {
        if(firstTime == false)
        {
            FirstTimeScreen();   
        }
        StartCoroutine(EnableDroneCrt());
    }

    void FirstTimeScreen()
    {
        Time.timeScale = 0;
        firstTime = true;
        firstTimeScreen.SetActive(true);
    }

    public void Begin()
    {
        Time.timeScale = 1;
        firstTimeScreen.SetActive(false);
    }

    public void Restart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    IEnumerator EnableDroneCrt()
    {
        drone.CanMove = false;
        yield return new WaitForSeconds(droneStartDelay);
        drone.CanMove = true;
    }

}
