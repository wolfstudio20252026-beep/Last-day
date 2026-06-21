using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class UnitKnight : Unit
{
    public float searchRadius = 20f;
    public LayerMask targetLayer;
    public float damage;

    Coroutine attackCoroutine;

    private void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        anim = GetComponent<Animator>();
        agent.speed = speed;
    }

    private void Update()
    {
        Transform enemyTransform = FindNearest();

        if (enemyTransform != null)
        {
            if (enemyTransform.TryGetComponent<Enemy>(out Enemy enemyScript))
            {
                float distance = Vector3.Distance(enemyTransform.position, transform.position);

                if (distance < 2f)
                {
                    agent.ResetPath();

                    if (attackCoroutine == null)
                    {
                        attackCoroutine = StartCoroutine(Attack(enemyScript));
                    }
                }
                else
                {
                    agent.SetDestination(enemyTransform.position);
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
        }

        if (anim != null)
            Anim();
    }

    IEnumerator Attack(Enemy enemy)
    {
        while (enemy != null && enemy.gameObject != null)
        {
            anim.SetTrigger("attack");

            enemy.health -= damage;

            if (enemy.health <= 0)
            {
                Destroy(enemy.gameObject);
                UIManager.money += enemy.price;
                break;
            }

            yield return new WaitForSeconds(2f);
        }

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
        Collider[] colliders = Physics.OverlapSphere(transform.position, searchRadius, targetLayer);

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

    protected override void Anim()
    {
        base.Anim();
    }
}
