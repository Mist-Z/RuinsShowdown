using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Animations;
using XLua;
[Hotfix]
public class MonsterAI : MonoBehaviour
{
    private Animator animator;
    private NavMeshAgent agent;
    public float chaseRange = 12f;
    public float attackRange = 4f;
    public GameObject player;
    private bool isDamage = false;
    [CSharpCallLua]
    private void Start()
    {
        animator = GetComponent<Animator>();
        agent = GetComponent<NavMeshAgent>();
        player = FindObjectOfType<CharaterMove>().gameObject;
    }
    [CSharpCallLua]
    private void Update()
    {
        if(player)
        {
            float distanceToPlayer = Vector3.Distance(transform.position, player.transform.position);
            OnPursue(distanceToPlayer);
            OnAttack(distanceToPlayer);
        }
    }
    [CSharpCallLua]
    public void OnDamage()
    {
        //animator.Play("Take Damage");
        //agent.SetDestination(transform.position);
        //Invoke("WaitDamage", 1f);
    }
    [CSharpCallLua]
    private void WaitDamage()
    {
        //isDamage = false;
    }
    [CSharpCallLua]
    public void OnDeath()
    {
        //animator.Play("Die");
        //Destroy(this);
        //TraiingManager.instance.IsGameOver = true;
    }
    [CSharpCallLua]
    private void OnPursue(float distance)
    {
        //if (distance < chaseRange && distance > attackRange && !isDamage)
        //{
        //    agent.isStopped = false;
        //    agent.SetDestination(player.transform.position);
        //    animator.SetBool("isWalk", true);
        //}
    }
    [CSharpCallLua] 
    private void OnAttack(float distance)
    {
        //if(distance < attackRange && !isDamage)
        //{
        //    agent.isStopped = true;
        //    agent.SetDestination(transform.position);
        //    animator.Play("Projectile Attack");
        //}
    }
}
