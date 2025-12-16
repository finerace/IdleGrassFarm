using System;
using UnityEngine;
using TMPro;

public class InventoryUpgradeService : MonoBehaviour
{
    [SerializeField] private MoneyService moneyService;
    [Space]
    [SerializeField] private TMP_Text priceText;
    [SerializeField] private TMP_Text levelText;
    [SerializeField] private ParticleSystem upgradeParticles;
    [Space]
    [SerializeField] private Grass.GrassType currencyType;
    [SerializeField] private int basePrice = 200;
    [SerializeField] private float priceMultiplier = 1.3f;
    [SerializeField] private int capacityIncrement = 50;
    [SerializeField] private float purchaseCooldown = 0.5f;

    public int CurrentPrice => currentPrice;
    public Grass.GrassType CurrencyType => currencyType;
    public event Action OnUpgrade;

    private PlayerInventoryService connectedInventory;
    private int currentLevel = 1;
    private int currentPrice;
    private float nextPurchaseTime;
    private bool isPlayerInZone;
    private int currentCapacityGreen;
    private int currentCapacityBlue;

    private void Awake()
    {
        UpdatePrice();
        currentCapacityGreen = 150; 
        currentCapacityBlue = 150;
    }

    private void Start()
    {
        UpdateUI();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent(out PlayerInventoryService inv))
        {
            connectedInventory = inv;
            isPlayerInZone = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.GetComponent<PlayerInventoryService>())
        {
            connectedInventory = null;
            isPlayerInZone = false;
        }
    }

    private void Update()
    {
        if (isPlayerInZone && connectedInventory != null && Time.time >= nextPurchaseTime)
        {
            TryBuyUpgrade();
        }
    }

    private void TryBuyUpgrade()
    {
        if (moneyService.TrySpendMoney(currencyType, currentPrice))
        {
            PerformUpgrade();
            nextPurchaseTime = Time.time + purchaseCooldown;
        }
    }

    private void PerformUpgrade()
    {
        currentLevel++;
        currentCapacityGreen += capacityIncrement;
        currentCapacityBlue += capacityIncrement;
        
        if (upgradeParticles != null) upgradeParticles.Play();

        if (connectedInventory != null)
        {
            connectedInventory.SetGreenGrassCapacity(currentCapacityGreen);
            connectedInventory.SetBlueGrassCapacity(currentCapacityBlue);
        }
        
        UpdatePrice();
        UpdateUI();
        OnUpgrade?.Invoke();
    }

    private void UpdatePrice()
    {
        currentPrice = Mathf.RoundToInt(basePrice * Mathf.Pow(priceMultiplier, currentLevel - 1));
    }

    private void UpdateUI()
    {
        if (priceText != null) priceText.text = $"Price: {currentPrice}";
        if (levelText != null) levelText.text = $"Level: {currentLevel}";
    }
}