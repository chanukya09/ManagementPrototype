using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Building : MonoBehaviour,IMouseClick
{
    public int waterTakenQuantity;
    public bool isWatered = false;
    public TextMeshProUGUI text;
    public Slider waterIndicatorSlider;
    public Image waterIndicatorImage;

    public float timer;
    public float curretTimer;

    public float WaterUsageTimer;
    public float currentWaterUsageTimer;

    private void Start()
    {
        text.text=waterTakenQuantity.ToString()+"ML";
        //waterIndicatorImage.color=Color.green;
        curretTimer = timer;
        WaterUsageTimer = waterTakenQuantity / 2;
        currentWaterUsageTimer = WaterUsageTimer;
        IsWatered();
    }
    void IMouseClick.OnMouseClick()
    {
        if (isWatered) return;
        Storage.distributeWaterEvent?.Invoke(waterTakenQuantity,this.transform.position,this);
    }
   
    public void WaterRequired()
    {
        StopCoroutine(WaterUsageTimerStart());
        text.gameObject.SetActive(true);
        waterIndicatorImage.color=Color.red;
        isWatered = false;
        StartCoroutine(TimerCheck());
    }
    public void IsWatered()
    {
        StopCoroutine(TimerCheck());
        StopCoroutine(TimerStart());
        StopCoroutine(WaterUsageTimerStart());
        isWatered = true;
        text.gameObject.SetActive(false);
        waterIndicatorImage.color = Color.green;
        curretTimer = timer;
        waterIndicatorSlider.value=curretTimer;
        currentWaterUsageTimer = WaterUsageTimer;
        StartCoroutine(WaterUsageTimerStart());
    }
    IEnumerator TimerCheck()
    {
        yield return new WaitForSeconds(timer);
        StartCoroutine(TimerStart());
    }

    IEnumerator TimerStart()
    {   
        yield return new WaitForSeconds(1);
        if (isWatered)
        {
            Debug.Log("StopCoroutine " + curretTimer);
            StopCoroutine(TimerStart());
            yield break;
        }
        curretTimer--;

        waterIndicatorSlider.value = curretTimer /timer;
        if (curretTimer <= 0) {
            Debug.Log("Game Over");
            GameManager.GameOverEvent?.Invoke();
        }
        Debug.Log("StartCoroutine " + curretTimer);
        StartCoroutine(TimerStart());
    }
    IEnumerator WaterUsageTimerStart()
    {
        yield return new WaitForSeconds(1);
        currentWaterUsageTimer--;
        if (currentWaterUsageTimer <= 0)
        {
            WaterRequired();
            yield break;
        }
        StartCoroutine(WaterUsageTimerStart());
    }
}

public interface IMouseClick
{
    public void OnMouseClick();
}