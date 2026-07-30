using Pathfinding;
using UnityEngine;


public class EnemyTargetFind : MonoBehaviour
{
    void Start()
    {
        //assign player transform for each monster when spawned
        GameObject player = GameObject.FindWithTag("Player");

        if (player != null)
        {
            GetComponent<AIDestinationSetter>().target = player.transform;
        }
    }
}
