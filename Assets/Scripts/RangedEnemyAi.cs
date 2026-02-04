using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UI;

[RequireComponent(typeof(NavMeshAgent))]

public class RangedEnemyAi : MonoBehaviour
{
    private NavMeshAgent agent;
    private Transform playerT;
    private PlayerController playerC;
    private EnemyStates state;
    [SerializeField] private EnemyStats eS;
    [SerializeField] private float attackRange = 10.0f;
    [SerializeField] private float retreatDistance = 3.0f; 
    [SerializeField] private GameObject projectilePrefab;
    [SerializeField] private GameObject fireBallPrefab;
    [SerializeField] private GameObject explosionPrefab;
    [SerializeField] private Transform projectileSpawnPoint;
    [SerializeField] private Transform shootPoint;
    [SerializeField] private float AttacksCooldown = 1.5f;   
    private float attackDelay = 1.5f;
    public float hp;
    private float maxHp;
    [SerializeField] private Image hpBar;
    private DoorSpawn currentRoom;

    private float lastAttackTime;

    public float damage;

    private bool isLevel3;

    private Animator anim;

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
                hp = 40f;
                agent.speed = 5.5f;
                damage = 12;
                break;
            case 3:
                isLevel3 = true;
                hp = 45f;
                agent.speed = 6f;
                damage = 12;
                break;
            case 4:
                isLevel3 = true;
                hp = 50f;
                agent.speed = 6.5f;
                damage = 14;
                break;
            case 5:
                isLevel3 = true;
                hp = 55f;
                agent.speed = 7f;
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

        if (state == EnemyStates.Attack && hp > 0)
        {
            float distanceToPlayer = Vector3.Distance(transform.position, playerT.position);

            if (distanceToPlayer < retreatDistance)
            {
                RetreatFromPlayer();
            }
            else if (distanceToPlayer > attackRange)
            {
                agent.SetDestination(playerT.position);
            }
            else
            {
                agent.ResetPath();

                Vector3 directionToPlayer = (playerT.position - transform.position).normalized;
                Quaternion lookRotation = Quaternion.LookRotation(new Vector3(directionToPlayer.x, 0, directionToPlayer.z));
                transform.rotation = Quaternion.Slerp(transform.rotation, lookRotation, Time.deltaTime * 5f);

                if (Time.time >= lastAttackTime + AttacksCooldown)
                {
                    StartCoroutine(PerformAttackWithDelay());
                    lastAttackTime = Time.time;
                }
            }
        }

        if (hp <= 0)
        {
            EnemyDestroy();
        }
    }

    private IEnumerator PerformAttackWithDelay()
    {
        yield return new WaitForSeconds(attackDelay); 
        Attack();
        StartCoroutine(DelayedFireBall());
    }

    private IEnumerator DelayedFireBall()
    {
        yield return new WaitForSeconds(1f); 
        if (isLevel3)
        {
            FireBall();
        }
    }

    private void EnemyDestroy()
    {
        currentRoom.SetLastEnemyPosition(transform.position);
        StartCoroutine(EnemyDeath());
    }

    private IEnumerator EnemyDeath()
    {
        agent.ResetPath();
        anim.SetBool("Death", true);
        if (Time.time > lastDeathSoundTime + deathSoundCooldown)
        {
            AudioManager.Instance.PlayDeathRange();
            lastDeathSoundTime = Time.time;
        }
        yield return new WaitForSeconds(3.5f);
        Destroy(gameObject);
    }

    private void RetreatFromPlayer()
    {
        Vector3 directionAwayFromPlayer = (transform.position - playerT.position).normalized;

        Vector3 retreatPosition = transform.position + directionAwayFromPlayer * retreatDistance;
        agent.SetDestination(retreatPosition);
    }

    private void FireBall()
    {
        GameObject fireBall = Instantiate(fireBallPrefab, shootPoint.position, shootPoint.rotation);
        fireBall.tag = "EnemyFireBall";
        Vector3 targetPosition = playerT.position;
        fireBall.transform.DOMove(targetPosition, 1f).OnComplete(() =>
        {
            Instantiate(explosionPrefab, fireBall.transform.position, Quaternion.identity);
            Destroy(fireBall);
        });
    }

    private void Attack()
    {
        AudioManager.Instance.PlayProjectileRange();
        GameObject projectile = Instantiate(projectilePrefab, projectileSpawnPoint.position, Quaternion.identity);
        Rigidbody rb = projectile.GetComponent<Rigidbody>();
        rb.velocity = (playerT.position - projectileSpawnPoint.position).normalized * 20;
    }

    public enum EnemyStates
    {
        Stay,
        Attack
    }
}

