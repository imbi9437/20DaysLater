using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public static class NavExtensions
{
    public static Vector3 GetRandomNavmeshPos(this Vector3 center, float minDistance, float maxDistance)
    {
        Vector2 randomDir = Random.insideUnitCircle.normalized;
        float randomDistance = Random.Range(minDistance, maxDistance);
        
        Vector3 randomPos = center + new Vector3(randomDir.x,0,randomDir.y) * randomDistance;
        
        NavMesh.SamplePosition(randomPos, out NavMeshHit hit, 4f, NavMesh.AllAreas);
        
        return hit.position;
    }
}
