using UnityEngine;

[RequireComponent(typeof(Collider))]
public class RoadBorder : MonoBehaviour
{
    void Reset()
    {
        Collider borderCollider = GetComponent<Collider>();
        if (borderCollider != null)
        {
            borderCollider.isTrigger = true;
        }

        gameObject.tag = "RoadBorder";
    }
}
