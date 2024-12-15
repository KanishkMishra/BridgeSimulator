using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LookAtPlayer : MonoBehaviour
{
    // This script position pop-up menus infront of the player
    public GameObject player;
    public float targetDistance = 0.7f;
    float currentDistance;


    // Update is called once per frame
    void Update()
    {
        transform.LookAt(player.transform.position);
        transform.Rotate(Vector3.up, -180);
        currentDistance = Vector3.Distance(transform.position, player.transform.position);
        if (currentDistance > targetDistance)
        {
            transform.position = Vector3.MoveTowards(transform.position, player.transform.position, currentDistance - targetDistance);
        }
    }
}
