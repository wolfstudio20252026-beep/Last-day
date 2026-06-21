using UnityEngine;

public class StatueandTowerEnemy : MonoBehaviour
{
    [SerializeField] float radius = 10f;
    CreateMap map;

    
    void Start()
    {
        Collider[] hitColliders = Physics.OverlapSphere(transform.position, radius);
        foreach (var hitCollider in hitColliders)
        {
            if (hitCollider.gameObject.CompareTag("Decor"))
            {
                Destroy(hitCollider.gameObject);
            }
        }
    }
}
