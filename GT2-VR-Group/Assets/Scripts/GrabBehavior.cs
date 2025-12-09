using System.Collections;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Filtering;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class GrabBehavior : MonoBehaviour
{
    [SerializeField] private float durability = 3;
    [SerializeField] private float damageAmount;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.tag == "Enemy")
        {
            durability -= 1;
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (durability <= 0)
        {
            gameObject.GetComponent<XRGrabInteractable>().enabled = false;
            Destroy(gameObject);
        }
    }

    public float GetDamageAmount()
    {
        return damageAmount;
    }
}
