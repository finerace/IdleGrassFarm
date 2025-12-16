using UnityEngine;

public class InventoryUpgradeNotifier : MonoBehaviour
{
    [SerializeField] private MoneyService moneyService;
    [SerializeField] private InventoryUpgradeService upgradeService;
    [SerializeField] private GameObject notificationObject;
    [SerializeField] private float rotationSpeed = 100f;

    private void Start()
    {
        CheckAffordability();
        moneyService.OnGreenMoneyChanged += OnMoneyChanged;
        moneyService.OnBlueMoneyChanged += OnMoneyChanged;
        upgradeService.OnUpgrade += OnUpgradeHappened;
    }

    private void OnDestroy()
    {
        if (moneyService != null)
        {
            moneyService.OnGreenMoneyChanged -= OnMoneyChanged;
            moneyService.OnBlueMoneyChanged -= OnMoneyChanged;
        }
        if (upgradeService != null)
        {
            upgradeService.OnUpgrade -= OnUpgradeHappened;
        }
    }

    private void Update()
    {
        if (notificationObject.activeSelf)
        {
            notificationObject.transform.Rotate(Vector3.up * rotationSpeed * Time.deltaTime);
        }
    }

    private void OnMoneyChanged(int amount) => CheckAffordability();
    private void OnUpgradeHappened() => CheckAffordability();

    private void CheckAffordability()
    {
        int currentMoney = moneyService.GetMoneyAmount(upgradeService.CurrencyType);
        bool canAfford = currentMoney >= upgradeService.CurrentPrice;
        notificationObject.SetActive(canAfford);
    }
}