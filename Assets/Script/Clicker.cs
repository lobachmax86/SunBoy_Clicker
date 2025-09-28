using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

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

    private int _timeBeforeRhythm = 0;
    private const float _timing = 1.2f;
    private const float _lowerTiming = 1.0f;
    private bool _rhythmStarted;
    private float _rhythmTimer = 0f;

    private AudioSource _audioSource;
    private Image _clickerImage;
    private Color _changingColor;

    public void OnPointerDown(PointerEventData eventData)
    {
        _increasing = true;
        if (_rhythmTimer >= _lowerTiming)
        {
            TapManager.Instance.Score += 10;
        }
        else
        {
            TapManager.Instance.Score += 1;
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _clickerImage = GetComponent<Image>();
        _audioSource = GetComponent<AudioSource>();
        _changingColor = new Color();
        _changingColor.a = 1;
        _changingColor.g = 1;
        _changingColor.b = 1;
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

        if (!_rhythmStarted)
        {
            // время начало ритм секции
            _timeBeforeRhythm = Random.Range(60, 300);
            StartCoroutine(StartRhythm(_timeBeforeRhythm));
        }
    }

    private IEnumerator StartRhythm(int inSeconds)
    {
        _rhythmStarted = true;
        yield return new WaitForSecondsRealtime(inSeconds);

        _audioSource.Play();
        _rhythmTimer = 0f;
        bool isGoingUp = false;

        while (_audioSource.isPlaying)
        {
            if (_rhythmTimer < 1.15f)
            {
                if (isGoingUp)
                    _rhythmTimer += Time.deltaTime;
                else
                    _rhythmTimer -= Time.deltaTime;

                if (_rhythmTimer <= 0)
                    isGoingUp = true;

                _changingColor.r = _rhythmTimer / 1.15f;
                _clickerImage.color = _changingColor;
            }
            else
            {
                isGoingUp = false;
                _rhythmTimer -= Time.deltaTime;
            }

            Debug.LogError(_rhythmTimer);
            yield return null;
        }

        _rhythmStarted = false;
        _changingColor.r = 0.87f;
        _changingColor.g = 0.87f;
        _changingColor.b = 0.87f;
        _clickerImage.color = _changingColor;
    }
}
