using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ArmOverlapPrevention : MonoBehaviour
{
    public BoxCollider lCollider;
    public BoxCollider rCollider;

    void LateUpdate()
    {
        // Define the bounds of the overlap check
        Collider[] hitColliders = Physics.OverlapBox(lCollider.bounds.center, lCollider.bounds.extents, lCollider.transform.rotation);

        foreach (var hitCollider in hitColliders)
        {
            if (hitCollider != lCollider)
            {
                Debug.Log("Overlap with: " + hitCollider.name);
                ResolveOverlap(hitCollider);
            }
        }
    }

    void ResolveOverlap(Collider otherCollider)
    {
        if (otherCollider.name == "MaleHand_R");
        {
            // Implement your resolution logic, e.g., move the collider or adjust positions
            Vector3 direction = otherCollider.transform.position - lCollider.transform.position;
            direction.Normalize();
            otherCollider.transform.position += direction * Time.deltaTime;
        }
        
    }
}
