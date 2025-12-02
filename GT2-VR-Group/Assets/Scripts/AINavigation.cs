using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class AINavigation : MonoBehaviour
{
    [SerializeField] private NavMeshAgent agent;
    [SerializeField] private Transform activeTarget;
    private bool canMove = true;

    [SerializeField] private int damageAmount = 1;
    IEnumerator stopMove()
    {
        yield return new WaitForSeconds(3.0f);
        canMove = true;
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if (canMove)
        {
            agent.SetDestination(activeTarget.position);
        }        
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            Debug.Log("Hit");
            canMove = false;
            StartCoroutine(stopMove());
        }
    }

    public int getDamageAmount()
    {
        return damageAmount;
    }

}
