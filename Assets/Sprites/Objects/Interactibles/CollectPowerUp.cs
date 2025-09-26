using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using TarodevController;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;

public class CollectPowerUp : MonoBehaviour
{
    public UnityEvent OnCollectPowerup;
    
    private CharacterStats stats;

    [SerializeField] private AudioSource iceBreak;
    [SerializeField] private ParticleSystem explosion;
    [SerializeField] private TextTrigger text;

    [SerializeField] private float fadeSpeed = 1f, waveSpeed = 1f, waveLength = 1f;

    private SlowMotion slowMo;
    private SpriteRenderer sprite;

    public DashManager dashManager;

    private bool wasActivated;

    [SerializeField] private ButtonTutorial bt;
    [SerializeField] private CharacterMovement character;

    public string powerUp;

    // Start is called before the first frame update
    void Start()
    {
        slowMo = GetComponent<SlowMotion>();
        sprite = GetComponent<SpriteRenderer>();
    }

    // Update is called once per frame
    void Update()
    {
        transform.position = new Vector3(transform.position.x, Mathf.Sin(Time.time * waveSpeed) * waveLength, transform.position.z);
    }

    private void OnTriggerEnter2D(Collider2D coll)
    {
        if (coll.tag == "Player" && !wasActivated)
        {
            wasActivated = true;

            stats = coll.GetComponent<CharacterStats>();

            AddPowerUp(powerUp);
            OnCollectPowerup?.Invoke();

            iceBreak.Play();
            explosion.Play();

            slowMo.EnableSlowMotion();

            text.FadeText(0, fadeSpeed);

            sprite.DOFade(0, fadeSpeed);
            iceBreak.DOFade(0, fadeSpeed);


            StartCoroutine(EndCinematic());
        }
    }

    private void AddPowerUp(string powerUp)
    {
        switch (powerUp)
        {
            case "Dash":
                stats.maxDashes += 1;
                bt.requiredKey = "Dash";

                dashManager.UpdateDashCount(stats.maxDashes);

                break;

            case "Attack":

                character.canAttack = true;
                bt.requiredKey = "Attack";

                break;

            case "Interact":

                bt.requiredKey = "Interact";

                break;


            default:
                Debug.Log("Error on PowerUp Switch Case");
                break;

        }

        bt.switchButtonSprite();

    }

    private IEnumerator EndCinematic()
    {
        yield return new WaitForSeconds(fadeSpeed);

        slowMo.DisableSlowMotion();

        yield return new WaitForSeconds(fadeSpeed);
        Destroy(gameObject);
    }


}
