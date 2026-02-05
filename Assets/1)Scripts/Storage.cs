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
    //public int waterQuantityInMl;
    public Water waterPrefab;
    
    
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
        if (currentWaterQuantityInMl < 40)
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
        //currentWaterQuantityInMl = WaterQuantityInMl;
        StopCoroutine(RefillWaterStorageTimer());
        StartCoroutine(RefillWaterStorageTimer());
    }
    IEnumerator RefillWaterStorageTimer()
    {
        yield return new WaitForSeconds(1);
        currentWaterQuantityInMl= currentWaterQuantityInMl + 10;
        if (currentWaterQuantityInMl >=100)
        {   
            currentWaterQuantityInMl = WaterQuantityInMl;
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
        waterQuantityInMlTxt.color = Color.Lerp(Color.red, Color.green, lerpValue);
    }

    public void OnMouseClick()
    {
        if(isStorageSatisfied) return;
        refillTxt.gameObject.SetActive(false);
        RefillWaterStorage();

    }
}
