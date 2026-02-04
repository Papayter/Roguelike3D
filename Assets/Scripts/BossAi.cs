using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UI;

public class BossAi : MonoBehaviour
{
    private NavMeshAgent agent;
    private Transform playerT;
    private PlayerController playerC;
    private EnemyStates state;
    public Vector3 pos;
    [SerializeField] private EnemyStats eS;
    [SerializeField] private float attackRange = 5f;
    [SerializeField] private float attackRangeShoot = 10f;
    public float hp;
    [SerializeField] private Image hpBar;
    private DoorSpawn currentRoom;

    [SerializeField] private float AttacksCooldown = 1f;
    private float lastAttackTime;
    [SerializeField] private GameObject projectilePrefab;
    [SerializeField] private Transform projectileSpawnPoint;

    [SerializeField] private GameObject fireBallPrefab;
    [SerializeField] private GameObject explosionPrefab;

    [SerializeField] private float spawnRadius = 5f;
    [SerializeField] private float minSpawnTime = 5f; 
    [SerializeField] private float maxSpawnTime = 15f;

    [SerializeField] private float projectileSpeed = 0.5f;

    private Animator anim;

    private float lastDeathSoundTime;
    private float deathSoundCooldown = 5f;

    [SerializeField] private AudioSource source;

    public void SetCurrentRoom(DoorSpawn a)
    {
        currentRoom = a;
    }

    private void Start()
    {
        hp = eS.hp;
        agent = GetComponent<NavMeshAgent>();
        agent.speed = eS.speed;
        playerT = FindAnyObjectByType<PlayerController>().transform;
        playerC = FindAnyObjectByType<PlayerController>();

        anim = GetComponent<Animator>();

        StartCoroutine(SpawnFireball());
    }

    public void StartAttack()
    {
        state = EnemyStates.Attack;
    }

    public void StartShooting()
    {
        state = EnemyStates.Shooting;
    }

    private void Update()
    {
        hpBar.fillAmount = Mathf.Clamp01(hp / eS.hp);

        source.volume = PlayerPrefs.GetFloat("Music", 1f);

        if (playerC.hp <= 0)
            source.Stop();

        if (state == EnemyStates.Shooting && hp > 0 && playerC.hp > 0)
        {
            float animationSpeed = 2.2f / AttacksCooldown;
            anim.SetFloat("ShootingSpeed", animationSpeed); 
        }

        if (state == EnemyStates.Attack && hp > 15 && hp > 0)
        {
            float distanceToPlayer = Vector3.Distance(transform.position, playerT.position);

            if (distanceToPlayer > attackRange)
            {
                if(distanceToPlayer > attackRangeShoot)
                {
                    state = EnemyStates.Shooting;
                    anim.SetBool("Shoot", true);
                    anim.SetBool("Attack", false);
                    anim.SetBool("Walk", false);
                }
                else if (distanceToPlayer < attackRangeShoot)
                {
                    agent.SetDestination(playerT.position);
                    anim.SetBool("Walk", true);
                    anim.SetBool("Shoot", false);
                }
            }
            else
            {
                agent.ResetPath();

                anim.SetBool("Walk", false);
            }
        }
        else if(state == EnemyStates.Shooting && hp > 0)
        {
            float distanceToPlayer = Vector3.Distance(transform.position, playerT.position);

            if (distanceToPlayer < attackRangeShoot && hp > 15)
            {
                state = EnemyStates.Attack;
            }
            else
            {
                agent.ResetPath();

                Vector3 directionToPlayer = (playerT.position - transform.position).normalized;
                Quaternion lookRotation = Quaternion.LookRotation(new Vector3(directionToPlayer.x, 0, directionToPlayer.z));
                transform.rotation = Quaternion.Slerp(transform.rotation, lookRotation, Time.deltaTime * 5f);

                if (Time.time >= lastAttackTime + AttacksCooldown)
                {
                    Shooting();
                    lastAttackTime = Time.time;
                }
            }
        }

        if(hp <= 15)
        {
            state = EnemyStates.Shooting;
            anim.SetBool("Walk", false);
            anim.SetBool("Attack", false);
            projectileSpeed = 0.3f;
            AttacksCooldown = 0.5f;
        }

        if (hp <= 0)
        {
            source.Stop();
            EnemyDestroy();
        }
    }

    private void Shooting()
    {
        GameObject projectile = Instantiate(projectilePrefab, projectileSpawnPoint.position, Quaternion.identity);

        Vector3 targetPosition = playerT.position;

        AudioManager.Instance.PlayProjectileBoss();

        projectile.transform.DOMove(targetPosition, projectileSpeed).SetEase(Ease.Linear).OnComplete(() =>
        {
            Destroy(projectile);
        });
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
            AudioManager.Instance.PlayBossDeath();
            lastDeathSoundTime = Time.time;
        }
        yield return new WaitForSeconds(5f);
        AudioManager.Instance.PlayVictoryMusic();
        Destroy(gameObject);
    }

    private IEnumerator SpawnFireball()
    {
        while (hp > 0 && playerC.hp > 0)
        {
            float spawnTime = Random.Range(minSpawnTime, maxSpawnTime);
            yield return new WaitForSeconds(spawnTime);

            Vector3 randomDirection = Random.insideUnitSphere * spawnRadius;
            randomDirection += playerT.position;
            randomDirection.y = playerT.position.y;

            GameObject fireBall = Instantiate(fireBallPrefab, randomDirection, Quaternion.identity);

            yield return new WaitForSeconds(0.6f);

            GameObject explosion = Instantiate(explosionPrefab, randomDirection, Quaternion.identity);
            Destroy(fireBall);
            yield return new WaitForSeconds(0.5f);
            Destroy(explosion);
        }
    }

    public enum EnemyStates
    {
        Attack,
        Shooting
    }
}
