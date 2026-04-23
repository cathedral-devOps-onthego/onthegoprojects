using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ResourceController : MonoBehaviour
{
    //Variables
    public int AmountOf;
    public string NameOfResource;
    public bool resourcesAvailable;
    public bool displayResources;
    public bool hasOil;
    public float OilAmount;
    public float detectionRange = 5f;
    void Start()
    {
        
            
        
    }
    public void Update()
    {
        if (resourcesAvailable == true)
        {
            displayResources == true;
            FindResources();
        }
        if (Input.GetKeyDown("E"))
        {
            if (IsOilInRange())
            {
                ResourceExtractor();
            }
        }
    }
    public void FindResources()
    {

        if (OilAmount >= 1)
        {
            hasOil == true;
        }
    }
    public void ResourceExtractor()
    {
       OilAmount += 100;
    }
    public bool IsOilInRange()
    {
        GameObject[] oilObjects = GameObject.FindGameObjectsWithTag("Oil");
        
        foreach (GameObject oil in oilObjects)
        {
            float distance = Vector3.Distance(transform.position, oil.transform.position);
            if (distance <= detectionRange)
            {
                return true;
            }
        }
        return false;
    }

}
