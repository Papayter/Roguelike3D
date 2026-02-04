using DG.Tweening;
using NaughtyAttributes;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PlayerController : MonoBehaviour
{
    public int countRoom;
    public bool isLevelUp;

    private bool isSelecting;

    [SerializeField] private float moveSpeed = 3f;
    [SerializeField] private float jumpForce = 5f;
    public float maxShield = 150;
    public float shield;
    public float maxHp = 100f;
    public float hp;
    public float mana = 1000f;
    public float stamina = 150f;
    public float currentStamina;
    private float staminaRegen = 10f;
    public float currentMana;
    public int manaRegen = 10; 
    private float regenCooldown = 0.5f;
    private float nextRegenTime;

    [Foldout("Bars")]
    [SerializeField] private Image hpBar;
    [Foldout("Bars")]
    [SerializeField] private Image manaBar;
    [Foldout("Bars")]
    [SerializeField] private Image staminaBar;
    [Foldout("Bars")] 
    [SerializeField] private Image shieldBar;
    [Foldout("Bars")]
    [SerializeField] private Image attackBar;
    [SerializeField] private Image ultimate;
    [SerializeField] private GameObject loseWindow;
    [SerializeField] private GameObject shieldBarGO;
    private Rigidbody rb;
    private bool isGrounded;

    [SerializeField] private GameObject skillChoice;
    [SerializeField] private GameObject shieldSkill;

    public float countDamage;
    [SerializeField] private float ultDamage = 100f;

    [Foldout("Damage")]
    public float icicleDamage = 5;
    [Foldout("Damage")]
    public float fireBallDamage = 15;
    [Foldout("Damage")]
    public float lightninStrikeDamage = 50;

    [Foldout("Buttons")]
    [SerializeField] private Button fireBallButton;
    [Foldout("Buttons")]
    [SerializeField] private Button stoneBulletsButton;
    [Foldout("Buttons")]
    [SerializeField] private Button dashButton;
    [Foldout("Buttons")]
    [SerializeField] private Button lightningStrikeButton;

    [SerializeField] private GameObject dashIcon;
    [SerializeField] private GameObject shieldIcon;
    

    [Foldout("Prefabs")]
    [SerializeField] private GameObject iciclePrefab;
    [Foldout("Prefabs")]
    [SerializeField] private GameObject fireBallPrefab;
    [Foldout("Prefabs")]
    [SerializeField] private GameObject stoneBulletPrefab;
    [Foldout("Prefabs")]
    [SerializeField] private GameObject cloudPrefab;
    [Foldout("Prefabs")]
    [SerializeField] private GameObject lightningPrefab;
    [Foldout("Prefabs")]
    [SerializeField] private GameObject levelUpPrefab;

    [SerializeField] private TextMeshProUGUI levelText;

    [SerializeField] private Transform shootPoint;    
    [SerializeField] private float icicleSpeed = 100f;

    [Foldout("Skills Cooldown")]
    [SerializeField] private float AttacksCooldown = 2f;
    [Foldout("Skills Cooldown")]
    [SerializeField] private float FireBallCooldown = 5f;
    [Foldout("Skills Cooldown")]
    [SerializeField] private float StoneBulletsCooldown = 5f;
    private float lastAttackTime;
    private float lastFireTime;
    private float lastStoneTime;

    [SerializeField] private float dashSpeed = 10f;  
    [SerializeField] private float dashDuration = 0.2f;  
    [SerializeField] private float dashCooldown = 1f;  
    private bool isDashing = false;
    private bool isChoseDash;
    private bool isChoseShield;
    private float lastDashTime;

    private bool isLose;

    private MenuControl menuC;

    private void Start()
    {
        shield = maxShield;
        hp = maxHp;
        currentMana = mana;
        currentStamina = stamina;
        rb = GetComponent<Rigidbody>();
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        menuC = FindAnyObjectByType<MenuControl>();

        lastAttackTime = Time.time - AttacksCooldown;
        lastFireTime = Time.time - FireBallCooldown;
        lastStoneTime = Time.time - StoneBulletsCooldown;
    }

    private void Update()
    {
        if (hp <= 0)
        {
            AudioManager.Instance.StopSource();
            AudioManager.Instance.StopRun();
            AudioManager.Instance.StopWalk();
            menuC.StopSourceFLE();
            loseWindow.SetActive(true);
            if (!isLose)
            {
                AudioManager.Instance.PlayLoseMusic();
                isLose = true;
            }
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
        else
        {
            if(isChoseShield)
                shieldSkill.SetActive(!(shield <= 0));

            if(countRoom == 3 && !isSelecting)
            {
                skillChoice.SetActive(true);
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
                Time.timeScale = 0f;
            }

            if(isLevelUp)
            {
                LevelUp();
                isLevelUp = false;
            }

            if (Input.GetKeyDown(KeyCode.LeftControl) && !isDashing && Time.time >= lastDashTime + dashCooldown && 
                currentStamina >= 15 && isChoseDash)
            {               
                StartCoroutine(Dash());
                currentStamina -= 15;
            }

            if (Input.GetKey(KeyCode.LeftShift) && currentStamina > 0)
            {
                AudioManager.Instance.StopWalk();
                if(isGrounded)
                    AudioManager.Instance.PlayRun();
                else
                    AudioManager.Instance.StopRun();

                moveSpeed = 5;
                currentStamina = Mathf.MoveTowards(currentStamina, 0, staminaRegen * Time.deltaTime);
            }
            else
            {
                AudioManager.Instance.StopRun();
                moveSpeed = 3;
                currentStamina = Mathf.MoveTowards(currentStamina, stamina, staminaRegen * Time.deltaTime);
            }

            if (Time.time >= nextRegenTime && currentMana < mana)
            {
                currentMana += manaRegen;
                currentMana = Mathf.Min(currentMana, mana);
                nextRegenTime = Time.time + regenCooldown;

                if(currentMana < 0)
                {
                    currentMana = 0;
                }
            }

            isGrounded = Physics.Raycast(transform.position, Vector3.down, 1.1f);

            if (Input.GetButtonDown("Jump") && isGrounded)
            {
                rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            }

            hpBar.fillAmount = Mathf.Clamp01(hp / maxHp);
            manaBar.fillAmount = Mathf.Clamp01(currentMana / mana);
            staminaBar.fillAmount = Mathf.Clamp01(currentStamina / stamina);
            ultimate.fillAmount = Mathf.Clamp01(countDamage / ultDamage);
            shieldBar.fillAmount = Mathf.Clamp01(shield / maxShield);

            float attackCooldownProgress = Mathf.Clamp01((Time.time - lastAttackTime) / AttacksCooldown);
            attackBar.fillAmount = 1 - attackCooldownProgress;

            if (Input.GetMouseButtonDown(0) && Cursor.lockState == CursorLockMode.Locked)
            {
                if (Time.time >= lastAttackTime + AttacksCooldown)
                {
                    ShootIcicle();
                    lastAttackTime = Time.time;
                }
            }

            if (Time.time >= lastDashTime + dashCooldown)
            {
                dashButton.interactable = true;
            }
            else
            {
                dashButton.interactable = false;
            }

            if (Time.time >= lastFireTime + FireBallCooldown)
            {
                fireBallButton.interactable = true;
            }
            else
            {
                fireBallButton.interactable = false;
            }

            if (Time.time >= lastStoneTime + StoneBulletsCooldown)
            {
                stoneBulletsButton.interactable = true;
            }
            else
            {
                stoneBulletsButton.interactable = false;
            }

            if (countDamage >= ultDamage)
            {
                lightningStrikeButton.interactable = true;
            }
            else
            {
                lightningStrikeButton.interactable = false;
            }

            if (Input.GetKeyDown(KeyCode.Alpha1) && currentMana >= 150)
            {
                if (Time.time >= lastFireTime + FireBallCooldown)
                {
                    currentMana -= 250;
                    FireBall();
                    lastFireTime = Time.time;
                }
            }

            if (Input.GetKeyDown(KeyCode.Alpha2) && currentMana >= 100)
            {
                if (Time.time >= lastStoneTime + StoneBulletsCooldown)
                {
                    currentMana -= 250;
                    StoneBullets();
                    lastStoneTime = Time.time;
                }
            }

            if (Input.GetKeyDown(KeyCode.R) && countDamage >= ultDamage && currentMana >= 500)
            {
                currentMana -= 500;
                LightningStrike();
                countDamage = 0;
            }
        }
    }

    private void FixedUpdate()
    {
        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");

        Vector3 moveDir = transform.right * h + transform.forward * v;
        moveDir *= moveSpeed * Time.fixedDeltaTime;

        rb.MovePosition(transform.position + moveDir);

        if (h != 0 || v != 0 && isGrounded)
        {
            AudioManager.Instance.PlayWalk();
        }
        else
        {
            AudioManager.Instance.StopWalk();
        }
    }

    private IEnumerator Dash()
    {
        isDashing = true;
        float originalDrag = rb.drag;

        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");
        Vector3 dashDirection = (transform.forward * vertical + transform.right * horizontal).normalized;

        if (dashDirection == Vector3.zero)
        {
            dashDirection = transform.forward;
        }

        AudioManager.Instance.PlayDash();

        rb.velocity = dashDirection * dashSpeed;
        rb.drag = 0;

        yield return new WaitForSeconds(dashDuration);

        rb.drag = originalDrag;
        rb.velocity = Vector3.zero;

        lastDashTime = Time.time;
        isDashing = false;
    }



    public void LevelUp()
    {
        AudioManager.Instance.PlayLevelUp();

        var levelUpP = Instantiate(levelUpPrefab, gameObject.transform.position, levelUpPrefab.transform.rotation);

        levelText.text = $"{countRoom}";

        maxHp += 50f;
        mana += 250f;
        currentMana += mana / 2;
        stamina += 5f;
        shield = maxShield;

        ultDamage += 50f;

        icicleDamage += 2f;
        fireBallDamage += 5f;
        lightninStrikeDamage += 30f;

        StartCoroutine(DestroyLevelUp(levelUpP));
    }

    private IEnumerator DestroyLevelUp(GameObject levelUpPrefab)
    {
        yield return new WaitForSeconds(2f);
        Destroy(levelUpPrefab);
    }

    private void ShootIcicle()
    {
        AudioManager.Instance.PlayAttackPlayer();
        GameObject icicle = Instantiate(iciclePrefab, shootPoint.position, shootPoint.rotation);

        Rigidbody icicleRb = icicle.GetComponent<Rigidbody>();
        icicleRb.velocity = shootPoint.forward * icicleSpeed;
    }

    public void FireBall()
    {
        GameObject fireBall = Instantiate(fireBallPrefab, shootPoint.position, shootPoint.rotation);
        Vector3 targetPosition = shootPoint.transform.position + shootPoint.transform.forward * 10f;
        fireBall.transform.DOMove(targetPosition, 2f).OnComplete(() =>
        {
            Destroy(fireBall);
        });
    }

    public void StoneBullets()
    {
        StartCoroutine(StoneBulletsDealay());
    }

    private IEnumerator StoneBulletsDealay()
    {
        for (int i = 0; i < 4; i++)
        {
            GameObject stoneBullet = Instantiate(stoneBulletPrefab, shootPoint.position, shootPoint.rotation);
            Vector3 targetPosition = shootPoint.transform.position + shootPoint.transform.forward * 15f;
            AudioManager.Instance.PlayStoneBullet();
            stoneBullet.transform.DOMove(targetPosition, 1f).OnComplete(() =>
            {
                Destroy(stoneBullet);
            });
            yield return new WaitForSeconds(0.2f);
        }
    }

    public void LightningStrike()
    {
       StartCoroutine(LightningSpawn());
    }

    private IEnumerator LightningSpawn()
    {
        Vector3 spawnPosition = shootPoint.position + shootPoint.forward * 10;

        spawnPosition.y = 10.44f;

        GameObject cloud = Instantiate(cloudPrefab, spawnPosition, shootPoint.rotation);

        yield return new WaitForSeconds(0.5f);

        spawnPosition.y = 5.5978f;

        Instantiate(lightningPrefab, spawnPosition, shootPoint.rotation);

        yield return new WaitForSeconds(3f);

        Destroy(cloud);
    }

    public void Restart()
    {
        SceneManager.LoadScene(1);
    }

    public void MainMenu()
    {
        SceneManager.LoadScene(0);
    }

    public void ChooseDash()
    {
        Time.timeScale = 1f;
        isSelecting = true;
        isChoseDash = true;
        dashIcon.SetActive(true);
        skillChoice.SetActive(false);
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
    
    public void ChooseShield()
    {
        Time.timeScale = 1f;
        shieldSkill.SetActive(true);
        shieldBarGO.SetActive(true);
        isSelecting = true;
        isChoseShield = true;
        shieldIcon.SetActive(true);
        skillChoice.SetActive(false);
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    public bool IsShield()
    {
        return isChoseShield;
    }
    
    
}
