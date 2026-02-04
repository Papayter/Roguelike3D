using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements.Experimental;

public class AggroRadius : MonoBehaviour
{
    private EnemyAi eA;
    private RangedEnemyAi rE;

    private void Start()
    {
        if(gameObject.layer == LayerMask.NameToLayer("Range"))
        {
            rE = GetComponentInParent<RangedEnemyAi>();

        }
        else if(gameObject.layer == LayerMask.NameToLayer("Melee"))
        {
            eA = GetComponentInParent<EnemyAi>();
        }    
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (gameObject.layer == LayerMask.NameToLayer("Range"))
            {
                rE.StartAttack();

            }
            else if (gameObject.layer == LayerMask.NameToLayer("Melee"))
            {
                eA.StartAttack();
            }
        }
    }
}
