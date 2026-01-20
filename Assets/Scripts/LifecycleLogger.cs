using UnityEngine;
public class LifecycleLogger : MonoBehaviour
{
    void Awake() => Debug.Log("1. Awake: Khởi tạo");
    void OnEnable() => Debug.Log("2. OnEnable: Được kích hoạt");
    void Start() => Debug.Log("3. Start: Bắt đầu");
    void Update() => Debug.Log("Update: Chạy mỗi khung hình");
    void OnDisable() => Debug.Log("4. OnDisable: Bị vô hiệu hóa");
    void OnDestroy() => Debug.Log("5. OnDestroy: Bị xóa bỏ");
}