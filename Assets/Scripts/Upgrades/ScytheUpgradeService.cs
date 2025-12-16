using System;
using UnityEngine;
using TMPro;

public class ScytheUpgradeService : MonoBehaviour
{
    [SerializeField] private MoneyService moneyService;
    [SerializeField] private Transform scytheTransform;
    [Space]
    [SerializeField] private TMP_Text priceText;
    [SerializeField] private TMP_Text levelText;
    [SerializeField] private ParticleSystem upgradeParticles;
    [Space]
    [SerializeField] private Grass.GrassType currencyType;
    [SerializeField] private int basePrice = 150;
    [SerializeField] private float priceMultiplier = 1.5f;
    [SerializeField] private float scaleIncrement = 0.2f;
    [SerializeField] private float purchaseCooldown = 0.5f;

    public int CurrentPrice => currentPrice;
    public Grass.GrassType CurrencyType => currencyType;
    public event Action OnUpgrade;

    private int currentLevel = 1;
    private int currentPrice;
    private float nextPurchaseTime;
    private bool isPlayerInZone;

    private void Awake()
    {
        UpdatePrice();
    }

    private void Start()
    {
        UpdateUI();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.GetComponent<PlayerMovementService>()) isPlayerInZone = true;
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.GetComponent<PlayerMovementService>()) isPlayerInZone = false;
    }

    private void Update()
    {
        if (isPlayerInZone && Time.time >= nextPurchaseTime)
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
        scytheTransform.localScale += Vector3.one * scaleIncrement;
        if (upgradeParticles != null) upgradeParticles.Play();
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