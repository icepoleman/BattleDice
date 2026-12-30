using UnityEngine;

/// <summary>
/// 用 WASD 做上下左右移動。一次只走一個方向，後按的鍵優先。
/// </summary>
[RequireComponent(typeof(Rigidbody2D))]
public class PacManPlayer : MonoBehaviour
{
    public float speed = 5f;

    Rigidbody2D rb;
    Vector2 direction;
    bool dead;

    int goastLayer;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        goastLayer = LayerMask.NameToLayer("Goast");
    }

    void Update()
    {
        if (dead) return;

        if (Input.GetKeyDown(KeyCode.W)) direction = Vector2.up;
        else if (Input.GetKeyDown(KeyCode.S)) direction = Vector2.down;
        else if (Input.GetKeyDown(KeyCode.A)) direction = Vector2.left;
        else if (Input.GetKeyDown(KeyCode.D)) direction = Vector2.right;

        if (!IsHeld(direction))
            direction = HeldDirection();
    }

    void FixedUpdate()
    {
        rb.linearVelocity = dead ? Vector2.zero : direction * speed;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (dead || other.gameObject.layer != goastLayer) return;

        dead = true;
        direction = Vector2.zero;
        rb.linearVelocity = Vector2.zero;
    }

    static bool IsHeld(Vector2 direction)
    {
        if (direction == Vector2.up) return Input.GetKey(KeyCode.W);
        if (direction == Vector2.down) return Input.GetKey(KeyCode.S);
        if (direction == Vector2.left) return Input.GetKey(KeyCode.A);
        if (direction == Vector2.right) return Input.GetKey(KeyCode.D);
        return false;
    }

    static Vector2 HeldDirection()
    {
        if (Input.GetKey(KeyCode.W)) return Vector2.up;
        if (Input.GetKey(KeyCode.S)) return Vector2.down;
        if (Input.GetKey(KeyCode.A)) return Vector2.left;
        if (Input.GetKey(KeyCode.D)) return Vector2.right;
        return Vector2.zero;
    }
}
