using UnityEngine;

public class BloodStains : MonoBehaviour
{
    [Tooltip("temps avant la disparition de la tache")]
    [SerializeField] private float _timeBeforeDisparition = 3f;
    [Tooltip("temps pour que la tache disparaisse")]
    [SerializeField] private float _disparitionTime = 2f;

    private SpriteRenderer _spriteRenderer;    // référence au sprite renderer
    private float _timer;                       // contient le temps en temps réelle

    private void Awake()
    {
        _spriteRenderer = GetComponent<SpriteRenderer>();   //obtient de la référence au sprite renderer
    }

    private void Update()
    {
        _timer += Time.deltaTime;   // commence le timer

        if( _timer < _timeBeforeDisparition) // tant que le timer est plus petit que le temps avant la disparition de l'objet on quitte
        {
            return; 
        }

        float fadeProgression = (_timer - _timeBeforeDisparition) / _disparitionTime;   // donne une valeur entre 0 et 1 ou 1 est opaque et 0 transparent en fonction du temps

        Color color = _spriteRenderer.color;    // récupère la couleur du sprite renderer
        color.a = Mathf.Lerp(1f,0f,fadeProgression);    //réduit progressivement l'opacité en fonction de la progression
        _spriteRenderer.color = color;  //apllique la nouvelle transparence à l'objet

        if(fadeProgression >= 1f)   // détruit l'objet une fois sa disparition terminé
        {
            Destroy(gameObject);
        }
    }

}
