using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LightningBoltControl : MonoBehaviour
{
    private float damage;
    private PlayerController playerC;

    private void Start()
    {
        playerC = FindAnyObjectByType<PlayerController>();
        damage = playerC.lightninStrikeDamage;
    }

    private void OnTriggerEnter(Collider other)
    {
        switch (other.gameObject.layer)
        {
            case int layer when layer == LayerMask.NameToLayer("Range"):
                RangedEnemyAi rE = other.gameObject.GetComponent<RangedEnemyAi>();
                if (rE != null)
                {
                    rE.StartAttack();
                    rE.hp -= damage;
                }
                break;

            case int layer when layer == LayerMask.NameToLayer("Melee"):
                EnemyAi eA = other.gameObject.GetComponent<EnemyAi>();
                if (eA != null)
                {
                    eA.StartAttack();
                    eA.hp -= damage;
                }
                break;

            case int layer when layer == LayerMask.NameToLayer("Boss"):
                BossAi bA = other.gameObject.GetComponent<BossAi>();
                if (bA != null)
                {
                    bA.StartAttack();
                    bA.hp -= damage;
                }
                break;
        }
        StartCoroutine(DestroyLightning());
    }

    private IEnumerator DestroyLightning()
    {
        yield return new WaitForSeconds(3f);
        Destroy(gameObject);
    }
}
