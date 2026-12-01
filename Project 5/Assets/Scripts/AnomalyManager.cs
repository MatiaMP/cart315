using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class AnomalyManager : MonoBehaviour
{
    public GameObject[] anomalies;

    public float anomalyChance = 0.5f;

    public bool anomalyActive;

    public bool forceNormal = true;

    public int correctCount = 0;

    public int winAmount = 8;

    public Transform startPoint;

    public CanvasGroup fadeCanvas;

    public TMP_Text counterText;

    public GameObject winText;

    bool isBusy = false;

    void Start()
    {
        UpdateCounter();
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

    public void CheckAnswer(bool choseLeft)
    {
        if (isBusy) return;
        
        isBusy = true;
        StartCoroutine(HandleAnswer(choseLeft));
    }

    IEnumerator HandleAnswer(bool choseLeft)
    {
        for (float t = 0; t < 1f; t += Time.deltaTime * 2f)
        {
            fadeCanvas.alpha = t;
            yield return null;
        }

        fadeCanvas.alpha = 1f;

        bool correct = (choseLeft == anomalyActive);

        if (correct)
        {
            correctCount++;
            Debug.Log("Correct! Count: " + correctCount);
        }
        else
        {
            correctCount = 0;
            forceNormal = true;
            Debug.Log("Wrong! Count reset to 0");
        }

        UpdateCounter();
        
        if (correctCount >= winAmount)
        {
            winText.SetActive(true);
            Time.timeScale = 0;
            yield return new WaitForSecondsRealtime(5f);
            Time.timeScale = 1f;
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            yield break;
        }

        TeleportPlayer();
        StartRound();

        yield return new WaitForSeconds(0.5f);

        for (float t = 1f; t > 0; t -= Time.deltaTime * 2f)
        {
            fadeCanvas.alpha = t;
            yield return null;
        }

        fadeCanvas.alpha = 0f;
        
        isBusy = false;
    }

    void UpdateCounter()
    {
        counterText.text = "Progress " + correctCount + "/" + winAmount;
    }
    void TeleportPlayer()
    {
        GameObject player = GameObject.FindWithTag("Player");
        CharacterController controller = player.GetComponent<CharacterController>();

        controller.enabled = false;
        player.transform.position = startPoint.position;
        player.transform.rotation = startPoint.rotation;
        controller.enabled = true;
    }
}
