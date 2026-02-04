using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Projectile : MonoBehaviour
{
    [SerializeField] private EnemyStats eS;
    private PlayerController playerC;
    private RangedEnemyAi rE;

    private void Start()
    {
        playerC = FindAnyObjectByType<PlayerController>();
        if (gameObject.layer == LayerMask.NameToLayer("Range"))
            rE = FindAnyObjectByType<RangedEnemyAi>();
        StartCoroutine(ProjectileDestroy());      
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            if (gameObject.layer == LayerMask.NameToLayer("Range"))
            {
                if(!playerC.IsShield() || playerC.shield <= 0)
                    playerC.hp -= rE.damage;
                else
                    playerC.shield -= rE.damage;
            }
            else if (gameObject.layer == LayerMask.NameToLayer("Boss"))
            {
                if(!playerC.IsShield() || playerC.shield <= 0)
                    playerC.hp -= eS.damage;
                else
                    playerC.shield -= eS.damage;
            }
        }
    }

    private IEnumerator ProjectileDestroy()
    {
        yield return new WaitForSeconds(3f);
        Destroy(gameObject);
    }
}
