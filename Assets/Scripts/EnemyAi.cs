using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UI;

[RequireComponent(typeof(NavMeshAgent))]

public class EnemyAi : MonoBehaviour
{
    private NavMeshAgent agent;
    private Transform playerT;
    private PlayerController playerC;
    private EnemyStates state;
    public Vector3 pos;
    [SerializeField] private EnemyStats eS;
    [SerializeField] private float attackRange = 2.0f;
    [SerializeField] private GameObject teleportPrefab;
    public float hp;
    private float maxHp;
    public float damage;
    [SerializeField] private Image hpBar;
    private DoorSpawn currentRoom;

    private float teleportDistance = 6f;
    private float teleportCooldown = 10f;
    private float lastTeleportTime;

    private bool isTeleporting;
    private bool isAttacking;

    private bool isLevel3;

    private Animator anim;

    private float lastAttackSoundTime;
    private float attackSoundCooldown = 5f;

    private float lastDeathSoundTime;
    private float deathSoundCooldown = 5f;

    public void SetCurrentRoom(DoorSpawn a)
    {
        currentRoom = a;
    }

    private void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        anim = GetComponent<Animator>();
        playerT = FindAnyObjectByType<PlayerController>().transform;
        playerC = FindAnyObjectByType<PlayerController>();
        LevelUp();
    }

    private void LevelUp()
    {
        switch (playerC.countRoom)
        {
            case 1:
                hp = eS.hp;
                agent.speed = eS.speed;
                damage = eS.damage;
                break;
            case 2:
                hp = 55f;
                agent.speed = 3.5f;
                damage = 10;
                break;
            case 3:
                isLevel3 = true;
                hp = 55f;
                agent.speed = 3.5f;
                damage = 10;
                break;
            case 4:
                isLevel3 = true;
                hp = 60f;
                agent.speed = 4f;
                damage = 13;
                break;
            case 5:
                isLevel3 = true;
                hp = 65f;
                agent.speed = 4.5f;
                damage = 16;
                break;

            default:
                isLevel3 = true;
                hp = eS.hp;
                agent.speed = eS.speed;
                damage = eS.damage;
                break;
        }
        maxHp = hp;
    }

    public void StartAttack()
    {
        state = EnemyStates.Attack;        
    }

    private void Update()
    {
        hpBar.fillAmount = Mathf.Clamp01(hp / maxHp);

        if (state == EnemyStates.Attack)
        {
            float distanceToPlayer = Vector3.Distance(transform.position, playerT.position);

            if (isLevel3 && Time.time > lastTeleportTime + teleportCooldown && !isAttacking && !isTeleporting)
            {
                if (distanceToPlayer > teleportDistance)
                {
                    agent.ResetPath();
                    anim.SetBool("Run", false);                  
                    TeleportToPlayer();
                    lastTeleportTime = Time.time;
                }
            }
            else if (distanceToPlayer > attackRange && hp > 0 && !isTeleporting)
            {
                isAttacking = false;
                agent.SetDestination(playerT.position);

                if (Time.time > lastAttackSoundTime + attackSoundCooldown)
                {
                    AudioManager.Instance.PlayMelee();
                    lastAttackSoundTime = Time.time;
                }

                anim.SetBool("Run", true);
                anim.SetBool("Teleport", false);
            }
            else
            {
                isAttacking = true;
                agent.ResetPath();
                anim.SetBool("Run", false);
                anim.SetBool("Teleport", false);
            }
        }

        if(hp <= 0)
        {
            GameObject damageRadius = gameObject.transform.GetChild(1).gameObject;
            damageRadius.SetActive(false);         
            EnemyDestroy();
        }
    }

    private void TeleportToPlayer()
    {
        StartCoroutine(TeleportDestroy());
    }

    private IEnumerator TeleportDestroy()
    {
        isTeleporting = true;
        Vector3 teleportEffectPosition = transform.position + new Vector3(0, 2, 0);
        AudioManager.Instance.PlayTeleport();
        var teleportP = Instantiate(teleportPrefab, teleportEffectPosition, gameObject.transform.rotation);
        anim.SetBool("Teleport", true);
        yield return new WaitForSeconds(2);
        Vector3 teleportPosition = playerT.position;
        teleportPosition.y = transform.position.y;

        Vector3 directionFromPlayer = (transform.position - playerT.position).normalized;

        transform.position = teleportPosition + directionFromPlayer * 2f;
        Destroy(teleportP);

        isTeleporting = false;

        anim.SetBool("Teleport", false);
    }

    private void EnemyDestroy()
    {       
        currentRoom.SetLastEnemyPosition(transform.position);       
        StartCoroutine(EnemyDeath());
    }

    private IEnumerator EnemyDeath()
    {
        anim.SetBool("Death", true);
        if (Time.time > lastDeathSoundTime + deathSoundCooldown)
        {
            AudioManager.Instance.PlayDeathMelee();
            lastDeathSoundTime = Time.time;
        }
        yield return new WaitForSeconds(2f);
        Destroy(gameObject);
    }

    public enum EnemyStates
    {
        Stay,
        Attack      
    }
}

