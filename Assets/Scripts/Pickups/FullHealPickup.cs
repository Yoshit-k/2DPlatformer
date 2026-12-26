using System.Collections;
using System.Collections.Generic;
using JetBrains.Annotations;
using UnityEngine;

public class NewBehaviourScript : MonoBehaviour
{
    public GameObject pickupEffect;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        
        if (collision.tag=="Player")
        {
           Health playerHealth = collision.gameObject.GetComponent<Health>();
            playerHealth.ReceiveHealing(playerHealth.maximumHealth);
            if (pickupEffect != null)
            {
                Instantiate(pickupEffect, transform.position,Quaternion.identity);
            }
            Destroy(this.gameObject);
        }
    }
}
