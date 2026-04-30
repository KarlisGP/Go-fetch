using System.Collections;
using System.Collections.Generic;
using UnityEngine;

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerControllerX : MonoBehaviour
{
    public GameObject dogPrefab;

    // 1. Set the delay time (cooldown)
    private float fireRate = 1.0f; // Seconds between dogs
    private float nextFire = 0;    // The time when the player can shoot again

    // Update is called once per frame
    void Update()
    {
        // 2. Check if space is pressed AND if current time is greater than nextFire
        if (Input.GetKeyDown(KeyCode.Space) && Time.time > nextFire)
        {
            // 3. Update nextFire time (Current Time + the Delay)
            nextFire = Time.time + fireRate;

            Instantiate(dogPrefab, transform.position, dogPrefab.transform.rotation);
        }
    }
}