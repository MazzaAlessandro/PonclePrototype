using UnityEngine;
using TMPro;
public class PointsSystem : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI pointsText;
    [SerializeField] private TextMeshProUGUI multiplierText;
    private int currentPointsTemp = 0;
    private int currentPointsMax = 0;
    private int maxPossiblePoints = 999999999;
    private float multiplier = 1f;
    [SerializeField] private int constantIncrease = 1;
    [SerializeField] private int proportionalIncrease = 5;
    [SerializeField] private float multiplierIncrease = 0.5f;


    public static PointsSystem instance { get; private set;  }

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);
    }
    // Update is called once per frame
    void Update()
    {
        if(currentPointsTemp < currentPointsMax)
        {
            int difference = currentPointsMax - currentPointsTemp;
            int stepIncrease = Mathf.Max(1, Mathf.Abs(difference / proportionalIncrease) + constantIncrease);

            currentPointsTemp = Mathf.Min(currentPointsTemp + stepIncrease, currentPointsMax);
            pointsText.text = currentPointsTemp.ToString();
        }
    }

    public void IncreaseMultiplier()
    {
        multiplier += multiplierIncrease;
        multiplierText.text = "x" + multiplier;
    }

    public void ResetMultiplier()
    {
        multiplier = 1f;
        multiplierText.text = "";
    }

    public void AddPoints(int points)
    {
        currentPointsMax +=  (int) Mathf.Abs(points * multiplier);
        if(currentPointsMax > maxPossiblePoints)
        {
            currentPointsMax = maxPossiblePoints;
        }
    }
}
