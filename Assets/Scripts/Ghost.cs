using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Ghost : MonoBehaviour
{
    private Transform target;
    private Transform player;
    private Animator animator;
    // Cache hash values
    private static readonly int idleState = Animator.StringToHash("Base Layer.idle");
    private static readonly int attackState = Animator.StringToHash("Base Layer.attack_shift");
    private static readonly int surprisedState = Animator.StringToHash("Base Layer.surprised");
    private static readonly int AttackTag = Animator.StringToHash("Attack");

    private float attackDistance = 3.0f;
    private bool isAttacking = false;

    void Start()
    {
        animator = this.GetComponent<Animator>();
        target = GameObject.Find("GolfBall").transform;
        player = GameObject.Find("Main Camera").transform;
    }

    void Update()
    {
        Vector3 direction = player.position - transform.position;
        direction.y = 0;

        if (direction != Vector3.zero)
        {
            Quaternion targetRotation = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * 2.0f);
        }
        
        // Check distance to player
        float distance = Vector3.Distance(transform.position, player.position);
        if (distance <= attackDistance)
        {
            if (!isAttacking)
            {
                isAttacking = true;
                Attack();
            }
        }
        else
        {
            isAttacking = false;
        }
    }


    private void OnTriggerEnter(Collider other)
    {
        if (other.transform == target)
        {
            SurpriseAttack();
        }
    }

    private void Attack()
    {
        if (!IsInAnimationState(attackState))
        {
            animator.CrossFade(attackState, 0.1f, 0, 0);
        }
    }

    private void SurpriseAttack()
    {
        if (!IsInAnimationState(surprisedState))
        {
            animator.CrossFade(surprisedState, 0.1f, 0, 0);
        }
    }

    private bool IsInAnimationState(int stateHash)
    {
        return animator.GetCurrentAnimatorStateInfo(0).fullPathHash == stateHash;
    }
}
