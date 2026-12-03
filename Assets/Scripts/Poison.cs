using System.Collections;
using UnityEngine;

public class Poison : MonoBehaviour
{
    private float screenHeight = 24f;
    [SerializeField] private float levelHeight = 128f;
    [SerializeField] private float levelTime = 2f;
    [SerializeField] private float timeBeforePoisonFall = 10f;
    private float speed;
    private bool poisonPaused = false;
    [SerializeField] private float poisonDamage = 0.2f;
    private bool poisonPlayer = false;
    private Player player;

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").GetComponent<Player>();
        CalculateSpeed();
        StartCoroutine(WaitToPoisonFall());
    }
    private void CalculateSpeed()
    {
        speed = (levelHeight - screenHeight) / (levelTime * 60f - timeBeforePoisonFall);
    }

    void FixedUpdate()
    {
        if (!poisonPaused) transform.Translate(Vector3.down * speed * Time.deltaTime);
    }

    private IEnumerator WaitToPoisonFall()
    {
        poisonPaused = true;
        yield return new WaitForSeconds(timeBeforePoisonFall);
        poisonPaused = false;
    }

    private IEnumerator PoisonPlayer()
    {
        player.Damage(poisonDamage, gameObject);
        yield return new WaitForSeconds(1f);
        if (poisonPlayer) StartCoroutine(PoisonPlayer());
    }

    public void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            poisonPlayer = true;
            StartCoroutine(PoisonPlayer());
        }
    }

    public void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            poisonPlayer = false;
        }
    }
}
