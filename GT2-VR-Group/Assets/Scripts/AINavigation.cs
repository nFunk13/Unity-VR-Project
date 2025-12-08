using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class AINavigation : MonoBehaviour
{
    [SerializeField] private NavMeshAgent agent;
    [SerializeField] private Transform activeTarget;
    private bool canMove = false;
    private bool canDealDamage = true;

    [SerializeField] private int damageAmount = 1;
    [SerializeField] private float health = 1;
    private GrabBehavior hitWeapon;
    IEnumerator stopMove()
    {
        yield return new WaitForSeconds(3.0f);
        canMove = true;
        canDealDamage = true;
    }

    public void SetCanMove(bool value)
    {
        canMove = value;
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if (canMove)
        {
            agent.SetDestination(activeTarget.position);
        }        
    }

    public void setHealth(int damageAmount)
    {
        health -= damageAmount;
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.tag == "Player" && canDealDamage)
        {
            Debug.Log("Hit");
            canMove = false;
            canDealDamage = false;
            StartCoroutine(stopMove());
        }

        if (collision.gameObject.tag == "Weapon")
        {
            hitWeapon = collision.gameObject.GetComponent<GrabBehavior>();
            health -= hitWeapon.GetDamageAmount();
            if (health <= 0)
            {
                Destroy(gameObject);
            }
        }
    }

    public int getDamageAmount()
    {
        return damageAmount;
    }

}
