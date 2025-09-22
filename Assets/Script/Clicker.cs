using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

public class Clicker : MonoBehaviour, IPointerDownHandler
{
    [SerializeField]
    private TMP_Text _scoreText;

    [Space]
    [SerializeField]
    private float _sinSpeed = 2;
    [SerializeField]
    private float _sinAmplitude = 5;
    [SerializeField]
    private float _cosSpeed = 2;
    [SerializeField]
    private float _cosAmplitude = 5;

    [Space]
    [SerializeField]
    private float _increaseScale = 1.2f;
    [SerializeField]
    private float _increaseSpeed = 10.0f;
    private bool _increasing = false;

    private Vector3 _position = new Vector3();
    private float _timer = 0;
    private Vector3 _defaultPosition;
    private int _score = 0;

    public void OnPointerDown(PointerEventData eventData)
    {
        _increasing = true;
        _score += 1;
        _scoreText.text = "score: " + _score;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _defaultPosition = transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        _timer += Time.deltaTime;
        _position.y = Mathf.Sin(_timer * _sinSpeed) * _sinAmplitude;
        _position.x = Mathf.Cos(_timer * _cosSpeed) * _cosAmplitude;
        transform.position = _position + _defaultPosition;

        if (_increasing)
        {
            transform.localScale = Vector3.Lerp(transform.localScale, Vector3.one * _increaseScale, _increaseSpeed * Time.deltaTime);
            if (_increaseScale - transform.position.x <= 0.1f)
            {
                _increasing = false;
            }
        }
        else
        {
            transform.localScale = Vector3.Lerp(transform.localScale, Vector3.one, _increaseSpeed * Time.deltaTime);
        }
    }
}
