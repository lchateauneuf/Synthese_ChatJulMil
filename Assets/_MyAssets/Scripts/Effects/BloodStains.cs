using UnityEngine;

public class BloodStains : MonoBehaviour
{
    [SerializeField] private float _timeBeforeDisparition = 3f;
    [SerializeField] private float _disparitionTime = 2f;

    private SpriteRenderer _spriteRenderer;
    private float _timer;

    private void Awake()
    {
        _spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void Update()
    {
        _timer += Time.deltaTime;

        if( _timer < _timeBeforeDisparition)
        {
            return;
        }

        float fadeProgression = (_timer - _timeBeforeDisparition) / _disparitionTime;

        Color color = _spriteRenderer.color;
        color.a = Mathf.Lerp(1f,0f,fadeProgression);
        _spriteRenderer.color = color;

        if(fadeProgression >= 1f)
        {
            Destroy(gameObject);
        }
    }

}
