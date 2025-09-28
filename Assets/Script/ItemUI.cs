using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ItemUI : MonoBehaviour
{
    [field: SerializeField]
    public Item AssociatedItem { get; private set; }

    public float Cost { get; private set; }
    private int _amountBought;
    public int AmountBought
    {
        get => _amountBought;
        set
        {
            _amountBought = value;
            _amountText.text = "x" + _amountBought.ToString();
            Cost = AssociatedItem.BaseCost * (1 + _amountBought * AssociatedItem.CostMultiplier);
            _costText.text = Cost.ToString(".#") + " руб.";
        }
    }

    [SerializeField]
    private TMP_Text _amountText;
    [SerializeField]
    private TMP_Text _scorePerSecond;
    [SerializeField]
    private TMP_Text _costText;
    [SerializeField]
    private Button _purchaseButton;

    private int _multiplier;

    private void Start()
    {
        _scorePerSecond.text = $"+{AssociatedItem.BaseScorePerSecond.ToString()} р/сек";
        AmountBought = 0;

        TapManager.Instance.OnScoreChanged += HandleScoreChanged;
    }

    public void HandleScoreChanged(float newScore)
    {
        _purchaseButton.interactable = newScore >= Cost;
    }

    public void TryPurchase()
    {
        TapManager.Instance.AddItem(AssociatedItem);
        TapManager.Instance.Score -= Cost;
        AmountBought += 1;
    }
}
