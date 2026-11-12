using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class UniversalPowerupBar : MonoBehaviour
{
    [SerializeField] private Image fillImage;

    private Coroutine activeTimer;

    private void Start()
    {
        
    }

    public void StartTimer(float duration, Color barColor)
    {
        if (activeTimer != null)
        {
            StopCoroutine(activeTimer);
        }

        activeTimer = StartCoroutine(TimerRoutine(duration, barColor));
    }

    private IEnumerator TimerRoutine(float duration, Color barColor)
    {
     

        fillImage.color = barColor;

        float timeRemaining = duration;

        while (timeRemaining > 0)
        {
            timeRemaining -= Time.deltaTime;

            fillImage.fillAmount = timeRemaining / duration;

            yield return null;
        }

        fillImage.fillAmount = 0f;


        activeTimer = null;
    }
}
