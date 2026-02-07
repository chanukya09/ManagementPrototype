using System.Collections;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class Storage : MonoBehaviour, IMouseClick
{

    public int WaterQuantityInMl;
    public int currentWaterQuantityInMl;
    public int refillAmount;
    public int currentRefillAmount;
    //public int waterQuantityInMl;
    public Water waterPrefab;
    
    
    public Slider waterIndicatorSlider;
    public Image waterIndicatorImage;
    public TextMeshProUGUI waterQuantityInMlTxt;
    public TextMeshProUGUI warningTxt;
    public TextMeshProUGUI refillTxt;
    public GameObject arrow;



    public bool isStorageSatisfied = true;

    public static UnityAction<int,Vector3, Building> distributeWaterEvent;

    private void OnEnable()
    {
        distributeWaterEvent += DistributeWater;
    }
    private void OnDisable()
    {
        distributeWaterEvent -= DistributeWater;
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {   
        currentWaterQuantityInMl=WaterQuantityInMl;
        UpdateText();
    }
    public void DistributeWater(int quantityRequired,Vector3 position, Building farmland)
    {       
        if(currentWaterQuantityInMl<quantityRequired)
        {   
            StartCoroutine( ShowWarning());
            return;
        }
        currentWaterQuantityInMl -= quantityRequired;
        if (currentWaterQuantityInMl < 40 && isStorageSatisfied)
        {   
            refillTxt.gameObject.SetActive(true);
            isStorageSatisfied =false;
        }
        UpdateText();
        Water water= Instantiate(waterPrefab,this.transform.position,Quaternion.identity);
        water.targetPosition = position;
        water.currentFarmLand=farmland;
        
        arrow.transform.LookAt(new Vector3(water.targetPosition.x,arrow.transform.position.y, water.targetPosition.z), Vector3.up);
    }
   
    IEnumerator ShowWarning()
    {
        warningTxt.gameObject.SetActive(true);
        yield return new WaitForSeconds(2);
        warningTxt.gameObject.SetActive(false);
        StopCoroutine(ShowWarning());
    }

    public void RefillWaterStorage()
    {
        //refillAmount = WaterQuantityInMl - currentWaterQuantityInMl;
        //currentWaterQuantityInMl = WaterQuantityInMl;
        StopCoroutine(RefillWaterStorageTimer());
        StartCoroutine(RefillWaterStorageTimer());
    }
    IEnumerator RefillWaterStorageTimer()
    {

        if (isStorageSatisfied)
        {
            StopCoroutine(RefillWaterStorageTimer()); 
            yield break;
        }
        yield return new WaitForSeconds(1);
        currentRefillAmount = currentRefillAmount + 10;
        currentWaterQuantityInMl= currentWaterQuantityInMl+10 ;
        if (currentRefillAmount >=refillAmount)
        {
            currentRefillAmount = 0;
            //currentWaterQuantityInMl = WaterQuantityInMl;
            isStorageSatisfied =true;
            StopCoroutine(RefillWaterStorageTimer());
            yield break;
        }
        UpdateText();
        StartCoroutine(RefillWaterStorageTimer());
    }
    public void UpdateText()
    {
        var lerpValue = (float)currentWaterQuantityInMl / WaterQuantityInMl;//0-1  value 
        waterQuantityInMlTxt.text = currentWaterQuantityInMl.ToString() + "ML";
        Color lerpCol= Color.Lerp(Color.red, Color.green, lerpValue);
        waterQuantityInMlTxt.color = lerpCol;
        Debug.Log("LerpValue"+lerpValue);
        waterIndicatorSlider.value = lerpValue;
        waterIndicatorImage.color = lerpCol;
    }

    public void OnMouseClick()
    {
        if(isStorageSatisfied) return;
        refillTxt.gameObject.SetActive(false);
        RefillWaterStorage();

    }
}
