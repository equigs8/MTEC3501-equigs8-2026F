using UnityEngine;


public class FarmHouseAnimation : MonoBehaviour
{
    public GameObject windmill;
    public int rotationSpeed;
    void Start()
    {
        
    }

    void Update()
    {
        windmill.transform.Rotate(0, 0, rotationSpeed * Time.deltaTime);
    }
}