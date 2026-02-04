using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class DoorSpawn : MonoBehaviour
{
    private Transform[] spawnDoors;
    [SerializeField] private GameObject[] doorsPrefab;
    [SerializeField] private GameObject chestPrefab;
    [SerializeField] private GameObject portalPrefab;
    private PlayerController playerC;
    private Vector3 posEnemy;
    private bool doorSpawned;
    private bool portalSpawned;

    private void Start()
    {
        playerC = FindAnyObjectByType<PlayerController>();
    }

    public void SetLastEnemyPosition(Vector3 position)
    {
        posEnemy = position;
        posEnemy.y = 0.96f;
    }

    private void Update()
    {
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
        GameObject[] deathEnd = GameObject.FindGameObjectsWithTag("DeathEndDisable");

        if (enemies.Length == 0 && !doorSpawned)
        {
            if (playerC.countRoom != 0 && playerC.countRoom != 6)
            {
                Instantiate(chestPrefab, posEnemy, Quaternion.identity);
            }

            if (playerC.countRoom == 6 && !portalSpawned)
            {
                Instantiate(portalPrefab, posEnemy, Quaternion.identity);
                portalSpawned = true;
            }
            
            if (playerC.countRoom != 6)
            {
                SpawnDoor();

                doorSpawned = true;
                for (int i = 0; i < deathEnd.Length; i++)
                {
                    deathEnd[i].SetActive(false);
                }
            }
        }     
    }

    private void SpawnDoor()
    {
        bool isActive = true;
        int index = 0;
        int index2 = 0;

        spawnDoors = new Transform[transform.childCount];
        for (int i = 0; i < transform.childCount; i++)
        {
            spawnDoors[i] = transform.GetChild(i);
        }

        for (int i = 0; i < spawnDoors.Length; i++)
        {
            if (spawnDoors[i].tag == "DontSpawnDoor" || spawnDoors[i].tag == "DoorHasSpawned")
            {
                if (index == 0)
                    index = i;
                else
                    index2 = i;
            }
        }

        while (isActive)
        {
            var random = Random.Range(0, doorsPrefab.Length);
            var random2 = Random.Range(0, doorsPrefab.Length);

            if (random == random2 || random == index || random2 == index || random == index2 || random2 == index2)
                continue;
            else
            {
                Instantiate(doorsPrefab[random], spawnDoors[random].position, doorsPrefab[random].transform.rotation);
                Instantiate(doorsPrefab[random2], spawnDoors[random2].position, doorsPrefab[random2].transform.rotation);

                isActive = false;
            }
        }
    }
}
