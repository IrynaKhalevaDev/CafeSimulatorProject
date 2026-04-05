using UnityEngine;

public class MoneySystem : MonoBehaviour
{
    public static MoneySystem Instance;

    public int money = 0;

    void Awake()
    {
        Instance = this;
    }

    public void AddMoney(int amount)
    {
        money += amount;
        Debug.Log("Money: " + money);
    }
}
