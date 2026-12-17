using UnityEngine;


public class Field : MonoBehaviour
{
    public float growthTime;
    public float currentGrowthTime;
    public bool isGrown;

    void Start()
    {
        currentGrowthTime = growthTime;
    }
    void Update()
    {
        if (currentGrowthTime <= 0)
        {
            currentGrowthTime = growthTime;
            isGrown = true;
        }
        if (!isGrown)
        {
            currentGrowthTime -= Time.deltaTime;
        }
    }
}