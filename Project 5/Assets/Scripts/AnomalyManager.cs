using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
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
    
    public GameObject startPanel;
    public GameObject endPanel;
    public TMP_Text endStatsText;
    
    public float roundTime = 10f;
    float timeLeft;
    public TMP_Text timerText; 

    bool isBusy = false;
    
    int mistakes = 0; 
    float startTime; 
    bool waitingToStart = false; 
    static bool hasSeenStart = false;

    void Start()
    {
        endPanel.SetActive(false);
        UpdateCounter();
        StartRound();

        if (!hasSeenStart)
        {
            startPanel.SetActive(true);
            Time.timeScale = 0f;
            waitingToStart = true;
        }
        else
        {
            startPanel.SetActive(false);
            startTime = Time.time;
        }
        
    }

    void Update()
    {
        if (waitingToStart && Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            waitingToStart = false;
            hasSeenStart = true;
            startPanel.SetActive(false);
            Time.timeScale = 1f;
            startTime = Time.time;
        }

        if (!waitingToStart && !isBusy)
        {
            timeLeft -= Time.deltaTime;

            if (timerText != null)
                timerText.text = Mathf.CeilToInt(Mathf.Max(timeLeft, 0)).ToString();

            if (timeLeft <= 0f)
            {
                CheckAnswer(!anomalyActive);
            }
        }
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
        
        timeLeft = roundTime;
    }

    public void CheckAnswer(bool choseLeft)
    {
        if (isBusy || waitingToStart) return;
        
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
            mistakes++;
            forceNormal = true;
            Debug.Log("Wrong! Count reset to 0");
        }

        UpdateCounter();
        
        if (correctCount >= winAmount)
        {
            float elapsed = Time.time - startTime;
            int minutes = (int)(elapsed / 60f);
            int seconds = (int)(elapsed % 60f);
            
            endStatsText.text = "Time: " + minutes + ":" + seconds.ToString("00") 
                                + "\nMistakes: " + mistakes;
            
            endPanel.SetActive(true); 
            Time.timeScale = 0f; 
            
            while (!Keyboard.current.spaceKey.wasPressedThisFrame)
            {
                yield return null;
            }
            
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
        counterText.text = "Progress " + correctCount + "/" + winAmount
                           + "     Mistakes: " + mistakes;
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
