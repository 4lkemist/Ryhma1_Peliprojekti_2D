using System.Collections;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.SceneManagement;


public class BossControl : MonoBehaviour, IDamageable
{
    [Header("Boss Health And Limits")]

    public int maxHealth = 100;
    public int currentHealth;
    [SerializeField] private int hpToPhase2 = 70;
    [SerializeField] private int hpToPhase3 = 30;

    private int currentPhase = 1;

    private bool isActive = false;
    private bool isInvincible = false;

    // Reference to boss sprite color change
    SpriteRenderer sprite;
    private Color originalColor;

    [SerializeField] GameManager gameManager;

    [SerializeField] private BossHealthBar _healthBar;
    [SerializeField] private BossTrigger bossTrigger;

    [Header("Timelines")]
    [SerializeField] private GameObject timelineGameobject;
    [SerializeField] private PlayableDirector director;
    [SerializeField] private PlayableAsset phase1Timeline;
    [SerializeField] private PlayableAsset phase2Timeline;
    [SerializeField] private PlayableAsset phase3Timeline;
    [SerializeField] private PlayableAsset phaseEndTimeline;


    [Header("Spawners")]
    [SerializeField] private Transform skySpawner;
    [SerializeField] private Transform groundSpawner;
    [SerializeField] private Transform sideSpawner;
    [SerializeField] private Transform trapSpawner;
    [SerializeField] private Transform bloodSlimeSpawner;
    [SerializeField] private Transform insideLeftSpawner;
    [SerializeField] private Transform insideRightSpawner;
    [SerializeField] private Transform platformSpawner;
    [SerializeField] private Transform PointATest;
    [SerializeField] private Transform pointBTest;

    [Header("Spawn Area Limit")]
    [SerializeField] private BoxCollider2D spawnArea;  // Defines valid X range for attacks

    [Header("Spike Marker")]
    [SerializeField] private GameObject spikeMarkerPrefab;
    [SerializeField] private float spikeMarkerDuration = 2f;


    [Header("Boss Attacks")]
    [SerializeField] private GameObject rockAttack;
    [SerializeField] private GameObject spikeAttack;
    [SerializeField] private GameObject bossTreeLogAttack;
    [SerializeField] private GameObject bossMeleeAttack;
    [SerializeField] private GameObject trapAttack;
    [SerializeField] private GameObject spawnMob;
    [SerializeField] private GameObject platformAttack;
    [SerializeField] private GameObject RangedMob;
    [SerializeField] private GameObject RangedMob2;
    [SerializeField] private GameObject bloodSlime;

    [Header("Boss Attacks")]
    [SerializeField] private GameObject healthPotion;

    [Header("Boss Sage and Soul")]
    [SerializeField] private GameObject bossCage;
    [SerializeField] private GameObject bossSoul;
    [SerializeField] private GameObject BossDeathWall;
    // private bool isCageDeactivated = false; // If cage is destroyed, player can hit boss soul

    // Boss can only take damage while soul is open
    private bool soulOpen = false;
    // Counts how much damage boss has taken while soul is open
    private int soulDamageCounter = 0;

    [SerializeField] private int soulDamageNeededToClose = 20;
    [SerializeField] private SoulCage soulCage;

    [Header("Animations")]
    [SerializeField] private Animator bossAnimator;

    
    private Transform _player; // Cached player reference



    private void Awake()
    {
        _player = GameObject.FindGameObjectWithTag("Player").transform; // Cache player
        sprite = GetComponentInChildren<SpriteRenderer>();  // Get boss sprite and save original color for effect
        originalColor = sprite.color;
        currentHealth = maxHealth; // Set current health to maximum at start


    }

    public void ActivateBoss()
    {
        // Enable boss fight and start phase 1 timeline
        isActive = true;
        timelineGameobject.SetActive(true);
        director.playableAsset = phase1Timeline;
        director.time = 0;
        director.Play();

    }

    public void TakeDamage(int damage) // Called when this enemy receives damage
    {
        // Boss can only take damage if active, soul is open, and not invincible
        if (!isActive || !soulOpen || isInvincible) return;

        currentHealth -= damage;
        soulDamageCounter += damage;

        Debug.Log($"{gameObject.name} took {damage} damage. Health: {currentHealth}/{maxHealth}");

        // Update boss health bar UI
        _healthBar.UpdateHealthBar(maxHealth, currentHealth);

        // If boss health reaches zero, die
        if (currentHealth <= 0)
        {
            Die();
            ChangeToPhase4();
            return;
        }
        // Close soul phase after enough damage has been dealt
        if (soulDamageCounter >= soulDamageNeededToClose)
        {
            CloseSoulPhase();
        }
        // Check if boss should switch to next phase
        CheckPhaseChange();
    }

    private void PlayTimeline(PlayableAsset newTimeline)
    {
        // Safety check
        if (director == null || newTimeline == null) return;

        // Stop current timeline and play the new one from the beginning
        director.Stop();
        director.playableAsset = newTimeline;
        director.time = 0;
        director.Play();
    }
    private void ChangeToPhase2()
    {
        currentPhase = 2;
        Debug.Log("Boss Phase 2 started");

        // Switch to phase 2 timeline
        PlayTimeline(phase2Timeline);
    }

    private void ChangeToPhase3()
    {
        currentPhase = 3;
        Debug.Log("Boss Phase 3 started");

        // Switch to phase 3 timeline
        PlayTimeline(phase3Timeline);
    }

    private void ChangeToPhase4()
    {

        currentPhase = 4;
        Debug.Log("Boss Died Start EndPhase");
        PlayTimeline(phaseEndTimeline);

    }
    private void CheckPhaseChange()
    {

        // Change from phase 1 to phase 2
        if (currentPhase == 1 && currentHealth <= hpToPhase2)
        {
            ChangeToPhase2();
        }
        // Change from phase 2 to phase 3
        else if (currentPhase == 2 && currentHealth <= hpToPhase3)
        {
            ChangeToPhase3();
        }

    }

    private void Die()
    {
        // add here what happens when boss dies !
        Debug.Log("Boss Died");
        BossDeathWall.SetActive(false); // remove wall when boss dies


    }



    public void BossThrowRock()
    {


        // Spawn rock above player's clamped X position
        float spawnX = GetClampedPlayerX();
        Vector3 spawnPositionSky = new Vector3(spawnX, skySpawner.position.y, 0f);

        GameObject rock = Instantiate(rockAttack, spawnPositionSky, Quaternion.identity);

    }

    public void BossSpawnSpike()
    {
        // Start spike attack with warning marker
        StartCoroutine(BossSpawnSpikeRoutine());

    }

    private IEnumerator BossSpawnSpikeRoutine()
    {
        // Get clamped player X and set attack position
        float spawnX = GetClampedPlayerX();
        Vector3 attackPosition = new Vector3(spawnX, trapSpawner.position.y, 0f);

        // Spawn warning marker at attack position
        GameObject marker = Instantiate(spikeMarkerPrefab, attackPosition, Quaternion.identity);

        // Wait before spawning spike
        yield return new WaitForSeconds(spikeMarkerDuration);
        Destroy(marker);

        Instantiate(spikeAttack, attackPosition, Quaternion.identity);
    }

    public void BossBloodSlime()
    {
        
        Instantiate(bloodSlime, bloodSlimeSpawner.position, Quaternion.identity);
        
    }

    public void BossMeleeAttack()
    {
        // Restart melee attack object
        bossMeleeAttack.SetActive(false);
        bossMeleeAttack.SetActive(true);
    }

    public void BossSpawnRangedMobs()
    {
        if (!RangedMob.activeSelf) // if mobs are already active, do not spawn again  
        {
            RangedMob.transform.position = PointATest.position; // move mob 1 to its spawn point
            RangedMob.SetActive(true); // set mob 1 active
           
        }
        if (!RangedMob2.activeSelf)
        {
            RangedMob2.transform.position = pointBTest.position; // move mob 2 to its spawn point
            RangedMob2.SetActive(true); // set mob 2 active
            
        }

    }

    public void BossSpawnMobs()
    {
        // Do not spawn if mob is already active
        if (spawnMob.activeSelf) return;
        // Check which inside spawner is farther from player
        float distanceToLeft = Vector2.Distance(_player.position, insideLeftSpawner.position);
        float distanceToRight = Vector2.Distance(_player.position, insideRightSpawner.position);

        Vector3 spawnPosition;

        // Spawn mob at the spawner farther away from player
        if (distanceToRight < distanceToLeft)
        {
            spawnPosition = insideLeftSpawner.position;
        }
        else
        {
            spawnPosition = insideRightSpawner.position;
        }

        // 
        spawnMob.transform.position = spawnPosition;
        spawnMob.SetActive(true);

    }

    public void RockPlatformGround()
    {
        // Get random X position within spawn area bounds
        float randomX = Random.Range(spawnArea.bounds.min.x, spawnArea.bounds.max.x);

        // Spawn platform at ground spawner height at random X position
        Vector3 spawnPosition = new Vector3(randomX, groundSpawner.position.y, 0f);

        Instantiate(platformAttack, spawnPosition, Quaternion.identity);
    }


    public void BossTrapAttack()
    {
        // Start trap attack with warning marker
        StartCoroutine(BossTrapAttackRoutine());
    }
    public void BossSpawnHealthPotion()
    {
        // Get random X position within spawn area bounds
        float randomX = Random.Range(spawnArea.bounds.min.x, spawnArea.bounds.max.x);

        // Spawn platform at ground spawner height at random X position
        Vector3 spawnPosition = new Vector3(randomX, trapSpawner.position.y, 0f);

        Instantiate(healthPotion, spawnPosition, Quaternion.identity);
        
    }
    private IEnumerator BossTrapAttackRoutine()
    {
        // Save trap position immediately
        Vector3 trapPosition = new Vector3(
            _player.position.x,
            trapSpawner.position.y, 0f);

        GameObject marker = Instantiate(spikeMarkerPrefab, trapPosition, Quaternion.identity);

        // Wait before activating trap
        yield return new WaitForSeconds(spikeMarkerDuration);

        Destroy(marker);

        trapAttack.SetActive(false);
        trapAttack.transform.position = trapPosition;
        trapAttack.SetActive(true);
    }
    public void SetSoulState(bool state)
    {
        // Open or close soul damage state
        soulOpen = state;

        // Reset damage counter when soul opens
        if (soulOpen)
        {
            soulDamageCounter = 0;
        }
    }
    private void CloseSoulPhase()
    {
        // Close soul phase and reset counter
        soulOpen = false;
        soulDamageCounter = 0;

        // Close soul cage if reference exists
        soulCage.CloseSoul();

        Debug.Log("Soul phase closed. Boss cannot be damaged now.");
    }

    public void ToEndScene()
    {
        LoadingScreenManager.Instance.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }
    public void CompleteLevel()
    {
        GameManager.Instance.CompleteLevel();
    }


    private float GetClampedPlayerX()
    {

        return Mathf.Clamp(
            _player.position.x,
            spawnArea.bounds.min.x,
            spawnArea.bounds.max.x
        );
    }

    public void ResetBoss()
    {
        director.Stop();
        currentHealth = maxHealth;
        _healthBar.UpdateHealthBar(maxHealth, currentHealth);

        timelineGameobject.SetActive(false); // tämä piilottaa kaiken timelineen liittyvän

        bossTrigger.ResetTrigger();
        isActive = false;

        bossSoul.SetActive(false);
        soulOpen = false;

        soulDamageCounter = 0;
        currentPhase = 1;

    }
}


