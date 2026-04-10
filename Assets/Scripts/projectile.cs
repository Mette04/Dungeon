using UnityEngine;

public class projectile : MonoBehaviour
{
    [SerializeField] Transform hit;
    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player"))
        {
            Transform hitClone = Instantiate(hit, transform);
            Destroy(hitClone.gameObject, 2);
            hitClone.parent = null;
            Destroy(gameObject);
        }
    }
}
