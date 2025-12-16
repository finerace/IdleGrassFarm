using UnityEngine;
using TMPro;
using DG.Tweening;

public class UIService : MonoBehaviour
{
    [SerializeField] private MoneyService moneyService;
    [SerializeField] private PlayerInventoryService inventoryService;
    [Space]
    [SerializeField] private TMP_Text greenMoneyText;
    [SerializeField] private TMP_Text blueMoneyText;
    [SerializeField] private TMP_Text greenInvText;
    [SerializeField] private TMP_Text blueInvText;
    [Space]
    [SerializeField] private float animationDuration = 0.5f;

    private int _displayGreenMoney;
    private int _displayBlueMoney;
    private int _displayGreenInv;
    private int _displayBlueInv;
    
    private int _maxGreenInv;
    private int _maxBlueInv;

    private Tween _greenMoneyTween;
    private Tween _blueMoneyTween;
    private Tween _greenInvTween;
    private Tween _blueInvTween;

    private void Start()
    {
        if (moneyService != null)
        {
            _displayGreenMoney = moneyService.GreenMoney;
            _displayBlueMoney = moneyService.BlueMoney;
            
            UpdateGreenMoneyText();
            UpdateBlueMoneyText();

            moneyService.OnGreenMoneyChanged += AnimateGreenMoney;
            moneyService.OnBlueMoneyChanged += AnimateBlueMoney;
        }

        if (inventoryService != null)
        {
            inventoryService.OnGreenInventoryChanged += AnimateGreenInventory;
            inventoryService.OnBlueInventoryChanged += AnimateBlueInventory;
        }
    }

    private void OnDestroy()
    {
        if (moneyService != null)
        {
            moneyService.OnGreenMoneyChanged -= AnimateGreenMoney;
            moneyService.OnBlueMoneyChanged -= AnimateBlueMoney;
        }

        if (inventoryService != null)
        {
            inventoryService.OnGreenInventoryChanged -= AnimateGreenInventory;
            inventoryService.OnBlueInventoryChanged -= AnimateBlueInventory;
        }
        
        _greenMoneyTween?.Kill();
        _blueMoneyTween?.Kill();
        _greenInvTween?.Kill();
        _blueInvTween?.Kill();
    }

    private void AnimateGreenMoney(int targetAmount)
    {
        _greenMoneyTween?.Kill();
        _greenMoneyTween = DOTween.To(() => _displayGreenMoney, x => 
        {
            _displayGreenMoney = x;
            UpdateGreenMoneyText();
        }, targetAmount, animationDuration).SetEase(Ease.OutQuad);
    }

    private void AnimateBlueMoney(int targetAmount)
    {
        _blueMoneyTween?.Kill();
        _blueMoneyTween = DOTween.To(() => _displayBlueMoney, x => 
        {
            _displayBlueMoney = x;
            UpdateBlueMoneyText();
        }, targetAmount, animationDuration).SetEase(Ease.OutQuad);
    }

    private void AnimateGreenInventory(int targetCurrent, int max)
    {
        _maxGreenInv = max;
        _greenInvTween?.Kill();
        _greenInvTween = DOTween.To(() => _displayGreenInv, x => 
        {
            _displayGreenInv = x;
            UpdateGreenInvText();
        }, targetCurrent, animationDuration).SetEase(Ease.OutQuad);
    }

    private void AnimateBlueInventory(int targetCurrent, int max)
    {
        _maxBlueInv = max;
        _blueInvTween?.Kill();
        _blueInvTween = DOTween.To(() => _displayBlueInv, x => 
        {
            _displayBlueInv = x;
            UpdateBlueInvText();
        }, targetCurrent, animationDuration).SetEase(Ease.OutQuad);
    }

    private void UpdateGreenMoneyText()
    {
        if (greenMoneyText != null) greenMoneyText.text = $"Green Coins: {_displayGreenMoney}";
    }

    private void UpdateBlueMoneyText()
    {
        if (blueMoneyText != null) blueMoneyText.text = $"Blue Coins: {_displayBlueMoney}";
    }

    private void UpdateGreenInvText()
    {
        if (greenInvText != null) greenInvText.text = $"Green Grass: {_displayGreenInv}/{_maxGreenInv}";
    }

    private void UpdateBlueInvText()
    {
        if (blueInvText != null) blueInvText.text = $"Blue Grass: {_displayBlueInv}/{_maxBlueInv}";
    }
}