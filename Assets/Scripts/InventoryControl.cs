using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class InventoryControl : MonoBehaviour
{
    [SerializeField] private Image[] inventorySlots;
    [SerializeField] private Sprite defaultSprite;
    [SerializeField] private TextMeshProUGUI[] itemCounts; 
    private int[] itemQuantities; 
    private PlayerController playerC;
    [SerializeField] private TextMeshProUGUI extraHpText;
    private int extraHp;

    private void Start()
    {
        playerC = FindAnyObjectByType<PlayerController>();
        itemQuantities = new int[inventorySlots.Length]; 
    }

    public void AddItem(Sprite itemSprite)
    {
        for (int i = 0; i < inventorySlots.Length; i++)
        {
            if (inventorySlots[i].sprite == itemSprite)
            {
                itemQuantities[i]++;
                itemCounts[i].text = itemQuantities[i].ToString();
                return;
            }
        }

        for (int i = 0; i < inventorySlots.Length; i++)
        {
            if (inventorySlots[i].sprite == defaultSprite)
            {
                inventorySlots[i].sprite = itemSprite;
                inventorySlots[i].color = Color.white;
                itemQuantities[i] = 1;
                itemCounts[i].text = itemQuantities[i].ToString();
                return;
            }
        }
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Z))
        {
            CheckSlot(0);
        }

        if (Input.GetKeyDown(KeyCode.X))
        {
            CheckSlot(1);
        }

        if (Input.GetKeyDown(KeyCode.C))
        {
            CheckSlot(2);
        }

        if (Input.GetKeyDown(KeyCode.V))
        {
            CheckSlot(3);
        }
    }

    private void CheckSlot(int slotIndex)
    {
        if (slotIndex >= 0 && slotIndex < inventorySlots.Length)
        {
            Sprite currentSprite = inventorySlots[slotIndex].sprite;

            if (currentSprite != defaultSprite)
            {
                switch (currentSprite.name)
                {
                    case "StaminaFlask":
                        AudioManager.Instance.PlayPotion();
                        playerC.currentStamina += 80;
                        if(playerC.currentStamina > playerC.stamina)
                        {
                            playerC.currentStamina = playerC.stamina;
                        }
                        UseItemInSlot(slotIndex);
                        break;

                    case "ManaFlask":
                        AudioManager.Instance.PlayPotion();
                        playerC.currentMana += 250;
                        if (playerC.currentMana > playerC.mana)
                        {
                            playerC.currentMana = playerC.mana;
                        }
                        UseItemInSlot(slotIndex);
                        break;

                    case "HealFlask":
                        AudioManager.Instance.PlayPotion();
                        playerC.hp += 35;
                        if (playerC.hp > playerC.maxHp)
                        {
                            playerC.hp = playerC.maxHp;
                        }
                        UseItemInSlot(slotIndex);
                        break;
                    case "SuperFlask":
                        AudioManager.Instance.PlayPotion();
                        playerC.hp = playerC.maxHp;
                        playerC.currentMana = playerC.mana;
                        playerC.currentStamina = playerC.stamina;
                        UseItemInSlot(slotIndex);
                        break;
                    case "HpPendant":
                        AudioManager.Instance.PlayUsePendant();
                        playerC.maxHp += 30;
                        extraHp += 30;
                        extraHpText.text = $"+{extraHp}";
                        UseItemInSlot(slotIndex);
                        break;

                    default:
                        print("Unknown item");
                        break;
                }
            }
        }
    }

    private void UseItemInSlot(int slotIndex)
    {
        itemQuantities[slotIndex]--;
        itemCounts[slotIndex].text = itemQuantities[slotIndex] > 0 ? itemQuantities[slotIndex].ToString() : "";

        if (itemQuantities[slotIndex] <= 0)
        {
            ClearSlot(slotIndex);
        }
    }

    private void ClearSlot(int slotIndex)
    {
        inventorySlots[slotIndex].sprite = defaultSprite;
        itemQuantities[slotIndex] = 0;
        itemCounts[slotIndex].text = "";
    }
}