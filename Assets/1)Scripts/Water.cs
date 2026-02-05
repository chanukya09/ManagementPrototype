using TMPro;
using UnityEngine;

public class Water : MonoBehaviour
{
    public Vector3 targetPosition;
    public float speed=3f;
    public Building currentFarmLand;
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    // Update is called once per frame
    public Vector3 GetDirectionNormalized()=> (targetPosition - transform.position).normalized; 
    
    void Update()
    {
        transform.Translate(GetDirectionNormalized() * Time.deltaTime*speed);
        if(Vector3.Distance(transform.position, targetPosition) < 0.1f)
        {   
            Debug.Log("DistanceLeft"+Vector3.Distance(targetPosition, transform.position));
            currentFarmLand.IsWatered();
            Destroy(gameObject);
            //Storage.onWaterReachedEvent?.Invoke();
        }
    }
}
