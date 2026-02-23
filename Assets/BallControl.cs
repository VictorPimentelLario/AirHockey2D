using UnityEngine;

public class BallControl : MonoBehaviour
{
    private Rigidbody2D ball;
    private bool goToRed;

    public float forceX = 20f;
    public float forceY = 15f;

    void Start()
    {
        ball = GetComponent<Rigidbody2D>();
        Invoke(nameof(GoBallRandom), 2);
    }

    // ---------- SAÍDA ALEATÓRIA (início do jogo) ----------
    void GoBallRandom()
    {
        float x = Random.Range(0, 2) == 0 ? -forceX : forceX;
        float y = Random.Range(0, 2) == 0 ? -forceY : forceY;

        ball.AddForce(new Vector2(x, y));
    }

    // ---------- SAÍDA DIRECIONADA (após gol) ----------
    void GoBallToSide()
    {
        float x = Random.Range(0, 2) == 0 ? -forceX : forceX;
        float y = goToRed ? forceY : -forceY;

        ball.AddForce(new Vector2(x, y));
    }

    void OnCollisionEnter2D(Collision2D coll)
    {
        if (coll.collider.CompareTag("Player"))
        {
            Vector2 vel;
            vel.x = ball.linearVelocity.x;
            vel.y = (ball.linearVelocity.y / 2) +
                    (coll.collider.attachedRigidbody.linearVelocity.y / 3);
            ball.linearVelocity = vel;
        }
    }

    public void ResetBall()
    {
        ball.linearVelocity = Vector2.zero;
        transform.position = Vector2.zero;
    }

    // 🔑 ESTE É O MÉTODO QUE O GOL CHAMA
    public void RestartGame(bool goToRedSide)
    {
        goToRed = goToRedSide;
        ResetBall();
        Invoke(nameof(GoBallToSide), 1);
    }
}