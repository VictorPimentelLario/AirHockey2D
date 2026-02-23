using UnityEngine;

public class Gols : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D hitInfo)
    {
        if (hitInfo.CompareTag("Ball"))
        {
            string wallName = transform.name;

            // Atualiza o placar (SEU CÓDIGO ORIGINAL)
            GameManager.Score(wallName);

            // Define direção da bola
            BallControl ball = hitInfo.GetComponent<BallControl>();

            if (wallName == "Gol1")
            {
                // Gol do lado azul → vermelho marcou → bola vai para VERMELHO
                ball.RestartGame(true);
            }
            else if (wallName == "Gol2")
            {
                // Gol do lado vermelho → azul marcou → bola vai para AZUL
                ball.RestartGame(false);
            }
        }
    }
}   