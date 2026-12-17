using UnityEngine;
using UnityEngine.Events;


public class Resource : MonoBehaviour
{
    [Tooltip("The name of the resource")]
    public string resourceName;
    [Tooltip("The amount of the resource")]
    [SerializeField] private int amount;
    public UnityEvent onResourceChanged;

    void Start()
    {
        // update text and set start amount
        onResourceChanged?.Invoke();
        amount = 0;
    }
    public void SetAmount(int amount)
    {
        this.amount = amount;
        onResourceChanged?.Invoke();
    }

    public void AddAmount(int amount)
    {
        this.amount += amount;
        onResourceChanged?.Invoke();
    }

    public void RemoveAmount(int amount)
    {
        this.amount -= amount;
        onResourceChanged?.Invoke();
    }

    public int GetAmount()
    {
        return amount;
    }

    public void ResetAmount()
    {
        amount = 0;
        onResourceChanged?.Invoke();
    }

    void OnResourceChanged()
    {
        onResourceChanged?.Invoke();
    }

}