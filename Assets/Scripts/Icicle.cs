using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Icicle : MonoBehaviour
{
    private float damage;

    private PlayerController playerC;

    private void Start()
    {
        StartCoroutine(DestroyIcecle());
        playerC = FindAnyObjectByType<PlayerController>();
        damage = playerC.icicleDamage;
    }

    private void OnCollisionEnter(Collision collision)
    {
        switch (collision.gameObject.layer)
        {
            case int layer when layer == LayerMask.NameToLayer("Range"):
                RangedEnemyAi rE = collision.gameObject.GetComponent<RangedEnemyAi>();
                if (rE != null)
                {
                    rE.StartAttack();
                    rE.hp -= damage;
                    playerC.countDamage += damage;
                }
                break;

            case int layer when layer == LayerMask.NameToLayer("Melee"):
                EnemyAi eA = collision.gameObject.GetComponent<EnemyAi>();
                if (eA != null)
                {
                    eA.StartAttack();
                    eA.hp -= damage;
                    playerC.countDamage += damage;
                }
                break;

            case int layer when layer == LayerMask.NameToLayer("Boss"):
                BossAi bA = collision.gameObject.GetComponent<BossAi>();
                if (bA != null)
                {
                    bA.StartAttack();
                    bA.hp -= damage;
                    playerC.countDamage += damage;
                }
                break;
        }
        gameObject.transform.DOKill();
        Destroy(gameObject);
    }

    private IEnumerator DestroyIcecle()
    {
        yield return new WaitForSeconds(3f);
        Destroy(gameObject);
    }
}
