using UnityEngine;
using TMPro;

public class Timer : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI _timerText;
    float _elapsedTime;
    public bool _isRunning = true;

    void Update()
    {
        if (!_isRunning) return;

        _elapsedTime += Time.deltaTime;
        UpdateTimerDisplay();
    }

    void UpdateTimerDisplay()
    {
        int minutes = Mathf.FloorToInt(_elapsedTime / 60f);
        int seconds = Mathf.FloorToInt(_elapsedTime % 60f);
        _timerText.text = string.Format("{0:00}:{1:00}", minutes, seconds);
    }

    // Voit kutsua tätä esim. pelaajan kuollessa (OnDeath), jolloin kello pysähtyy
    public void StopTimer()
    {
        _isRunning = false;
    }
}
