using UnityEngine;

public class PlayerControl : MonoBehaviour
{

    private Rigidbody2D PlayerBlue;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        PlayerBlue = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        //no update
        Vector3 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        var pos = transform.position;
        pos.x = mousePos.x;
        pos.y = mousePos.y;
        transform.position = pos;
    }
}
