using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySpawn : MonoBehaviour
{
    [SerializeField] private GameObject[] enemyPrefab;
    [SerializeField] private GameObject bossPrefab;

    private PlayerController playerC;
    private float pos = 6;

    private void Start()
    {
        playerC = FindAnyObjectByType<PlayerController>();

        Vector3 objectPosition = transform.position;

        var random = Random.Range(3, 6);
        if(playerC.countRoom < 6)
        {
            for (int i = 0; i < random; i++)
            {
                var randomEnemy = Random.Range(0, enemyPrefab.Length);
                var enemy =
                Instantiate(enemyPrefab[randomEnemy], new Vector3(Random.Range(objectPosition.x + -pos, objectPosition.x + pos), 1.35f,
                    Random.Range(objectPosition.z + -pos, objectPosition.z + pos)), Quaternion.identity);

                if (enemy.layer == LayerMask.NameToLayer("Melee"))
                {
                    enemy.GetComponent<EnemyAi>().SetCurrentRoom(GetComponent<DoorSpawn>());
                }
                else if (enemy.layer == LayerMask.NameToLayer("Range"))
                {
                    enemy.GetComponent<RangedEnemyAi>().SetCurrentRoom(GetComponent<DoorSpawn>());
                }

            }
        }
        else 
        {
            var boss = Instantiate(bossPrefab, new Vector3(Random.Range(objectPosition.x + -pos, objectPosition.x + pos), 1.35f,
                Random.Range(objectPosition.z + -pos, objectPosition.z + pos)), Quaternion.identity);

            if (boss.layer == LayerMask.NameToLayer("Boss"))
            {
                boss.GetComponent<BossAi>().SetCurrentRoom(GetComponent<DoorSpawn>());
            }
        }
        
    }
}
