using UnityEngine;

/// <summary>
/// برخورد، آسیب و حذف خوک؛ در عین حفظ سازگاری با ساختار فیزیکی نسخه اصلی.
/// </summary>
public class Pig : MonoBehaviour
{
    public float maxSpeed = 20;
    public float minSpeed = 8;
    private SpriteRenderer render;

    public Sprite hurt;
    public GameObject boom;
    public GameObject score;
    public bool isPig = false;

    public AudioClip hurtClip;
    public AudioClip dead;
    public AudioClip birdCollision;

    private bool isDead;

    private void Awake()
    {
        render = GetComponent<SpriteRenderer>();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (isDead || collision == null) return;

        float speed = collision.relativeVelocity.magnitude;

        if (collision.gameObject.CompareTag("Player"))
        {
            AudioPlay(birdCollision);
            Bird bird = collision.gameObject.GetComponent<Bird>();
            if (bird != null) bird.Hurt();
        }

        if (speed > maxSpeed)
        {
            Dead();
        }
        else if (speed > minSpeed && speed < maxSpeed)
        {
            if (render != null && hurt != null) render.sprite = hurt;
            AudioPlay(hurtClip);
        }
    }

    public void Dead()
    {
        if (isDead) return;
        isDead = true;

        GameManager manager = GameManager._instance;
        if (isPig && manager != null && manager.pigs != null)
            manager.pigs.Remove(this);

        Vector3 deathPosition = transform.position;
        Destroy(gameObject);

        if (boom != null)
            Instantiate(boom, deathPosition, Quaternion.identity);

        AudioPlay(dead);

        if (score != null)
        {
            GameObject scoreObject = Instantiate(
                score, deathPosition + new Vector3(0, 0.5f, 0), Quaternion.identity);
            Destroy(scoreObject, 1.5f);
        }
    }

    public void AudioPlay(AudioClip clip)
    {
        if (clip != null)
            AudioSource.PlayClipAtPoint(clip, transform.position);
    }
}
