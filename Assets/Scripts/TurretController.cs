using UnityEngine;

public class TurretController : MonoBehaviour
{
    public Transform target; // Kéo khối cầu vào đây sau
    public float rotateSpeed = 5f;
    void Update()
    {
        if (target == null) return;
        Vector3 direction = target.position - transform.position;

        // Lab 3: Xoay mượt bằng Slerp
        Quaternion targetRot = Quaternion.LookRotation(direction);
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, Time.deltaTime * rotateSpeed);

        // Lab 4: Tính góc Signed Angle
        float angle = Vector3.SignedAngle(transform.forward, direction, Vector3.up);
        Debug.Log("Góc hiện tại: " + angle);
    }
}