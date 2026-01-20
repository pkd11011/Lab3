using UnityEngine;

public class TurretRotation : MonoBehaviour
{
    public Transform target; 
    public float rotateSpeed = 5f;

    void Update()
    {
        if (target == null) return;
        Vector3 direction = target.position - transform.position;
        Quaternion targetRotation = Quaternion.LookRotation(direction);

        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * rotateSpeed);
    }
}