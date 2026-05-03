using UnityEngine;

public class move : MonoBehaviour
{
    [Header("이동 속도")]
    public float speed = 5.0f;

    void Update()
    {
        // WASD 및 방향키 입력을 받습니다.
        // Horizontal: A(-1), D(1)
        // Vertical: W(1), S(-1)
        float h = Input.GetAxisRaw("Horizontal");
        float v = Input.GetAxisRaw("Vertical");

        // 이동 방향 벡터 (정규화하여 대각선 이동 시 속도가 빨라지지 않게 함)
        // 2D 게임인 경우 new Vector3(h, v, 0).normalized; 로 변경해서 사용하세요.
        Vector3 moveDirection = new Vector3(h, v, 0).normalized;

        // 프레임 속도에 독립적으로 이동하도록 Time.deltaTime을 곱해줍니다.
        transform.position += moveDirection * speed * Time.deltaTime;
    }
}
