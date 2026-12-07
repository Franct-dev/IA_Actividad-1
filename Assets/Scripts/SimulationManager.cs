using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SimulationManager : MonoBehaviour
{
    [SerializeField]
    private GameObject configurationScreen;
    [Header("DRONE CONFIG")]
    [SerializeField] private SteeringController drone;
    [SerializeField] private GameObject[] extractionPoints;
    [SerializeField] private Transform[] startPositions;
    [Header("OBSTACLES CONFIG")]
    [SerializeField] private GameObject[] staticObstacles;
    [SerializeField] private Toggle[] staticObstToggles;
    [SerializeField] private GameObject[] movingObstacles;
    [SerializeField] private Toggle[] movingObstToggles;

    private Arrive droneArriveBehavior;

    private void Start()
    {
        configurationScreen.SetActive(true);
        drone.CanMove = false;
        droneArriveBehavior = drone.GetComponent<Arrive>();
        SetupToggles();
    }

    public void BeginSimulation()
    {
        configurationScreen.SetActive(false);
        drone.CanMove = true;
    }

    public void RestartSimulation()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void ChangeExtractionPoint(int id)
    {
        for (int i = 0; i < extractionPoints.Length; i++)
        {
            extractionPoints[i].SetActive(i == id);
        }
        droneArriveBehavior.Target = extractionPoints[id].transform;
    }

    public void ChangeDronStartingPosition(int id)
    {
        drone.transform.position = startPositions[id].position;
    }

    void SetupToggles()
    {
        foreach (Toggle toggle in staticObstToggles)
        {
            toggle.onValueChanged.AddListener((bool value)=> EnableStaticObstacle(toggle, value));
        }
        foreach (Toggle toggle in movingObstToggles)
        {
            toggle.onValueChanged.AddListener((bool value) => EnableMovingObstacle(toggle, value));
        }
    }

    public void EnableStaticObstacle(Toggle toggle, bool value)
    {
        staticObstacles[toggle.transform.GetSiblingIndex()].SetActive(value);
    }

    public void EnableMovingObstacle(Toggle toggle, bool value)
    {
        movingObstacles[toggle.transform.GetSiblingIndex()].SetActive(value);
    }
}
