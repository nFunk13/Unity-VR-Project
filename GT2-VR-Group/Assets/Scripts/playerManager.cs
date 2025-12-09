using System.Collections;
using UnityEngine;

public class playerManager : MonoBehaviour
{
    [SerializeField] private int playerHealth;
    [SerializeField] private int maxHealth = 5;
    private bool canBeDamaged = true;

    private AINavigation aiNavigation;
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    private void Awake()
    {
        playerHealth = maxHealth;
    }

    // Update is called once per frame
    void Update()
    {
        Debug.Log("Player Health: " + playerHealth);
        playerHealth = Mathf.Clamp(playerHealth, 0, maxHealth);
    }

    public void TakeDamage(int damage)
    {
        playerHealth -= damage;
        if (playerHealth <= 0)
        {
            Debug.Log("Player has died.");
        }
    }

    public int GetHealth()
    {
        return playerHealth;
    }

    IEnumerator ResetDamage()
    {
        yield return new WaitForSeconds(3f);
        aiNavigation.canDealDamage = true;
        Debug.Log("Can be damage: " +  canBeDamaged);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            canBeDamaged = false;
            aiNavigation = collision.gameObject.GetComponent<AINavigation>();
            TakeDamage(aiNavigation.getDamageAmount());
            aiNavigation.canDealDamage = false;
            StartCoroutine(ResetDamage());
        }
    }
}
