using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DestroyDoorSpawn : MonoBehaviour
{
    private DoorSpawn dS;

    private void Start()
    {
        dS = FindAnyObjectByType<DoorSpawn>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("SpawnDoor"))
        {
            other.gameObject.tag = "DontSpawnDoor";
        }

        if (other.CompareTag("FrontDoor") || other.CompareTag("RightDoor") || other.CompareTag("LeftDoor") || other.CompareTag("BackDoor"))
        {
            gameObject.tag = "DoorHasSpawned";
        }

        if (other.CompareTag("DeathEnd") && gameObject.tag == "DoorHasSpawned")
        {
            other.gameObject.tag = "DeathEndDisable";
        }
    }
}
