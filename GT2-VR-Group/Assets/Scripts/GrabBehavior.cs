using System.Collections;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Filtering;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class GrabBehavior : MonoBehaviour
{
    [SerializeField] private float durability = 3;
    [SerializeField] private float damageAmount;

    private AudioSource audioSource;
    [SerializeField] private AudioClip hitSoundEffect;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.tag == "Enemy")
        {
            audioSource.clip = hitSoundEffect;
            audioSource.Play();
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
