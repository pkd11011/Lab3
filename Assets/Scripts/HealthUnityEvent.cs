using UnityEngine;
using UnityEngine.Events;
using System;

[Serializable]
public class StringEvent : UnityEvent<string> { }

public class HealthUnityEvent : MonoBehaviour
{
    public float maxHealth = 100f;
    private float currentHealth;
    public StringEvent onHealthChanged;

    void Start()
    {
        currentHealth = maxHealth;
        onHealthChanged.Invoke("HP: " + currentHealth);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.H)) TakeDamage(10f);
    }

    void TakeDamage(float damage)
    {
        if (currentHealth <= 0) return; // Nếu chết rồi thì thôi

        currentHealth -= damage;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);

        // Gửi chữ sang UI
        onHealthChanged.Invoke("HP: " + currentHealth);

        if (currentHealth <= 0)
        {
            Debug.Log("Turret Destroyed!");
            // DỪNG TRỤ SÚNG: Tắt script xoay khi hết máu
            if (GetComponent<Lab4_SignedAngle>())
                GetComponent<Lab4_SignedAngle>().enabled = false;
        }
    }
}