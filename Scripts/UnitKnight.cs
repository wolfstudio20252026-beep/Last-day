using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class UnitKnight : Unit
{
    public float searchRadius = 20f;
    public LayerMask targetLayer;
    public float damage;


    private void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        anim = GetComponent<Animator>();
        agent.speed = speed;
    }

    private void Update()
    {
        if (anim != null)
            Anim();

        if (FindNearest() != null)
            agent.SetDestination(FindNearest().position);

    }

    public Transform FindNearest()
    {
        Collider[] colliders = Physics.OverlapSphere(transform.position, searchRadius, targetLayer);

        Transform nearestTarget = null;
        float minSquareDistance = Mathf.Infinity;

        foreach (Collider col in colliders)
        {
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
