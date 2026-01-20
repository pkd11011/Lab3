using UnityEngine;
using TMPro; // Thư viện để điều khiển TextMeshPro

public class Lab4_SignedAngle : MonoBehaviour
{
    [Header("Settings")]
    public Transform target;          // Kéo khối Sphere (Target) vào đây
    public float rotationSpeed = 5f;  // Tốc độ xoay của nòng súng

    [Header("UI Elements")]
    public TextMeshProUGUI angleDisplayText; // Kéo cái Text hiện góc vào đây

    void Update()
    {
        if (target == null) return;

        // 1. Tính toán hướng về phía mục tiêu
        Vector3 directionToTarget = target.position - transform.position;

        // Giữ cho nòng súng chỉ xoay quanh trục Y (không bị ngửa lên trời)
        directionToTarget.y = 0;

        // 2. Thực hiện xoay nòng súng mượt mà (Slerp)
        if (directionToTarget != Vector3.zero)
        {
            Quaternion targetRotation = Quaternion.LookRotation(directionToTarget);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
        }

        // 3. Tính toán Góc lệch (Signed Angle)
        // Lấy hướng nhìn hiện tại của nòng súng (Forward)
        Vector3 currentForward = transform.forward;

        // Tính góc giữa hướng hiện tại và hướng tới mục tiêu
        // Trục xoay là Vector3.up (trục Y)
        float signedAngle = Vector3.SignedAngle(currentForward, directionToTarget, Vector3.up);

        // 4. Hiển thị lên UI
        if (angleDisplayText != null)
        {
            angleDisplayText.text = "Goc lech: " + signedAngle.ToString("F1") + "°";
        }
    }

    // Vẽ tia Laser đỏ trong cửa sổ Scene (Điểm cộng kỹ thuật)
    void OnDrawGizmos()
    {
        if (target != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawLine(transform.position, target.position);
            Gizmos.DrawWireSphere(target.position, 0.3f);
        }
    }
}