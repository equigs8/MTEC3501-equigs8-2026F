using System;
using System.Collections.Generic;
using UnityEngine;

public class Farm : MonoBehaviour
{
    public List<Field> fields = new List<Field>();
    public Resource foodResource;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GetFoodResource();
    }

    // Update is called once per frame
    void Update()
    {
        if (fields.Count > 0){
            foreach (Field field in fields)
            {
                if (field.isGrown)
                {
                    if (foodResource == null)
                    {
                        GetFoodResource();
                    }
                    foodResource.AddAmount(1);
                    field.isGrown = false;
                }
            }
        }
    }

    void GetFoodResource()
    {
        Resource[] resources = FindObjectsByType<Resource>();
        Debug.Log(resources.Length);
        foreach (Resource resource in resources)
        {
            Debug.Log(resource.resourceName);
            if (resource.resourceName == "Food")
            {
                foodResource = resource;
            }
        }
    }

    internal void AddField(Field newField)
    {
        fields.Add(newField);
    }

    internal void RemoveField(Field field)
    {
        fields.Remove(field);
    }
}
