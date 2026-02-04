using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class LevelGeneration : MonoBehaviour
{
    [SerializeField] private GameObject[] room;
    [SerializeField] private GameObject bossRoom;
    [SerializeField] private float teleportDistance = 4f;
    private PlayerController playerC;
    private int previousRoomIndex = -1;

    private void Start()
    {
        playerC = FindAnyObjectByType<PlayerController>();
    }


    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("DeathEnd"))
        {
            other.gameObject.SetActive(false);
        }

        if (other.CompareTag("Player"))
        {
            AudioManager.Instance.PlayDoorOpen();
            playerC.countRoom++;
            if(playerC.countRoom != 1)
            playerC.isLevelUp = true;

            Vector3 forwardDirection = other.transform.forward;
            other.transform.position += forwardDirection * teleportDistance;

            Vector3 newPosition = transform.position;
            float offset = 16.8f;
            newPosition.y = 0;

            switch (gameObject.tag)
            {
                case "FrontDoor":
                    newPosition.x += offset;
                    break;
                case "BackDoor":
                    newPosition.x -= offset;
                    break;
                case "RightDoor":
                    newPosition.z -= offset;
                    break;
                case "LeftDoor":
                    newPosition.z += offset;
                    break;
            }

            var random = Random.Range(0, room.Length);
            while (random == previousRoomIndex)
            {
                random = Random.Range(0, room.Length);
            }
            previousRoomIndex = random;

            if (playerC.countRoom != 6)
            {
                Instantiate(room[random], newPosition, Quaternion.identity);
            }
            else
            {
                Instantiate(bossRoom, newPosition, Quaternion.identity);
            }
            Destroy(gameObject);
        }
    }
}
