using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class AINavigation : MonoBehaviour
{
    [SerializeField] private NavMeshAgent agent;
    [SerializeField] private Transform activeTarget;
    public bool canMove = false;
    public bool canDealDamage = true;

    [SerializeField] private int damageAmount = 1;
    [SerializeField] private float health = 1;
    private GrabBehavior hitWeapon;
    private AudioSource audioSource;
    [SerializeField] AudioClip hurtSoundEffect;
    [SerializeField] AudioClip hitSoundEffect;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
    }

    [SerializeField] private GameObject deathParticle;
    IEnumerator stopMove()
    {
        yield return new WaitForSeconds(3.0f);
        canMove = true;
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
            if (canDealDamage)
            {
                audioSource.clip = hitSoundEffect;
                audioSource.Play();
                canMove = false;
                StartCoroutine(stopMove());
            }
        }

        if (collision.gameObject.tag == "Weapon")
        {
            audioSource.clip = hurtSoundEffect;
            audioSource.Play();
            hitWeapon = collision.gameObject.GetComponent<GrabBehavior>();
            health -= hitWeapon.GetDamageAmount();
            if (health <= 0)
            {
                Instantiate(deathParticle, transform.position, Quaternion.LookRotation(Vector3.up));
                Destroy(gameObject);
            }
        }
    }

    public int getDamageAmount()
    {
        if (canDealDamage)
        {
            return damageAmount;
        }
        return 0;
    }

}
