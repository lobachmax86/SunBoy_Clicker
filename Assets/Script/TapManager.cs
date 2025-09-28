using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;

public class TapManager : MonoBehaviour
{
    private static TapManager _instance;
    public static TapManager Instance
    {
        get
        {
            if (_instance == null)
                _instance = FindFirstObjectByType<TapManager>();

            return _instance;
        }
    }

    private float _score;
    public float Score
    {
        get
        {
            return _score;
        }
        set
        {
            _score = value;
            _scoreText.text = $"score: {_score.ToString(".#")}";
            OnScoreChanged(_score);
        }
    }

    public event Action<float> OnScoreChanged = delegate { };

    private Dictionary<Item, int> _purchasedItems = new Dictionary<Item, int>();
    private float _clicksPerSecond = 0;

    [SerializeField]
    private TMP_Text _scoreText;

    private void Update()
    {
        Score += _clicksPerSecond * Time.deltaTime;
    }

    public void AddItem(Item item)
    {
        if (_purchasedItems.ContainsKey(item))
        {
            _purchasedItems[item] += 1;
        }
        else
        {
            _purchasedItems.Add(item, 1);
        }

        _clicksPerSecond = _purchasedItems.Keys.Select(k => _purchasedItems[k] * k.BaseScorePerSecond).Sum();
    }

    public void RemoveItem(Item item)
    {
        if (!_purchasedItems.ContainsKey(item))
            return;

        _purchasedItems[item] -= 1;
        if (_purchasedItems[item] == 0)
        {
            _purchasedItems.Remove(item);
        }
    }
}
