using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float speed = 5f;
    private Vector3 lastMoveDir = Vector3.forward; // Lưu hướng di chuyển cuối cùng để vẽ Gizmos

    void Update()
    {
        // 1. Lấy dữ liệu đầu vào từ bàn phím (W, A, S, D)
        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");

        // 2. Tạo Vector hướng dựa trên đầu vào (X, Y, Z)
        Vector3 moveDir = new Vector3(h, 0, v);

        // 3. Chuẩn hóa Vector (Normalize)
        // Giúp tốc độ đi chéo (W+D) không bị nhanh hơn đi thẳng
        if (moveDir.magnitude > 1)
        {
            moveDir.Normalize();
        }

        // Cập nhật hướng di chuyển cuối cùng để Gizmos sử dụng
        if (moveDir != Vector3.zero)
        {
            lastMoveDir = moveDir;
        }

        // 4. Thực hiện di chuyển đối tượng theo thời gian thực
        transform.Translate(moveDir * speed * Time.deltaTime);
    }

    // 5. Vẽ tia Gizmos trong cửa sổ Scene
    void OnDrawGizmos()
    {
        // Vẽ tia ĐỎ: Hiển thị hướng mặt (Forward) của nhân vật
        Gizmos.color = Color.red;
        Gizmos.DrawRay(transform.position, transform.forward * 2f);

        // Vẽ tia VÀNG: Hiển thị hướng di chuyển thực tế từ bàn phím
        Gizmos.color = Color.yellow;
        // Sử dụng lastMoveDir để tia vàng không bị biến mất khi thả phím
        Gizmos.DrawRay(transform.position, lastMoveDir * 2f);
    }
}