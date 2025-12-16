using System;
using UnityEngine;

public class MoneyService : MonoBehaviour
{
    [SerializeField] private int initialGreenMoney = 0;
    [SerializeField] private int initialBlueMoney = 0;

    public int GreenMoney { get; private set; }
    public int BlueMoney { get; private set; }

    public event Action<int> OnGreenMoneyChanged;
    public event Action<int> OnBlueMoneyChanged;

    private void Awake()
    {
        GreenMoney = initialGreenMoney;
        BlueMoney = initialBlueMoney;
    }

    private void Start()
    {
        OnGreenMoneyChanged?.Invoke(GreenMoney);
        OnBlueMoneyChanged?.Invoke(BlueMoney);
    }

    public int GetMoneyAmount(Grass.GrassType type)
    {
        return type == Grass.GrassType.GreenGrass ? GreenMoney : BlueMoney;
    }

    public void AddMoney(Grass.GrassType type, int amount)
    {
        switch (type)
        {
            case Grass.GrassType.GreenGrass:
                GreenMoney += amount;
                OnGreenMoneyChanged?.Invoke(GreenMoney);
                break;
            case Grass.GrassType.BlueGrass:
                BlueMoney += amount;
                OnBlueMoneyChanged?.Invoke(BlueMoney);
                break;
        }
    }

    public bool TrySpendMoney(Grass.GrassType type, int amount)
    {
        switch (type)
        {
            case Grass.GrassType.GreenGrass:
                if (GreenMoney >= amount)
                {
                    GreenMoney -= amount;
                    OnGreenMoneyChanged?.Invoke(GreenMoney);
                    return true;
                }
                break;
            case Grass.GrassType.BlueGrass:
                if (BlueMoney >= amount)
                {
                    BlueMoney -= amount;
                    OnBlueMoneyChanged?.Invoke(BlueMoney);
                    return true;
                }
                break;
        }
        return false;
    }
}