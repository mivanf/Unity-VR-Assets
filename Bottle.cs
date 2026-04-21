using UnityEngine;

public class Bottle : ResettableBottle
{
    [Header("Score")]
    public int scoreValue = 10;

    [Header("Audio")]
    public AudioClip breakSound;

    private bool alreadyHit = false;
    private AudioSource audioSource;

    protected override void Awake()
    {
        base.Awake();
        audioSource = GetComponent<AudioSource>();
    }

    void OnCollisionEnter(Collision collision)
    {
        if (alreadyHit) return;

        if (collision.gameObject.CompareTag("Bullet"))
        {
            alreadyHit = true;

            // Tambah score
            ScoreManager.Instance.AddScore(scoreValue);

            // Play sound botol pecah
            if (breakSound != null && audioSource != null)
            {
                audioSource.PlayOneShot(breakSound);
            }
        }
    }

    public override void ResetBottle()
    {
        base.ResetBottle();
        alreadyHit = false;
    }
}
