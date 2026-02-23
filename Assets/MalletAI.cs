using UnityEngine;
using System.Collections;

public class MalletAI : MonoBehaviour
{
    public Transform puck;
    public float speed = 6f;

    // Área da IA
    public float minX = -5f;
    public float maxX = 5f;
    public float minY = 1f;
    public float maxY = 8f;

    // Delay da IA
    public float reactionTime = 0.15f; // quanto maior, mais burra
    private float targetX;
    private bool canReact = true;

    void Update()
    {
        if (!puck || !canReact) return;

        // Define novo alvo com delay
        StartCoroutine(UpdateTargetX());
    }

    IEnumerator UpdateTargetX()
    {
        canReact = false;

        yield return new WaitForSeconds(reactionTime);

        targetX = puck.position.x;
        canReact = true;
    }

    void FixedUpdate()
    {
        Vector3 pos = transform.position;

        pos.x = Mathf.MoveTowards(pos.x, targetX, speed * Time.fixedDeltaTime);

        pos.x = Mathf.Clamp(pos.x, minX, maxX);
        pos.y = Mathf.Clamp(pos.y, minY, maxY);

        transform.position = pos;
    }
}