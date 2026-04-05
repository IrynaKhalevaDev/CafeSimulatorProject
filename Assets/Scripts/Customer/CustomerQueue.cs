using System.Collections.Generic;
using UnityEngine;

public class CustomerQueue : MonoBehaviour
{
    public static CustomerQueue Instance;

    public Transform[] queuePoints;
    public Transform exitPoint;    
    public Transform benchPoint;   

    private List<CustomerAI> customers = new List<CustomerAI>();

    void Awake()
    {
        Instance = this;
    }

    public void AddCustomer(CustomerAI customer)
    {
        customers.Add(customer);
        UpdateQueue();
    }

    public void CustomerServed()
    {
        if (customers.Count > 0)
        {
            customers.RemoveAt(0);
            UpdateQueue();
        }
    }

    void UpdateQueue()
    {
        for (int i = 0; i < customers.Count; i++)
        {
            customers[i].queuePoints = queuePoints;
            customers[i].exitPoint = exitPoint;
            customers[i].benchPoint = benchPoint;
            customers[i].SetQueueIndex(i);
        }
    }
}
