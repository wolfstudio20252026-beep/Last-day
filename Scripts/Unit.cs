using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;

public enum UnitType
{
    Knight,
    BigKnight,
    Mages,
}

public class Unit : MonoBehaviour
{
    public float health;
    public float speed;
    [HideInInspector] public bool setActive;

    [SerializeField] public UnitType type;

    protected NavMeshAgent agent;
    protected Animator anim;


    protected virtual void Anim()
    {
        bool isMoving = agent.velocity.magnitude > 1f;
        anim.SetBool("isRun", isMoving);
    }
}
