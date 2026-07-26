using System.Collections;
using FirstGearGames.SmoothCameraShaker;
using TMPro;
using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    public float maxHealth;
    public float currentHealth;

    //public TMP_Text healthText;
    public ShakeData hitShakeData;

    private bool isDamaged = false;

    public bool isDeath;

    private DamageFlash damageFlash;

    private void Awake()
    {
        damageFlash = GetComponentInChildren<DamageFlash>();       
    }

    private void Start()
    {
        currentHealth = maxHealth;
    }

    public void TakeDamage(float damage)
    {
        if (currentHealth > 0 && !isDamaged)
        {
            StartCoroutine(Hit());

            currentHealth -= damage;
            damageFlash.CallDamageFlash();
            CameraShakerHandler.Shake(hitShakeData);
        }

        if (currentHealth <= 0)
        {
            isDeath = true;
        }
    }

    private IEnumerator Hit()
    {
        isDamaged = true;
        yield return new WaitForSeconds(1);
        isDamaged = false;
    }
}
