using JetBrains.Annotations;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ChestControl : MonoBehaviour
{
    [SerializeField] private GameObject chestWindow;
    [SerializeField] private Image[] chestSlots;
    [SerializeField] private Sprite defaultSprite;
    [SerializeField] private List<Sprite> items;
    [SerializeField] private Sprite superFlask;
    private InventoryControl inventoryControl;
    private PlayerController playerC;

    private void Start()
    {
        inventoryControl = FindAnyObjectByType<InventoryControl>();
        playerC = FindAnyObjectByType<PlayerController>();
        SpawnItems();
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            AudioManager.Instance.PlayChestOpen();
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            chestWindow.SetActive(true);
            MenuControl.isMenuActive = true;
        }
    }

    private void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            AudioManager.Instance.PlayChestClose();
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
            chestWindow.SetActive(false);
            MenuControl.isMenuActive = false;
        }
    }

    private void SpawnItems()
    {
        if(playerC.countRoom == 5)
        {
            int randomChestSlot = Random.Range(0, chestSlots.Length);

            if (chestSlots[randomChestSlot].sprite == defaultSprite)
            {
                int randomItem = Random.Range(0, items.Count);

                chestSlots[randomChestSlot].sprite = superFlask;
                chestSlots[randomChestSlot].color = Color.white;
                Button button = chestSlots[randomChestSlot].GetComponent<Button>();


                button.onClick.AddListener(() => PickUpItem(randomItem, randomChestSlot));
            }
        }
        else
        {
            for (int i = 0; i < chestSlots.Length; i++)
            {
                int randomCount = Random.Range(2, 4);
                int randomChestSlot = Random.Range(0, chestSlots.Length);
                if (i < randomCount)
                {
                    int randomItem = Random.Range(0, items.Count);
                    if (chestSlots[randomChestSlot].sprite == defaultSprite)
                    {
                        chestSlots[randomChestSlot].sprite = items[randomItem];
                        chestSlots[randomChestSlot].color = Color.white;
                        Button button = chestSlots[randomChestSlot].GetComponent<Button>();


                        button.onClick.AddListener(() => PickUpItem(randomItem, randomChestSlot));
                    }
                }
            }
        }       
    }

    private void PickUpItem(int index, int indexChestSlot)
    {
        if (index < items.Count && playerC.countRoom != 5)
        {
            Sprite item = items[index];
            inventoryControl.AddItem(item);
            chestSlots[indexChestSlot].enabled = false;
        }
        else if (playerC.countRoom == 5)
        {
            Sprite item = superFlask;
            inventoryControl.AddItem(item);
            chestSlots[indexChestSlot].enabled = false;
        }
    }
}
