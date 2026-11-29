using UnityEngine;

public class AnomalyManager : MonoBehaviour
{
    public GameObject[] anomalies;

    public float anomalyChance = 0.5f;

    public bool anomalyActive;

    public bool forceNormal = true;

    void Start()
    {
        StartRound();
    }

    public void StartRound()
    {
        for (int i = 0; i < anomalies.Length; i++)
        {
            anomalies[i].SetActive(false);
        }

        if (forceNormal)
        {
            anomalyActive = false;
            forceNormal = false;
        }

        else
        {
            anomalyActive = Random.value < anomalyChance;
        }

        if (anomalyActive)
        {
            int pick = Random.Range(0, anomalies.Length);
            anomalies[pick].SetActive(true);
        }
    }


}
