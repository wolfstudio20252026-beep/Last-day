using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class Enemy : MonoBehaviour
{
    [Header("Settings")]
    public float health;
    public float damage;
    public float speed;
    public float radiusOnOverlap;
    public int price;

    [SerializeField] LayerMask layer;

    NavMeshAgent agent;
    Animator anim;
    Transform statue;
    Coroutine attackCoroutine;

    void Start()
    {
        anim = GetComponent<Animator>();
        agent = GetComponent<NavMeshAgent>();

        GameObject statueObj = GameObject.FindGameObjectWithTag("Statue");
        if (statueObj != null) statue = statueObj.transform;
    }

    private void Update()
    {
        Transform targetTransform = FindNearest();
        if (targetTransform != null && !agent.hasPath)
        {
            if (targetTransform.TryGetComponent<Unit>(out Unit targetUnit))
            {
                float distance = Vector3.Distance(transform.position, targetTransform.position);
                if (distance < 2f)
                {
                    agent.ResetPath();

                    if (attackCoroutine == null)
                    {
                        attackCoroutine = StartCoroutine(Attack(targetUnit));
                    }
                }
                else
                {
                    agent.SetDestination(targetTransform.position);
                    anim.SetBool("isStatue", true);

                    ResetAttack();
                }
            }
            else
            {
                ResetAttack();
            }
        }
        else
        {
            ResetAttack();

            if (!agent.hasPath && statue != null)
            {
                agent.SetDestination(statue.position);
                anim.SetBool("isStatue", true);
            }
        }
    }

    IEnumerator Attack(Unit player)
    {
        while (player != null && player.gameObject != null)
        {
            anim.SetTrigger("attack");

            player.health -= damage;

            if (player.health <= 0)
            {
                GameObject playerObj = player.gameObject;

                if (Camera.main != null && Camera.main.TryGetComponent<SelectController>(out var selectController))
                {
                    selectController.units.Remove(playerObj);
                }

                Destroy(playerObj);
                break;
            }

            yield return new WaitForSeconds(2f);
        }
        agent.SetDestination(statue.position);
        attackCoroutine = null;
    }

    private void ResetAttack()
    {
        if (attackCoroutine != null)
        {
            StopCoroutine(attackCoroutine);
            attackCoroutine = null;
        }
    }

    public Transform FindNearest()
    {
        Collider[] colliders = Physics.OverlapSphere(transform.position, radiusOnOverlap, layer);

        Transform nearestTarget = null;
        float minSquareDistance = Mathf.Infinity;

        foreach (Collider col in colliders)
        {
            if (col == null) continue;

            Vector3 direction = col.transform.position - transform.position;
            float squareDistance = direction.sqrMagnitude;

            if (squareDistance < minSquareDistance)
            {
                minSquareDistance = squareDistance;
                nearestTarget = col.transform;
            }
        }

        return nearestTarget;
    }
}
