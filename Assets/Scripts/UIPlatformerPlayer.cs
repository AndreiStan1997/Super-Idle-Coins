using UnityEngine;

public class UIPlatformerPlayer : MonoBehaviour
{
    public RectTransform rt;

    public float speed = 400f;
    public float jumpPower = 350f;
    public float gravity = 900f;

    Vector2 velocity;
    bool grounded;

    public RectTransform ground;
    public RectTransform gameArea;
public RectTransform player;

    void Start()
    {
        rt = GetComponent<RectTransform>();
    }

    void Update()
    {
        Move();
        ApplyGravity();
        CheckGround();
    }

    void LateUpdate()
{
    Vector2 pos = gameArea.anchoredPosition;

    float targetX = -player.anchoredPosition.x;

    pos.x = Mathf.Lerp(pos.x, targetX, Time.deltaTime * 5f);

    gameArea.anchoredPosition = pos;
}

    void Move()
    {
        float move = 0;

        if (Input.GetKey(KeyCode.A))
            move = -1;

        if (Input.GetKey(KeyCode.D))
            move = 1;

        Vector2 pos = rt.anchoredPosition;
        pos.x += move * speed * Time.deltaTime;
        rt.anchoredPosition = pos;

        if ((Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.Space)) && grounded)
        {
            velocity.y = jumpPower;
            grounded = false;
        }
    }

    void ApplyGravity()
    {
        velocity.y -= gravity * Time.deltaTime;

        Vector2 pos = rt.anchoredPosition;
        pos.y += velocity.y * Time.deltaTime;

        rt.anchoredPosition = pos;
    }

    void CheckGround()
    {
        float groundY = ground.anchoredPosition.y + 50f;

        if (rt.anchoredPosition.y <= groundY)
        {
            grounded = true;
            velocity.y = 0;

            Vector2 pos = rt.anchoredPosition;
            pos.y = groundY;
            rt.anchoredPosition = pos;
        }
    }

    public void ResetState()
{
    velocity = Vector2.zero;
    grounded = true;
}
}