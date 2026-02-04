using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Explosion : MonoBehaviour
{
    private float damage;
    private PlayerController playerC;

    private void Start()
    {
        playerC = FindAnyObjectByType<PlayerController>();
        damage = playerC.fireBallDamage;
    }

    private void OnTriggerEnter(Collider other)
    {
        switch (other.gameObject.layer)
        {
            case int layer when layer == LayerMask.NameToLayer("Range"):
                RangedEnemyAi rE = other.gameObject.GetComponent<RangedEnemyAi>();
                if (rE != null && gameObject.CompareTag("PlayerExplosion"))
                {
                    rE.StartAttack();
                    rE.hp -= damage;
                    playerC.countDamage += damage;
                }
                break;

            case int layer when layer == LayerMask.NameToLayer("Melee"):
                EnemyAi eA = other.gameObject.GetComponent<EnemyAi>();
                if (eA != null && gameObject.CompareTag("PlayerExplosion"))
                {
                    eA.StartAttack();
                    eA.hp -= damage;
                    playerC.countDamage += damage;
                }
                break;

            case int layer when layer == LayerMask.NameToLayer("Boss"):
                BossAi bA = other.gameObject.GetComponent<BossAi>();
                if (bA != null)
                {
                    bA.StartAttack();
                    bA.hp -= damage;
                    playerC.countDamage += damage;
                }
                break;

            case int layer when layer == LayerMask.NameToLayer("Player"):
                if(!playerC.IsShield() || playerC.shield <= 0)
                    playerC.hp -= damage;
                else
                    playerC.shield -= damage;
                break;
        }

        StartCoroutine(DestroyExplosion());
    }

    private IEnumerator DestroyExplosion()
    {
        yield return new WaitForSeconds(0.5f);
        Destroy(gameObject);
    }
}
