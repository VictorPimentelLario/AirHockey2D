using UnityEngine;

public class BallControl : MonoBehaviour
{
    private Rigidbody2D ball;
    private bool goToRed;
    private bool canMove = false;

    public float forceX = 20f;
    public float forceY = 15f;

    private Vector3 startPosition;

    void Start()
    {
        ball = GetComponent<Rigidbody2D>();
        startPosition = transform.position;

        ResetBall();
        Invoke(nameof(GoBallRandom), 2f); // delay inicial
        PlaySyntheticHit(); // TESTE DIRETO
    }

    // ================= LANÇAMENTOS =================

    void GoBallRandom()
    {
        canMove = true;

        float x = Random.Range(0, 2) == 0 ? -forceX : forceX;
        float y = Random.Range(0, 2) == 0 ? -forceY : forceY;

        ball.AddForce(new Vector2(x, y), ForceMode2D.Impulse);
    }

    void GoBallToSide()
    {
        canMove = true;

        float x = Random.Range(0, 2) == 0 ? -forceX : forceX;
        float y = goToRed ? forceY : -forceY;

        ball.AddForce(new Vector2(x, y), ForceMode2D.Impulse);
    }

    // ================= CONTROLE DE VELOCIDADE =================

    void FixedUpdate()
    {
        if (!canMove) return;

        float minSpeed = 12f;
        float maxSpeed = 18f;

        float speed = ball.linearVelocity.magnitude;

        if (speed < minSpeed)
            ball.linearVelocity = ball.linearVelocity.normalized * minSpeed;
        else if (speed > maxSpeed)
            ball.linearVelocity = ball.linearVelocity.normalized * maxSpeed;
    }

    void LateUpdate()
    {
        if (!canMove) return;

        Vector2 v = ball.linearVelocity;
        float minAxisSpeed = 3f;

        if (Mathf.Abs(v.x) < minAxisSpeed)
            v.x = Mathf.Sign(v.x == 0 ? Random.Range(-1f, 1f) : v.x) * minAxisSpeed;

        if (Mathf.Abs(v.y) < minAxisSpeed)
            v.y = Mathf.Sign(v.y == 0 ? Random.Range(-1f, 1f) : v.y) * minAxisSpeed;

        ball.linearVelocity = v;
    }

    // ================= COLISÃO REALISTA =================

    void OnCollisionEnter2D(Collision2D coll)
    {
        Debug.Log("COLIDIU COM: " + coll.collider.name);
        if (!coll.collider.CompareTag("Player")) return;

        Vector2 ballPos = transform.position;
        Vector2 malletPos = coll.transform.position;

        Vector2 direction = (ballPos - malletPos).normalized;
        float speed = ball.linearVelocity.magnitude;

        ball.linearVelocity = direction * speed;
        PlaySyntheticHit();
    }

    void OnCollisionStay2D(Collision2D coll)
    {
        if (coll.collider.CompareTag("Player"))
        {
            ball.AddForce(ball.linearVelocity.normalized * 0.1f, ForceMode2D.Impulse);
        }
    }

    // ================= RESET =================

    public void ResetBall()
    {
        CancelInvoke();
        canMove = false;
        ball.linearVelocity = Vector2.zero;
        ball.angularVelocity = 0f;
        transform.position = startPosition;
    }

    public void RestartGame(bool goToRedSide)
    {
        goToRed = goToRedSide;
        ResetBall();
        Invoke(nameof(GoBallToSide), 1f); // delay após gol
    }

    public void RestartFromCenter()
    {
        ResetBall();
        Invoke(nameof(GoBallRandom), 2f); // delay do botão restart
    }

    void PlaySyntheticHit()
    {
        AudioSource audio = GetComponent<AudioSource>();
        if (!audio) return;

        int sampleRate = 44100;
        float duration = 0.08f; // 80 milissegundos
        int samples = (int)(sampleRate * duration);

        float frequency = 1200f;

        float[] data = new float[samples];

        for (int i = 0; i < samples; i++)
        {
            float envelope = Mathf.Exp(-8f * i / samples);
            data[i] = Mathf.Sin(2 * Mathf.PI * frequency * i / sampleRate) * envelope;
        }

        AudioClip clip = AudioClip.Create("Hit", samples, 1, sampleRate, false);
        clip.SetData(data, 0);

        audio.pitch = Random.Range(0.95f, 1.05f);
        audio.volume = 0.7f;

        audio.PlayOneShot(clip);
    }
}