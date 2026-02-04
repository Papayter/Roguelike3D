using System;
using System.Collections;
using UnityEngine;

public class EnemyDamage : MonoBehaviour
{
    [SerializeField] private EnemyStats eS;
    private EnemyAi eA;
    private PlayerController playerC;
    private bool isDealingDamage;
    private Animator anim;

    private void Start()
    {
        playerC = FindAnyObjectByType<PlayerController>();
        anim = GetComponentInParent<Animator>();

        if (gameObject.layer == LayerMask.NameToLayer("Melee"))
            eA = FindAnyObjectByType<EnemyAi>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && !isDealingDamage)
        {
            StartCoroutine(DamageDelay());
        }
    }

    private void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("Player") && !isDealingDamage)
        {
            StartCoroutine(DamageDelay());
        }
    }

    private IEnumerator DamageDelay()
    {
        isDealingDamage = true;

        yield return new WaitForSeconds(1f);
        
        anim.SetTrigger("Attack");

        if (gameObject.layer == LayerMask.NameToLayer("Boss"))
        {
            AudioManager.Instance.PlayAttackBoss();
            if(!playerC.IsShield() || playerC.shield <= 0)
                playerC.hp -= eS.damage;
            else
                playerC.shield -= eS.damage;
        }
        else
        {
            AudioManager.Instance.PlayAttackMelee();
            if(!playerC.IsShield() || playerC.shield <= 0)
                playerC.hp -= eA.damage;
            else
                playerC.shield -= eA.damage;
        }

        yield return new WaitForSeconds(0.5f);

        isDealingDamage = false;
    }
}