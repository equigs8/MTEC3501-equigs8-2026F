using UnityEngine;
using TMPro;
public class ResourceAmountText : MonoBehaviour
{

    private Resource resource;
    private TextMeshProUGUI textField;

    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        resource = GetComponentInParent<Resource>();
        textField = GetComponent<TextMeshProUGUI>();
    }
    void OnEnable()
    {
        resource.onResourceChanged.AddListener(UpdateText);
    }
    void OnDisable()
    {
        resource.onResourceChanged.RemoveListener(UpdateText);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void UpdateText()
    {
        textField.text = resource.GetAmount().ToString();
    }
}
