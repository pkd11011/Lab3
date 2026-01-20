using UnityEngine;
using System;

public class Health : MonoBehaviour
{
    public float maxHealth = 100f;
    private float currentHealth;

    public static event Action<float> OnHealthChanged;

    void Start()
    {
        currentHealth = maxHealth;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.H))
        {
            // Thêm dòng này để biết bạn đã nhấn phím H
            Debug.Log("Bạn vừa nhấn phím H để trừ máu!");
            TakeDamage(10f);
        }
    }

    public void TakeDamage(float damage)
    {
        currentHealth -= damage;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);

        OnHealthChanged?.Invoke(currentHealth);

        // Dòng quan trọng nhất để hiện lên Console lúc máu giảm
        Debug.Log("Máu hiện tại của nhân vật là: " + currentHealth);

        if (currentHealth <= 0)
        {
            Debug.Log("<color=red>Cảnh báo: Nhân vật đã hết máu!</color>");
            gameObject.SetActive(false);
        }
    }
}