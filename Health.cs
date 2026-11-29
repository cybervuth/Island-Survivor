using UnityEngine;
using System;

public class Health : MonoBehaviour
{
    public float maxHealth = 100f;
    public float currentHealth;
    public bool isPlayer;
    public Action<float> OnHealthChanged;
    public Action OnEliminated;

    void Awake() { currentHealth = maxHealth; }

    public void ApplyTag(float points)
    {
        if (currentHealth <= 0) return;
        currentHealth = Mathf.Max(0, currentHealth - Mathf.Abs(points));
        OnHealthChanged?.Invoke(currentHealth / maxHealth);
        if (currentHealth <= 0)
        {
            OnEliminated?.Invoke();
            if (!isPlayer) Destroy(gameObject, 0.25f);
            else
            {
                var hud = FindObjectOfType<GameHUD>();
                if (hud != null) hud.ShowMessage("ROUND OVER");
            }
        }
    }

    public void Restore(float points)
    {
        currentHealth = Mathf.Min(maxHealth, currentHealth + Mathf.Abs(points));
        OnHealthChanged?.Invoke(currentHealth / maxHealth);
    }
}
