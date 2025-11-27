using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WaypointFollower : MonoBehaviour
{
    [SerializeField] GameObject[] waypoints;
    int currentWayponitIndex = 0;
    [SerializeField] float speed =2f;
    // Start is called before the first frame update
    
    // Update is called once per frame
    void Update()
    {
        if (Vector2.Distance(waypoints[currentWayponitIndex].transform.position, transform.position) < .1f)
        {
            currentWayponitIndex++;
            if (currentWayponitIndex >= waypoints.Length)
            {
                currentWayponitIndex=0;

            }
        }
        transform.position = Vector2.MoveTowards(transform.position,waypoints[currentWayponitIndex].transform.position,Time.deltaTime*speed);
    }
}
