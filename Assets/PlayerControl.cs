using UnityEngine;

public class PlayerControl : MonoBehaviour
{
    private Rigidbody2D PlayerBlue;

    void Start()
    {
        PlayerBlue = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        Vector3 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);

        float x = Mathf.Clamp(mousePos.x, -3.8f, 3.8f);
        float y = Mathf.Clamp(mousePos.y, -6.8f, -1.2f);

        transform.position = new Vector3(x, y, transform.position.z);
    }
}