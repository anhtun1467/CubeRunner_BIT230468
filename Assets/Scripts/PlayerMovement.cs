using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(BoxCollider2D))]
public class PlayerMovement : MonoBehaviour
{
    [SerializeField, Min(0)] private float speed = 4f;
    private Rigidbody2D body;
    private Vector2 direction, touchOrigin;
    private bool wasMoving;

    void Awake() => body = GetComponent<Rigidbody2D>();

    // Đọc phím mỗi khung hình hoặc hướng kéo của ngón tay.
    void Update()
    {
        direction = new Vector2(Input.GetAxis("Horizontal"), Input.GetAxis("Vertical"));
        if (Input.touchCount > 0)
        {
            Touch touch = Input.GetTouch(0);
            if (touch.phase == TouchPhase.Began) touchOrigin = touch.position;
            direction = (touch.position - touchOrigin) / Mathf.Max(24f, Screen.height * 0.10f);
        }
        direction = Vector2.ClampMagnitude(direction, 1f);
        bool moving = direction.sqrMagnitude > 0.001f;
        if (moving && !wasMoving) Debug.Log("[CubeRunner] Player moving");
        wasMoving = moving;
    }

    // MovePosition giữ chuyển động và va chạm cùng bước vật lý.
    void FixedUpdate() => body.MovePosition(body.position + direction * speed * Time.deltaTime);
}
