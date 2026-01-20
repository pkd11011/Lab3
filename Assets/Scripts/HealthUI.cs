using UnityEngine;
using TMPro; // Sử dụng cho TextMeshPro

public class HealthUI : MonoBehaviour
{
    public TextMeshProUGUI hpText; // Kéo thả đối tượng HealthText (TMP) vào đây

    private void OnEnable()
    {
        // Đăng ký lắng nghe sự kiện khi đối tượng được kích hoạt
        Health.OnHealthChanged += UpdateHealthDisplay;
    }

    private void OnDisable()
    {
        // Hủy đăng ký khi đối tượng bị tắt để tránh lỗi bộ nhớ
        Health.OnHealthChanged -= UpdateHealthDisplay;
    }

    // Hàm này sẽ tự động chạy mỗi khi Health.cs gọi lệnh Invoke
    void UpdateHealthDisplay(float newHealth)
    {
        hpText.text = "HP: " + newHealth.ToString();

        // Hiệu ứng thực tế: Đổi màu chữ khi máu thấp
        if (newHealth <= 30)
        {
            hpText.color = Color.red;
        }
        else
        {
            hpText.color = Color.white;
        }
    }
}