using System;
using UnityEngine;

public class PlayerInventoryService : MonoBehaviour
{
    [SerializeField] private InventoryViewService greenGrassView;
    [SerializeField] private InventoryViewService blueGrassView;
    [Space]
    [SerializeField] private int maxGreenGrassCapacity = 150;
    [SerializeField] private int maxBlueGrassCapacity = 150;

    public int GreenGrassAmount { get; private set; }
    public int BlueGrassAmount { get; private set; }

    public event Action<int, int> OnGreenInventoryChanged;
    public event Action<int, int> OnBlueInventoryChanged;

    private void Start()
    {
        SetGreenGrassCapacity(maxGreenGrassCapacity);
        SetBlueGrassCapacity(maxBlueGrassCapacity);
    }

    public bool AddGrass(Grass.GrassType type, int amount = 1)
    {
        switch (type)
        {
            case Grass.GrassType.GreenGrass:
                if (GreenGrassAmount >= maxGreenGrassCapacity) return false;
                GreenGrassAmount = Mathf.Min(GreenGrassAmount + amount, maxGreenGrassCapacity);
                greenGrassView.UpdateView(GreenGrassAmount);
                OnGreenInventoryChanged?.Invoke(GreenGrassAmount, maxGreenGrassCapacity);
                return true;

            case Grass.GrassType.BlueGrass:
                if (BlueGrassAmount >= maxBlueGrassCapacity) return false;
                BlueGrassAmount = Mathf.Min(BlueGrassAmount + amount, maxBlueGrassCapacity);
                blueGrassView.UpdateView(BlueGrassAmount);
                OnBlueInventoryChanged?.Invoke(BlueGrassAmount, maxBlueGrassCapacity);
                return true;
        }
        return false;
    }

    public void RemoveGrass(Grass.GrassType type, int amount)
    {
        switch (type)
        {
            case Grass.GrassType.GreenGrass:
                GreenGrassAmount = Mathf.Max(0, GreenGrassAmount - amount);
                greenGrassView.UpdateView(GreenGrassAmount);
                OnGreenInventoryChanged?.Invoke(GreenGrassAmount, maxGreenGrassCapacity);
                break;
            case Grass.GrassType.BlueGrass:
                BlueGrassAmount = Mathf.Max(0, BlueGrassAmount - amount);
                blueGrassView.UpdateView(BlueGrassAmount);
                OnBlueInventoryChanged?.Invoke(BlueGrassAmount, maxBlueGrassCapacity);
                break;
        }
    }

    public InventoryViewService GetView(Grass.GrassType type)
    {
        return type == Grass.GrassType.GreenGrass ? greenGrassView : blueGrassView;
    }

    public void SetGreenGrassCapacity(int newCapacity)
    {
        maxGreenGrassCapacity = newCapacity;
        greenGrassView.SetCapacity(newCapacity);
        GreenGrassAmount = Mathf.Min(GreenGrassAmount, maxGreenGrassCapacity);
        greenGrassView.UpdateView(GreenGrassAmount);
        OnGreenInventoryChanged?.Invoke(GreenGrassAmount, maxGreenGrassCapacity);
    }
    
    public void SetBlueGrassCapacity(int newCapacity)
    {
        maxBlueGrassCapacity = newCapacity;
        blueGrassView.SetCapacity(newCapacity);
        BlueGrassAmount = Mathf.Min(BlueGrassAmount, maxBlueGrassCapacity);
        blueGrassView.UpdateView(BlueGrassAmount);
        OnBlueInventoryChanged?.Invoke(BlueGrassAmount, maxBlueGrassCapacity);
    }
}