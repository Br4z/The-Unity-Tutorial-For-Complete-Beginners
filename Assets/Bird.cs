using UnityEngine;

public class Bird : MonoBehaviour
{
    public Rigidbody2D rigid_body;
    public float flap_strength = 10;
    public Logic logic;

    private bool is_alive = true;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space) && is_alive)
        {
            rigid_body.linearVelocity = Vector2.up * flap_strength;
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        is_alive = false;
        logic.game_over();
    }
}
