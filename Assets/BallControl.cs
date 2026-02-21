using UnityEngine;

public class BallControl : MonoBehaviour
{

    private Rigidbody2D ball; 
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        ball = GetComponent<Rigidbody2D>(); // Inicializa o objeto bola
        Invoke("GoBall", 2);    // Chama a função GoBall após 2 segundos
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void GoBall(){                      
        float rand = Random.Range(0, 2);
        if(rand < 1){
            ball.AddForce(new Vector2(20, -15));
        } else {
            ball.AddForce(new Vector2(-20, -15));
        }
    }

    void OnCollisionEnter2D (Collision2D coll) {
        if(coll.collider.CompareTag("Player")){
            Vector2 vel;
            vel.x = ball.linearVelocity.x;
            vel.y = (ball.linearVelocity.y / 2) + (coll.collider.attachedRigidbody.linearVelocity.y / 3);
            ball.linearVelocity = vel;
        }
    }

    void ResetBall(){
        ball.linearVelocity = Vector2.zero;
        transform.position = Vector2.zero;
    }

    // Reinicializa o jogo
    void RestartGame(){
        ResetBall();
        Invoke("GoBall", 1);
    }


}
