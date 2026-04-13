using System.Collections;
using UnityEngine;
using UnityEngine.Playables;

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

    [Header("Timelines")]
    [SerializeField] private GameObject timelineGameobject;
    [SerializeField] private PlayableDirector director;
    [SerializeField] private PlayableAsset phase1Timeline;
    [SerializeField] private PlayableAsset phase2Timeline;
    [SerializeField] private PlayableAsset phase3Timeline;


    [Header("Spawners")]
    [SerializeField] private Transform skySpawner;
    [SerializeField] private Transform groundSpawner;
    [SerializeField] private Transform sideSpawner;
    [SerializeField] private Transform trapSpawner;
    [SerializeField] private Transform woodLogSpawner;
    [SerializeField] private Transform insideLeftSpawner;
    [SerializeField] private Transform insideRightSpawner;

    [Header("Spike Marker")]
    [SerializeField] private GameObject spikeMarker;
    [SerializeField] private float spikeMarkerDuration = 2f;


    [Header("Boss Attacks")]
    [SerializeField] private GameObject rockAttack;
    [SerializeField] private GameObject spikeAttack;
    [SerializeField] private GameObject bossTreeLogAttack;
    [SerializeField] private GameObject bossMeleeAttack;
    [SerializeField] private GameObject trapAttack;
    [SerializeField] private GameObject spawnMob;

    [Header("Boss Sage and Soul")]
    [SerializeField] private GameObject bossCage;
    [SerializeField] private GameObject bossSoul;
    // private bool isCageDeactivated = false; // If cage is destroyed, player can hit boss soul

    // Boss can only take damage while soul is open
    private bool soulOpen = false;
    // Counts how much damage boss has taken while soul is open
    private int soulDamageCounter = 0;

    [SerializeField] private int soulDamageNeededToClose = 20;
    [SerializeField] private SoulCage soulCage;




    private void Awake()
    {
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

    /* COLOR FLASH
    private IEnumerator Invincibility()
    {
        isInvincible = true; // Make boss temporarily invincible and flash white

        for (int i = 0; i < 3; i++)
        {
            sprite.color = Color.white;
            yield return new WaitForSeconds(0.5f);
            sprite.color = originalColor;
            yield return new WaitForSeconds(0.05f);
        }

        isInvincible = false;
    }

    */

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
            Destroy(gameObject);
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
    }



    public void BossThrowRock()
    {
        // Spawn a rock attack above the player's current X position. PREFAB

        GameObject player = GameObject.FindGameObjectWithTag("Player");
        Vector3 spawnPositionSky = new Vector3(player.transform.position.x, skySpawner.transform.position.y, 0f);

        GameObject rock = Instantiate(rockAttack, spawnPositionSky, Quaternion.identity);

    }

    public void BossSpawnSpike()
    {
        // Start spike attack with warning marker
        StartCoroutine(BossSpawnSpikeRoutine());

    }

    private IEnumerator BossSpawnSpikeRoutine()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");

        // Save attack position immediately so player movement later does not affect it
        Vector3 attackPosition = new Vector3(
            player.transform.position.x,
            trapSpawner.position.y, 0f
        );

        // Show marker where spike will appear
        spikeMarker.transform.position = attackPosition; spikeMarker.SetActive(true);

        // Wait before spawning spike
        yield return new WaitForSeconds(spikeMarkerDuration);

        // Hide marker
        spikeMarker.SetActive(false);

        // Spawn spike at the saved position
        Instantiate(spikeAttack, attackPosition, Quaternion.identity);
    }

    public void BossSpawnWoodLog()
    {
        // Move tree log to its spawn point and activate it
        bossTreeLogAttack.transform.position = woodLogSpawner.position;
        bossTreeLogAttack.SetActive(true);
    }

    public void BossMeleeAttack()
    {
        // Restart melee attack object
        bossMeleeAttack.SetActive(false);
        bossMeleeAttack.SetActive(true);
    }

    public void BossSpawnMobs()
    {
        // Do not spawn if mob is already active
        if (spawnMob.activeSelf) return;

        GameObject player = GameObject.FindGameObjectWithTag("Player");

        // Check which inside spawner is farther from player
        float distanceToLeft = Vector2.Distance(player.transform.position, insideLeftSpawner.position);
        float distanceToRight = Vector2.Distance(player.transform.position, insideRightSpawner.position);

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



    public void BossTrapAttack()
    {
        // Start trap attack with warning marker
        StartCoroutine(BossTrapAttackRoutine());
    }
    private IEnumerator BossTrapAttackRoutine()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");

        // Save trap position immediately
        Vector3 trapPosition = new Vector3(
            player.transform.position.x,
            trapSpawner.position.y, 0f);

        // Show marker where trap will activate
        spikeMarker.transform.position = trapPosition;
        spikeMarker.SetActive(true);

        // Wait before activating trap
        yield return new WaitForSeconds(spikeMarkerDuration);

        // Hide marker
        spikeMarker.SetActive(false);

        // Reset trap object first
        trapAttack.SetActive(false);

        // Move trap to saved position
        trapAttack.transform.position = trapPosition;

        // Activate trap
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
}


