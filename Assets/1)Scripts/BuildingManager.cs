using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UIElements;

public class BuildingManager : MonoBehaviour
{
    public List<Building> farmList= new List<Building>();
    //public Dictionary<int ,FarmLand> farmDict= new Dictionary<int, FarmLand>();

    public static UnityAction waterRequiredEvent;

    private void OnEnable()
    {
        waterRequiredEvent += OnWaterRequired;
    }

    private void OnDisable()
    {
        waterRequiredEvent -= OnWaterRequired;
    }
    void OnWaterRequired()
    {
        int randomfarm=Random.Range(0, farmList.Count);
        /*int randomNoOfFarms=Random.Range(1, farmList.Count);
        for (int i = 0; i < randomNoOfFarms; i++)
        {

        }*/
        farmList[randomfarm].WaterRequired();
    }
}
