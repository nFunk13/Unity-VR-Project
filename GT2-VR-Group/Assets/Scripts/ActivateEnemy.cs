using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

public class ActivateEnemy : MonoBehaviour
{
    [SerializeField] private List<GameObject> enemyList = new List<GameObject>();
    private AINavigation enemyNav;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    void AwakenEnemies()
    {
        foreach (GameObject enemy in enemyList)
        {
            enemyNav = enemy.GetComponent<AINavigation>();
            enemyNav.SetCanMove(true);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            AwakenEnemies();
            gameObject.SetActive(false);
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
