using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace PopRush
{
    public sealed class PopRushGame : MonoBehaviour
    {
        private sealed class Enemy
        {
            public Transform Transform;
            public SpriteRenderer Renderer;
            public Color BaseColor;
            public float Hp;
            public float Speed;
            public float Radius;
            public float SpinSpeed;
            public int Archetype;
            public float AbilityTimer;
            public float BurstTimer;
            public Vector2 BurstDirection;
            public float OrbitRadius;
            public int SplitGeneration;
            public bool IsElite;
        }

        private sealed class Projectile
        {
            public Transform Transform;
            public Vector2 Direction;
            public float Damage;
            public float Lifetime;
            public float Radius;
        }

        private sealed class Gem
        {
            public Transform Transform;
            public int Value;
            public float Radius;
        }

        private sealed class AmbientOrb
        {
            public Transform Transform;
            public SpriteRenderer Renderer;
            public Vector2 Drift;
            public float Sway;
            public float Phase;
            public float BaseScale;
            public Color BaseColor;
        }

        private sealed class FxParticle
        {
            public Transform Transform;
            public SpriteRenderer Renderer;
            public Vector2 Velocity;
            public float Drag;
            public float SpinSpeed;
            public float Age;
            public float Lifetime;
            public float StartScale;
            public Color StartColor;
        }

        private sealed class UpgradeDefinition
        {
            public string Id;
            public string Title;
            public string Description;
        }

        private sealed class ButtonWithLabel
        {
            public Button Button;
            public Text Label;
            public Image Background;
            public Image Icon;
            public Image IconGlow;
        }

        private const float RunDurationSeconds = 180f;
        private const float EnemySpawnDistance = 11.5f;
        private const float BasePickupMagnetRadius = 1.7f;
        private const float PlayerRadius = 0.44f;
        private const float StreakWindowSeconds = 1.45f;
        private const float SafeViewportTopInset = 0.2f;
        private const float SafeViewportBottomInset = 0.14f;
        private const float SafeViewportSideInset = 0.04f;
        private const string CoinsKey = "poprush.survivor.coins";
        private const string CombatStyleKey = "poprush.survivor.style";
        private const string MetaPowerKey = "poprush.survivor.meta.power";
        private const string MetaEngineKey = "poprush.survivor.meta.engine";
        private const string MetaEconomyKey = "poprush.survivor.meta.economy";
        private const int EnemyArchetypeChaser = 0;
        private const int EnemyArchetypeDasher = 1;
        private const int EnemyArchetypeOrbiter = 2;
        private const int EnemyArchetypeTank = 3;
        private const int EnemyArchetypeSplitter = 4;
        private const int EnemyArchetypeElite = 5;
        private const int ContractTypeCull = 1;
        private const int ContractTypeScore = 2;
        private const int ContractTypePerfect = 3;
        private const int CombatStyleBalanced = 0;
        private const int CombatStyleAggressive = 1;
        private const int CombatStyleSafe = 2;

        private readonly List<Enemy> enemies = new List<Enemy>();
        private readonly List<Projectile> projectiles = new List<Projectile>();
        private readonly List<Gem> gems = new List<Gem>();
        private readonly List<UpgradeDefinition> upgradePool = new List<UpgradeDefinition>();
        private readonly List<AmbientOrb> ambientOrbs = new List<AmbientOrb>();
        private readonly List<FxParticle> fxParticles = new List<FxParticle>();

        private Transform worldRoot;
        private Transform ambientRoot;
        private Transform player;
        private SpriteRenderer playerRenderer;
        private SpriteRenderer playerCoreRenderer;
        private SpriteRenderer playerEyeLeft;
        private SpriteRenderer playerEyeRight;
        private Sprite squareSprite;
        private Sprite circleSprite;
        private Sprite diamondSprite;
        private Sprite ringSprite;
        private Sprite vignetteSprite;
        private SpriteRenderer arenaBackRenderer;
        private SpriteRenderer arenaMiddleRenderer;
        private SpriteRenderer arenaGlowRenderer;

        private Canvas uiCanvas;
        private Font uiFont;
        private RectTransform hudTopStripRect;
        private RectTransform hudBottomSafeRect;
        private Text levelText;
        private Text timeText;
        private Text scoreText;
        private Text walletText;
        private Text hpText;
        private Text xpText;
        private Text statusText;
        private Text hintText;
        private Text streakText;
        private Text waveText;
        private Text contractText;
        private Text feverText;
        private Image hpFill;
        private Image xpFill;
        private Image feverFill;
        private Image contractIcon;
        private Image feverIcon;
        private Image dangerVignette;
        private Image cinematicVignette;

        private GameObject upgradeOverlay;
        private Text upgradeTitle;
        private Text upgradeSub;
        private readonly ButtonWithLabel[] upgradeButtons = new ButtonWithLabel[3];
        private readonly UpgradeDefinition[] activeUpgradeChoices = new UpgradeDefinition[3];

        private GameObject endOverlay;
        private Text endTitle;
        private Text endBody;
        private ButtonWithLabel endRestartButton;
        private Text endMetaText;
        private ButtonWithLabel metaPowerButton;
        private ButtonWithLabel combatStyleButton;
        private ButtonWithLabel metaEngineButton;
        private ButtonWithLabel metaEconomyButton;

        private bool running;
        private bool selectingUpgrade;
        private float elapsed;
        private float spawnTimer;
        private float attackTimer;
        private float contactDamageTimer;
        private float invulnerabilityTimer;
        private float cameraShake;
        private float statusPulseTimer;
        private float streakExpiresAt;
        private int streakCount;
        private int streakMultiplier = 1;
        private float playerTrailTimer;
        private Vector2 lastMoveInput;
        private Vector3 cameraCurrentPosition;
        private float feverCharge;
        private float feverDurationRemaining;
        private int feverActivations;
        private float assaultWaveTimer;
        private float eliteHuntTimer;
        private float majorEventCooldown;
        private float statusMessageTimer;
        private bool contractActive;
        private bool contractFailedByHit;
        private int contractType;
        private int contractTarget;
        private int contractProgress;
        private int contractRewardCoins;
        private int contractRewardXp;
        private float contractEndTime;
        private float nextContractAt;
        private int contractStartKills;
        private int contractStartScore;
        private int contractsCompleted;
        private int contractsFailed;

        private int level;
        private int kills;
        private int score;
        private int xp;
        private int xpNext;
        private int pendingUpgradeCount;
        private int runCoins;
        private int walletCoins;
        private int combatStyleIndex;
        private int metaPowerLevel;
        private int metaEngineLevel;
        private int metaEconomyLevel;

        private float playerMaxHp;
        private float playerHp;
        private float moveSpeed;
        private float attackCooldown;
        private float projectileDamage;
        private float projectileSpeed;
        private float pickupMagnetRadius;
        private int projectileCount;
        private int attackPatternIndex;
        private int lastAttackPattern = -1;
        private float feverChargeMultiplier = 1f;
        private float contractRewardMultiplier = 1f;
        private float runDifficultyMultiplier = 1f;

        private float difficultyScale = 1f;
        private Vector3 cameraBasePosition;
        private bool mouseDragActive;
        private Vector2 mouseDragOrigin;
        private int activeTouchFinger = -1;
        private Vector2 touchDragOrigin;

        public void Configure(int boardWidth, int boardHeight)
        {
            int aggregate = Mathf.Max(12, boardWidth + boardHeight);
            difficultyScale = Mathf.Clamp(aggregate / 18f, 0.85f, 1.25f);
        }

        // Kept for compatibility with old PopRushTile script.
        public void TryPopAt(int x, int y)
        {
        }

        private void Start()
        {
            Camera mainCamera = Camera.main;
            cameraBasePosition = mainCamera != null ? mainCamera.transform.position : new Vector3(0f, 0f, -10f);
            cameraCurrentPosition = cameraBasePosition;
            lastMoveInput = Vector2.zero;

            LoadCombatStyle();
            LoadWallet();
            LoadMetaProgression();
            BuildUpgradePool();
            BuildWorld();
            BuildUi();
            RefreshCombatStyleUi();
            RefreshMetaShopUi();
            StartRun();
        }

        private void Update()
        {
            float deltaTime = Time.deltaTime;
            statusPulseTimer += deltaTime;
            statusMessageTimer = Mathf.Max(0f, statusMessageTimer - deltaTime);

            Vector2 moveInput = Vector2.zero;
            if (running && !selectingUpgrade)
            {
                moveInput = ReadMovementInput();
                lastMoveInput = moveInput;
            }
            else
            {
                lastMoveInput = Vector2.Lerp(lastMoveInput, Vector2.zero, deltaTime * 4f);
            }

            UpdateCameraRig(lastMoveInput, deltaTime);
            UpdateArenaPulse();
            UpdateAmbientField(deltaTime);
            UpdateFxParticles(deltaTime);
            UpdateDangerOverlay();

            Color playerTargetColor = feverDurationRemaining > 0f
                ? new Color(1f, 0.78f, 0.36f, 1f)
                : new Color(0.35f, 0.93f, 1f, 1f);
            if (playerRenderer != null)
            {
                playerRenderer.color = Color.Lerp(
                    playerRenderer.color,
                    playerTargetColor,
                    Time.deltaTime * 8f);
            }

            if (playerCoreRenderer != null)
            {
                float pulse = 0.9f + (0.1f * Mathf.Sin(statusPulseTimer * 6.2f));
                playerCoreRenderer.transform.localScale = new Vector3(pulse, pulse, 1f);
                playerCoreRenderer.color = Color.Lerp(
                    playerCoreRenderer.color,
                    feverDurationRemaining > 0f
                        ? new Color(1f, 0.92f, 0.7f, 0.98f)
                        : new Color(0.95f, 0.98f, 1f, 0.9f),
                    deltaTime * 8f);
            }

            if (!running)
            {
                UpdateHud();
                return;
            }

            if (selectingUpgrade)
            {
                UpdateHud();
                return;
            }
            elapsed += deltaTime;
            invulnerabilityTimer = Mathf.Max(0f, invulnerabilityTimer - deltaTime);
            contactDamageTimer = Mathf.Max(0f, contactDamageTimer - deltaTime);
            if (Time.time > streakExpiresAt)
            {
                streakCount = 0;
                streakMultiplier = 1;
            }

            MovePlayer(moveInput, deltaTime);
            SpawnEnemies(deltaTime);
            UpdateEnemies(deltaTime);

            if (!running)
            {
                UpdateHud();
                return;
            }

            AutoFire(deltaTime);
            UpdateProjectiles(deltaTime);
            UpdateGems(deltaTime);
            UpdateContracts();
            UpdateFever(deltaTime);

            if (elapsed >= RunDurationSeconds)
            {
                EndRun(true);
            }

            UpdateHud();
        }

        private void BuildUpgradePool()
        {
            upgradePool.Clear();
            upgradePool.Add(new UpgradeDefinition
            {
                Id = "atk_speed",
                Title = "Rapid Fire",
                Description = "Attack interval -18%"
            });
            upgradePool.Add(new UpgradeDefinition
            {
                Id = "atk_damage",
                Title = "Heavy Rounds",
                Description = "Projectile damage +24%"
            });
            upgradePool.Add(new UpgradeDefinition
            {
                Id = "move_speed",
                Title = "Quick Feet",
                Description = "Move speed +15%"
            });
            upgradePool.Add(new UpgradeDefinition
            {
                Id = "projectile_speed",
                Title = "Velocity Core",
                Description = "Projectile speed +22%"
            });
            upgradePool.Add(new UpgradeDefinition
            {
                Id = "extra_projectile",
                Title = "Split Shot",
                Description = "+1 projectile per attack"
            });
            upgradePool.Add(new UpgradeDefinition
            {
                Id = "vitality",
                Title = "Vitality",
                Description = "Max HP +22 and heal +22"
            });
            upgradePool.Add(new UpgradeDefinition
            {
                Id = "heal",
                Title = "Emergency Patch",
                Description = "Heal 35 HP"
            });
            upgradePool.Add(new UpgradeDefinition
            {
                Id = "magnet",
                Title = "Vacuum Field",
                Description = "Pickup magnet +0.45"
            });
            upgradePool.Add(new UpgradeDefinition
            {
                Id = "fever_gain",
                Title = "Overdrive Battery",
                Description = "Fever charge gain +22%"
            });
            upgradePool.Add(new UpgradeDefinition
            {
                Id = "contract_bonus",
                Title = "Broker Link",
                Description = "Contract rewards +24%"
            });
        }

        private void StartRun()
        {
            ClearRuntimeObjects();

            running = true;
            selectingUpgrade = false;
            elapsed = 0f;
            spawnTimer = 0.68f;
            attackTimer = 0.14f;
            contactDamageTimer = 0f;
            invulnerabilityTimer = 0f;
            cameraShake = 0f;
            statusPulseTimer = 0f;
            streakCount = 0;
            streakMultiplier = 1;
            streakExpiresAt = -99f;
            playerTrailTimer = 0f;
            lastMoveInput = Vector2.zero;
            feverCharge = 0f;
            feverDurationRemaining = 0f;
            feverActivations = 0;
            assaultWaveTimer = 22f;
            eliteHuntTimer = 44f;
            majorEventCooldown = 8f;
            statusMessageTimer = 0f;
            contractActive = false;
            contractFailedByHit = false;
            contractType = 0;
            contractTarget = 0;
            contractProgress = 0;
            contractRewardCoins = 0;
            contractRewardXp = 0;
            contractEndTime = 0f;
            nextContractAt = 8f;
            contractStartKills = 0;
            contractStartScore = 0;
            contractsCompleted = 0;
            contractsFailed = 0;

            level = 1;
            kills = 0;
            score = 0;
            xp = 0;
            xpNext = 20;
            pendingUpgradeCount = 0;
            runCoins = 0;

            playerMaxHp = 100f;
            playerHp = playerMaxHp;
            moveSpeed = 5.15f;
            attackCooldown = 0.52f;
            projectileDamage = 19f;
            projectileSpeed = 14f;
            projectileCount = 1;
            attackPatternIndex = 0;
            lastAttackPattern = -1;
            pickupMagnetRadius = BasePickupMagnetRadius;
            feverChargeMultiplier = 1f;
            contractRewardMultiplier = 1f;
            runDifficultyMultiplier = 1f;
            ApplyMetaBonuses();
            ApplyCombatStylePreset();

            if (player != null)
            {
                player.position = Vector3.zero;
                player.localScale = new Vector3(0.95f, 0.95f, 1f);
                player.rotation = Quaternion.identity;
                cameraBasePosition = new Vector3(0f, 0f, -10f);
                cameraCurrentPosition = cameraBasePosition;
            }

            if (playerEyeLeft != null && playerEyeRight != null)
            {
                playerEyeLeft.transform.localPosition = new Vector3(-0.15f, 0.1f, 0f);
                playerEyeRight.transform.localPosition = new Vector3(0.15f, 0.1f, 0f);
            }

            if (upgradeOverlay != null)
            {
                upgradeOverlay.SetActive(false);
            }

            if (endOverlay != null)
            {
                endOverlay.SetActive(false);
            }

            SetStatusMessage("Combat systems online · " + GetCombatStyleDisplayName(combatStyleIndex), 2.2f);
            hintText.text = string.Empty;
            ResetPointerDrag();
            RefreshCombatStyleUi();
            UpdateHud();
        }

        private void EndRun(bool survived)
        {
            if (!running)
            {
                return;
            }

            running = false;
            selectingUpgrade = false;
            streakCount = 0;
            streakMultiplier = 1;
            feverDurationRemaining = 0f;
            if (contractActive)
            {
                contractsFailed += 1;
            }
            contractActive = false;
            ResetPointerDrag();

            if (upgradeOverlay != null)
            {
                upgradeOverlay.SetActive(false);
            }

            int clearBonus = survived ? 40 : 0;
            int scoreBonus = Mathf.FloorToInt(score * 0.03f);
            int earned = runCoins + scoreBonus + clearBonus;
            walletCoins += earned;
            SaveWallet();

            if (endOverlay != null)
            {
                endOverlay.SetActive(true);
            }

            if (endTitle != null)
            {
                endTitle.text = survived ? "SURVIVED" : "RUN OVER";
            }

            if (endBody != null)
            {
                endBody.text =
                    "Time " + Mathf.CeilToInt(Mathf.Min(RunDurationSeconds, elapsed)) + "s\n" +
                    "Level " + level + " · Kills " + kills + "\n" +
                    "Score " + score + "\n" +
                    "Run +" + runCoins + " · Bonus +" + (scoreBonus + clearBonus) + "\n" +
                    "Total +" + earned;
            }

            SetStatusMessage(
                survived
                    ? "Run clear. Spend wallet on meta upgrades, then push harder."
                    : "Meta upgrades + better contract routing will stabilize runs.",
                6f);

            RefreshCombatStyleUi();
            RefreshMetaShopUi();

            UpdateHud();
        }

        private void SetStatusMessage(string message, float duration = 1.5f)
        {
            if (statusText == null)
            {
                return;
            }

            statusText.text = message;
            statusMessageTimer = Mathf.Max(statusMessageTimer, duration);
        }

        private void ClearRuntimeObjects()
        {
            for (int i = enemies.Count - 1; i >= 0; i--)
            {
                if (enemies[i] != null && enemies[i].Transform != null)
                {
                    Destroy(enemies[i].Transform.gameObject);
                }
            }

            enemies.Clear();

            for (int i = projectiles.Count - 1; i >= 0; i--)
            {
                if (projectiles[i] != null && projectiles[i].Transform != null)
                {
                    Destroy(projectiles[i].Transform.gameObject);
                }
            }

            projectiles.Clear();

            for (int i = gems.Count - 1; i >= 0; i--)
            {
                if (gems[i] != null && gems[i].Transform != null)
                {
                    Destroy(gems[i].Transform.gameObject);
                }
            }

            gems.Clear();

            for (int i = fxParticles.Count - 1; i >= 0; i--)
            {
                FxParticle particle = fxParticles[i];
                if (particle != null && particle.Transform != null)
                {
                    Destroy(particle.Transform.gameObject);
                }
            }

            fxParticles.Clear();
        }

        private Vector2 ReadMovementInput()
        {
            Vector2 keyboard = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
            if (keyboard.sqrMagnitude > 1f)
            {
                keyboard.Normalize();
            }

            Vector2 pointer = ReadPointerDragInput();
            return pointer.sqrMagnitude > keyboard.sqrMagnitude + 0.01f ? pointer : keyboard;
        }

        private Vector2 ReadPointerDragInput()
        {
            if (Input.touchCount > 0)
            {
                return ReadTouchDragInput();
            }

            return ReadMouseDragInput();
        }

        private Vector2 ReadTouchDragInput()
        {
            if (activeTouchFinger < 0)
            {
                for (int i = 0; i < Input.touchCount; i++)
                {
                    Touch touch = Input.GetTouch(i);
                    if (touch.phase != TouchPhase.Began)
                    {
                        continue;
                    }

                    if (IsPointerOverUi(touch.fingerId))
                    {
                        continue;
                    }

                    activeTouchFinger = touch.fingerId;
                    touchDragOrigin = touch.position;
                    break;
                }
            }

            if (activeTouchFinger < 0)
            {
                return Vector2.zero;
            }

            for (int i = 0; i < Input.touchCount; i++)
            {
                Touch touch = Input.GetTouch(i);
                if (touch.fingerId != activeTouchFinger)
                {
                    continue;
                }

                if (touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled)
                {
                    activeTouchFinger = -1;
                    return Vector2.zero;
                }

                Vector2 delta = (touch.position - touchDragOrigin) / 130f;
                return Vector2.ClampMagnitude(delta, 1f);
            }

            activeTouchFinger = -1;
            return Vector2.zero;
        }

        private Vector2 ReadMouseDragInput()
        {
            if (Input.GetMouseButtonDown(0) && !IsPointerOverUi(-1))
            {
                mouseDragActive = true;
                mouseDragOrigin = Input.mousePosition;
            }

            if (Input.GetMouseButtonUp(0))
            {
                mouseDragActive = false;
            }

            if (!mouseDragActive)
            {
                return Vector2.zero;
            }

            Vector2 delta = ((Vector2)Input.mousePosition - mouseDragOrigin) / 130f;
            return Vector2.ClampMagnitude(delta, 1f);
        }

        private void ResetPointerDrag()
        {
            mouseDragActive = false;
            activeTouchFinger = -1;
        }

        private static bool IsPointerOverUi(int fingerId)
        {
            EventSystem eventSystem = EventSystem.current;
            if (eventSystem == null)
            {
                return false;
            }

            return fingerId >= 0
                ? eventSystem.IsPointerOverGameObject(fingerId)
                : eventSystem.IsPointerOverGameObject();
        }

        private void MovePlayer(Vector2 input, float deltaTime)
        {
            if (player == null)
            {
                return;
            }

            Vector3 position = player.position + new Vector3(input.x, input.y, 0f) * moveSpeed * GetMoveSpeedMultiplier() * deltaTime;

            float halfHeight = 7.8f;
            float halfWidth = 4.5f;

            Camera mainCamera = Camera.main;
            if (mainCamera != null)
            {
                halfHeight = mainCamera.orthographicSize - 0.7f;
                halfWidth = halfHeight * mainCamera.aspect;
            }

            position.x = Mathf.Clamp(position.x, -halfWidth, halfWidth);
            position.y = Mathf.Clamp(position.y, -halfHeight, halfHeight);
            position = ClampToSafeViewport(mainCamera, position);

            player.position = position;
            float targetScale = input.sqrMagnitude > 0.02f ? 0.9f : 0.95f;
            player.localScale = Vector3.Lerp(
                player.localScale,
                new Vector3(targetScale, targetScale, 1f),
                deltaTime * 12f);

            if (input.sqrMagnitude > 0.001f)
            {
                float angle = Mathf.Atan2(input.y, input.x) * Mathf.Rad2Deg;
                player.rotation = Quaternion.Lerp(player.rotation, Quaternion.Euler(0f, 0f, angle - 90f), deltaTime * 10f);

                Vector2 lookOffset = input.normalized * 0.05f;
                if (playerEyeLeft != null)
                {
                    playerEyeLeft.transform.localPosition = new Vector3(-0.15f + lookOffset.x, 0.1f + lookOffset.y, 0f);
                }

                if (playerEyeRight != null)
                {
                    playerEyeRight.transform.localPosition = new Vector3(0.15f + lookOffset.x, 0.1f + lookOffset.y, 0f);
                }
            }

            if (input.sqrMagnitude > 0.03f)
            {
                playerTrailTimer -= deltaTime;
                if (playerTrailTimer <= 0f)
                {
                    playerTrailTimer = 0.045f;
                    SpawnPlayerTrail();
                }
            }
            else
            {
                playerTrailTimer = 0f;
            }
        }

        private Vector3 ClampToSafeViewport(Camera mainCamera, Vector3 worldPosition)
        {
            if (mainCamera == null)
            {
                return worldPosition;
            }

            float depth = Mathf.Abs(worldPosition.z - mainCamera.transform.position.z);
            Vector3 viewport = mainCamera.WorldToViewportPoint(worldPosition);

            float minX = SafeViewportSideInset;
            float maxX = 1f - SafeViewportSideInset;
            float minY = SafeViewportBottomInset;
            float maxY = 1f - SafeViewportTopInset;

            if (hudTopStripRect != null && Screen.height > 0)
            {
                Vector3[] corners = new Vector3[4];
                hudTopStripRect.GetWorldCorners(corners);
                float stripBottomViewport = corners[0].y / Screen.height;
                maxY = Mathf.Min(maxY, stripBottomViewport - 0.01f);
            }

            if (hudBottomSafeRect != null && Screen.height > 0)
            {
                Vector3[] corners = new Vector3[4];
                hudBottomSafeRect.GetWorldCorners(corners);
                float stripTopViewport = corners[1].y / Screen.height;
                minY = Mathf.Max(minY, stripTopViewport + 0.01f);
            }

            Vector3 viewportRight = mainCamera.WorldToViewportPoint(worldPosition + (Vector3.right * (PlayerRadius * 1.15f)));
            Vector3 viewportUp = mainCamera.WorldToViewportPoint(worldPosition + (Vector3.up * (PlayerRadius * 1.15f)));
            float halfPadX = Mathf.Abs(viewportRight.x - viewport.x);
            float halfPadY = Mathf.Abs(viewportUp.y - viewport.y);

            minX += halfPadX;
            maxX -= halfPadX;
            minY += halfPadY;
            maxY -= halfPadY;

            if (maxX < minX)
            {
                float midX = (minX + maxX) * 0.5f;
                minX = midX;
                maxX = midX;
            }

            if (maxY < minY)
            {
                float midY = (minY + maxY) * 0.5f;
                minY = midY;
                maxY = midY;
            }

            viewport.x = Mathf.Clamp(viewport.x, minX, maxX);
            viewport.y = Mathf.Clamp(viewport.y, minY, maxY);

            Vector3 clampedWorld = mainCamera.ViewportToWorldPoint(new Vector3(viewport.x, viewport.y, depth));
            clampedWorld.z = worldPosition.z;
            return clampedWorld;
        }

        private void SpawnEnemies(float deltaTime)
        {
            spawnTimer -= deltaTime;

            float pressure = GetHardPressure();
            float interval = Mathf.Lerp(1.22f, 0.34f, pressure) / difficultyScale;
            int burstCount = Mathf.Clamp(1 + Mathf.FloorToInt(elapsed / 55f), 1, 4);
            int crowdCap = pressure > 0.74f ? 20 : 16;

            if (enemies.Count >= crowdCap)
            {
                spawnTimer = Mathf.Max(spawnTimer, interval * 0.54f);
                UpdateHardcoreWaves(deltaTime, pressure);
                return;
            }

            while (spawnTimer <= 0f)
            {
                int waveCount = burstCount;
                if (Random.value < pressure * 0.25f)
                {
                    waveCount += 1;
                }

                for (int i = 0; i < waveCount; i++)
                {
                    SpawnSingleEnemy();
                }

                spawnTimer += interval * Random.Range(0.92f, 1.2f);
            }

            UpdateHardcoreWaves(deltaTime, pressure);
        }

        private void SpawnSingleEnemy()
        {
            if (player == null || worldRoot == null)
            {
                return;
            }

            Vector2 direction = Random.insideUnitCircle.normalized;
            if (direction.sqrMagnitude < 0.001f)
            {
                direction = Vector2.up;
            }

            float distance = EnemySpawnDistance + Random.Range(-1.2f, 1.2f);
            Vector3 spawnPosition = player.position + new Vector3(direction.x, direction.y, 0f) * distance;
            float pressure = GetHardPressure();
            int archetype = ChooseEnemyArchetype(pressure);
            bool isElite = archetype == EnemyArchetypeElite;
            float scale = Random.Range(isElite ? 1.08f : 0.78f, isElite ? 1.4f : 1.22f);
            StartCoroutine(SpawnEnemyWithTelegraph(spawnPosition, scale, pressure, archetype, isElite));
        }

        private IEnumerator SpawnEnemyWithTelegraph(
            Vector3 spawnPosition,
            float scale,
            float pressure,
            int archetype,
            bool isElite)
        {
            if (worldRoot == null || ringSprite == null)
            {
                yield break;
            }

            GameObject telegraphObject = new GameObject("SpawnTelegraph");
            telegraphObject.transform.SetParent(worldRoot, false);
            telegraphObject.transform.position = spawnPosition + new Vector3(0f, 0f, 0.01f);
            telegraphObject.transform.localScale = new Vector3(0.3f, 0.3f, 1f);

            SpriteRenderer telegraphRenderer = telegraphObject.AddComponent<SpriteRenderer>();
            telegraphRenderer.sprite = ringSprite;
            telegraphRenderer.sortingOrder = 12;
            Color telegraphColor = isElite
                ? new Color(1f, 0.34f, 0.22f, 0.58f)
                : new Color(1f, 0.6f, 0.28f, 0.46f);
            telegraphRenderer.color = telegraphColor;

            float duration = isElite ? 0.28f : 0.22f;
            float elapsedTime = 0f;
            while (elapsedTime < duration)
            {
                float t = elapsedTime / duration;
                float scaleValue = Mathf.Lerp(0.3f, (isElite ? 2.1f : 1.75f) * scale, t);
                telegraphObject.transform.localScale = new Vector3(scaleValue, scaleValue, 1f);
                telegraphRenderer.color = new Color(
                    telegraphColor.r,
                    telegraphColor.g,
                    telegraphColor.b,
                    Mathf.Lerp(0.52f, 0.02f, t));
                elapsedTime += Time.deltaTime;
                yield return null;
            }

            if (telegraphObject != null)
            {
                Destroy(telegraphObject);
            }

            if (!running)
            {
                yield break;
            }

            CreateEnemyAt(spawnPosition, scale, pressure, archetype, isElite);
        }

        private void CreateEnemyAt(
            Vector3 spawnPosition,
            float scale,
            float pressure,
            int archetype,
            bool isElite,
            int splitGeneration = 0)
        {
            if (!running || worldRoot == null)
            {
                return;
            }

            GameObject enemyObject = new GameObject("Enemy");
            enemyObject.transform.SetParent(worldRoot, false);
            enemyObject.transform.position = spawnPosition;
            enemyObject.transform.localScale = new Vector3(scale, scale, 1f);

            SpriteRenderer renderer = enemyObject.AddComponent<SpriteRenderer>();
            renderer.sortingOrder = isElite ? 16 : 14;
            int visualType = Random.Range(0, 3);
            float hpFactor = 1f;
            float speedFactor = 1f;
            float radiusFactor = 1f;
            Color baseColor;

            if (isElite)
            {
                renderer.sprite = diamondSprite != null ? diamondSprite : (circleSprite != null ? circleSprite : squareSprite);
                baseColor = Color.Lerp(
                    new Color(1f, 0.62f, 0.2f, 1f),
                    new Color(1f, 0.22f, 0.2f, 1f),
                    pressure);
                hpFactor = 4.8f;
                speedFactor = 1.28f;
                radiusFactor = 1.3f;
            }
            else if (archetype == EnemyArchetypeDasher)
            {
                renderer.sprite = diamondSprite != null ? diamondSprite : squareSprite;
                baseColor = Color.Lerp(
                    new Color(1f, 0.76f, 0.36f, 1f),
                    new Color(1f, 0.44f, 0.24f, 1f),
                    pressure);
                hpFactor = 1f;
                speedFactor = 1.3f;
            }
            else if (archetype == EnemyArchetypeOrbiter)
            {
                renderer.sprite = ringSprite != null ? ringSprite : (circleSprite != null ? circleSprite : squareSprite);
                baseColor = Color.Lerp(
                    new Color(0.94f, 0.58f, 0.9f, 1f),
                    new Color(0.82f, 0.32f, 0.92f, 1f),
                    pressure);
                hpFactor = 1.1f;
                speedFactor = 1.14f;
                radiusFactor = 1.08f;
            }
            else if (archetype == EnemyArchetypeTank)
            {
                renderer.sprite = circleSprite != null ? circleSprite : squareSprite;
                baseColor = Color.Lerp(
                    new Color(0.9f, 0.34f, 0.32f, 1f),
                    new Color(0.78f, 0.14f, 0.2f, 1f),
                    pressure);
                hpFactor = 2.35f;
                speedFactor = 0.86f;
                radiusFactor = 1.22f;
            }
            else if (archetype == EnemyArchetypeSplitter)
            {
                renderer.sprite = diamondSprite != null ? diamondSprite : squareSprite;
                baseColor = Color.Lerp(
                    new Color(0.98f, 0.8f, 0.34f, 1f),
                    new Color(0.95f, 0.5f, 0.2f, 1f),
                    pressure);
                hpFactor = splitGeneration > 0 ? 0.62f : 1.05f;
                speedFactor = splitGeneration > 0 ? 1.35f : 1.1f;
                radiusFactor = splitGeneration > 0 ? 0.72f : 1.04f;
            }
            else if (visualType == 0)
            {
                renderer.sprite = circleSprite != null ? circleSprite : squareSprite;
                baseColor = Color.Lerp(
                    new Color(0.95f, 0.47f, 0.34f, 1f),
                    new Color(0.91f, 0.21f, 0.23f, 1f),
                    pressure);
                hpFactor = 1.15f;
                speedFactor = 0.94f;
            }
            else if (visualType == 1)
            {
                renderer.sprite = diamondSprite != null ? diamondSprite : squareSprite;
                baseColor = Color.Lerp(
                    new Color(1f, 0.72f, 0.32f, 1f),
                    new Color(0.96f, 0.37f, 0.24f, 1f),
                    pressure);
                hpFactor = 0.92f;
                speedFactor = 1.14f;
            }
            else
            {
                renderer.sprite = circleSprite != null ? circleSprite : squareSprite;
                baseColor = Color.Lerp(
                    new Color(0.95f, 0.6f, 0.25f, 1f),
                    new Color(0.95f, 0.27f, 0.3f, 1f),
                    pressure);
                hpFactor = 1.05f;
                speedFactor = 1.03f;
            }

            renderer.color = baseColor;

            if (ringSprite != null)
            {
                GameObject core = new GameObject("EnemyCore");
                core.transform.SetParent(enemyObject.transform, false);
                core.transform.localPosition = Vector3.zero;
                float coreScale = isElite ? 0.74f : 0.55f;
                core.transform.localScale = new Vector3(coreScale, coreScale, 1f);
                SpriteRenderer coreRenderer = core.AddComponent<SpriteRenderer>();
                coreRenderer.sprite = ringSprite;
                coreRenderer.sortingOrder = isElite ? 17 : 15;
                coreRenderer.color = isElite
                    ? new Color(1f, 0.92f, 0.68f, 0.84f)
                    : new Color(1f, 0.97f, 0.82f, 0.75f);
            }

            if (!isElite && circleSprite != null && visualType != 1 && archetype != EnemyArchetypeOrbiter)
            {
                GameObject eyeL = new GameObject("EyeL");
                eyeL.transform.SetParent(enemyObject.transform, false);
                eyeL.transform.localPosition = new Vector3(-0.12f, 0.08f, 0f);
                eyeL.transform.localScale = new Vector3(0.2f, 0.2f, 1f);
                SpriteRenderer eyeLRenderer = eyeL.AddComponent<SpriteRenderer>();
                eyeLRenderer.sprite = circleSprite;
                eyeLRenderer.sortingOrder = 16;
                eyeLRenderer.color = new Color(0.15f, 0.08f, 0.08f, 0.86f);

                GameObject eyeR = new GameObject("EyeR");
                eyeR.transform.SetParent(enemyObject.transform, false);
                eyeR.transform.localPosition = new Vector3(0.12f, 0.08f, 0f);
                eyeR.transform.localScale = new Vector3(0.2f, 0.2f, 1f);
                SpriteRenderer eyeRRenderer = eyeR.AddComponent<SpriteRenderer>();
                eyeRRenderer.sprite = circleSprite;
                eyeRRenderer.sortingOrder = 16;
                eyeRRenderer.color = new Color(0.15f, 0.08f, 0.08f, 0.86f);
            }

            Enemy enemy = new Enemy
            {
                Transform = enemyObject.transform,
                Renderer = renderer,
                BaseColor = baseColor,
                Hp = (24f + (elapsed * 0.22f)) * scale * hpFactor,
                Speed = (1.22f + (pressure * 1.72f) + Random.Range(-0.14f, 0.1f)) * difficultyScale * 0.8f * speedFactor,
                Radius = 0.38f * scale * radiusFactor,
                SpinSpeed = Random.Range(-100f, 100f),
                Archetype = archetype,
                AbilityTimer = Random.Range(0.8f, 1.8f),
                BurstTimer = 0f,
                BurstDirection = Vector2.zero,
                OrbitRadius = Random.Range(2f, 3.2f),
                SplitGeneration = splitGeneration,
                IsElite = isElite
            };

            enemies.Add(enemy);
        }

        private void UpdateEnemies(float deltaTime)
        {
            if (player == null)
            {
                return;
            }

            Vector3 playerPosition = player.position;
            for (int i = enemies.Count - 1; i >= 0; i--)
            {
                Enemy enemy = enemies[i];
                if (enemy == null || enemy.Transform == null)
                {
                    enemies.RemoveAt(i);
                    continue;
                }

                Vector3 enemyPosition = enemy.Transform.position;
                Vector3 toPlayer = playerPosition - enemyPosition;
                float distance = toPlayer.magnitude;
                Vector3 moveDirection = distance > 0.001f ? toPlayer / distance : Vector3.zero;
                float speedMultiplier = 1f;
                float pressure = GetHardPressure();
                float aggression = 1f + (pressure * 0.12f);

                if (enemy.Archetype == EnemyArchetypeDasher)
                {
                    enemy.AbilityTimer -= deltaTime;
                    if (enemy.BurstTimer <= 0f && enemy.AbilityTimer <= 0f && distance > 0.2f)
                    {
                        enemy.BurstTimer = Random.Range(0.2f, 0.32f);
                        enemy.AbilityTimer = Random.Range(1.15f, 1.9f);
                        enemy.BurstDirection = moveDirection.sqrMagnitude > 0.001f
                            ? new Vector2(moveDirection.x, moveDirection.y)
                            : Vector2.up;
                    }

                    if (enemy.BurstTimer > 0f)
                    {
                        enemy.BurstTimer -= deltaTime;
                        moveDirection = new Vector3(enemy.BurstDirection.x, enemy.BurstDirection.y, 0f);
                        speedMultiplier = 2.2f;
                    }
                }
                else if (enemy.Archetype == EnemyArchetypeOrbiter)
                {
                    Vector3 radial = moveDirection;
                    Vector3 tangent = new Vector3(-radial.y, radial.x, 0f);
                    float desiredRadius = enemy.OrbitRadius;
                    float radialPush = Mathf.Clamp((distance - desiredRadius) * 1.75f, -1.8f, 1.8f);
                    moveDirection = ((tangent * Mathf.Sign(enemy.SpinSpeed)) + (radial * radialPush)).normalized;
                    speedMultiplier = 1.12f;
                }
                else if (enemy.Archetype == EnemyArchetypeTank)
                {
                    speedMultiplier = 0.9f;
                }

                if (enemy.IsElite)
                {
                    enemy.AbilityTimer -= deltaTime;
                    if (enemy.AbilityTimer <= 0f && distance > 0.2f)
                    {
                        enemy.AbilityTimer = Random.Range(0.9f, 1.4f);
                        enemy.BurstTimer = Random.Range(0.2f, 0.34f);
                        enemy.BurstDirection = moveDirection.sqrMagnitude > 0.001f
                            ? new Vector2(moveDirection.x, moveDirection.y)
                            : Vector2.up;
                    }

                    if (enemy.BurstTimer > 0f)
                    {
                        enemy.BurstTimer -= deltaTime;
                        moveDirection = new Vector3(enemy.BurstDirection.x, enemy.BurstDirection.y, 0f);
                        speedMultiplier = Mathf.Max(speedMultiplier, 1.95f);
                    }
                }

                if (moveDirection.sqrMagnitude > 0.0001f)
                {
                    enemy.Transform.position += moveDirection.normalized * enemy.Speed * speedMultiplier * aggression * deltaTime;
                }

                enemy.Transform.Rotate(0f, 0f, enemy.SpinSpeed * deltaTime);
                if (enemy.Renderer != null)
                {
                    float glow = 0.55f + (0.45f * Mathf.Sin((statusPulseTimer * 5.2f) + (i * 0.7f)));
                    Color targetColor = enemy.BaseColor * (0.86f + (glow * 0.16f));
                    if (enemy.BurstTimer > 0f)
                    {
                        targetColor = Color.Lerp(targetColor, new Color(1f, 0.88f, 0.52f, 1f), 0.34f);
                    }

                    if (enemy.IsElite)
                    {
                        float elitePulse = 0.5f + (0.5f * Mathf.Sin((statusPulseTimer * 9f) + (i * 0.4f)));
                        targetColor = Color.Lerp(targetColor, new Color(1f, 0.42f, 0.2f, 1f), 0.2f + (elitePulse * 0.2f));
                    }

                    enemy.Renderer.color = Color.Lerp(
                        enemy.Renderer.color,
                        targetColor,
                        deltaTime * 7.5f);
                }

                float updatedDistance = Vector3.Distance(enemy.Transform.position, playerPosition);
                float hitDistance = enemy.Radius + PlayerRadius;
                if (updatedDistance <= hitDistance && contactDamageTimer <= 0f)
                {
                    float damage = 7.2f + (elapsed * 0.055f);
                    if (enemy.Archetype == EnemyArchetypeTank)
                    {
                        damage *= 1.16f;
                    }
                    else if (enemy.Archetype == EnemyArchetypeDasher && enemy.BurstTimer > 0f)
                    {
                        damage *= 1.18f;
                    }

                    if (enemy.IsElite)
                    {
                        damage *= 1.24f;
                    }

                    DealPlayerDamage(damage);
                    contactDamageTimer = enemy.IsElite ? 0.44f : 0.52f;
                }
                else if (enemy.IsElite && updatedDistance <= hitDistance + 0.75f && contactDamageTimer <= 0f)
                {
                    float auraDamage = 3.6f + (elapsed * 0.028f);
                    DealPlayerDamage(auraDamage);
                    contactDamageTimer = 0.42f;
                }
            }
        }

        private void DealPlayerDamage(float damage)
        {
            if (!running || invulnerabilityTimer > 0f)
            {
                return;
            }

            playerHp = Mathf.Max(0f, playerHp - damage);
            invulnerabilityTimer = Mathf.Lerp(0.88f, 0.66f, GetHardPressure());
            cameraShake = Mathf.Max(cameraShake, 0.18f);

            if (playerRenderer != null)
            {
                playerRenderer.color = new Color(1f, 0.45f, 0.45f, 1f);
            }

            if (contractActive && contractType == ContractTypePerfect)
            {
                contractFailedByHit = true;
            }

            feverCharge = Mathf.Max(0f, feverCharge - 18f);
            if (feverDurationRemaining > 0f)
            {
                feverDurationRemaining = Mathf.Max(0f, feverDurationRemaining - 2f);
            }

            SetStatusMessage("Hit! -" + Mathf.CeilToInt(damage) + " HP", 0.9f);
            SpawnFloatingWorldText(
                (player != null ? player.position : Vector3.zero) + new Vector3(0f, 0.45f, 0f),
                "-" + Mathf.CeilToInt(damage),
                new Color(1f, 0.58f, 0.52f, 1f),
                30f,
                0.42f);
            SpawnImpactFlash(
                player != null ? player.position : Vector3.zero,
                new Color(1f, 0.3f, 0.32f, 0.35f),
                2.2f,
                0.12f,
                25);
            SpawnFxBurst(
                player != null ? player.position : Vector3.zero,
                new Color(1f, 0.48f, 0.42f, 0.65f),
                8,
                2.6f,
                0.2f,
                0.28f,
                23);

            if (playerHp <= 0f)
            {
                EndRun(false);
            }
        }

        private void AutoFire(float deltaTime)
        {
            attackTimer -= deltaTime;
            if (attackTimer > 0f)
            {
                return;
            }

            Enemy target = FindNearestEnemy(out Vector2 direction);
            if (target == null)
            {
                attackTimer = 0.1f;
                return;
            }

            int shotCount = Mathf.Max(1, projectileCount);
            int pattern = ChooseAttackPattern(shotCount);
            float cooldownFactor = 1f;

            if (pattern == 0)
            {
                float spread = shotCount <= 1 ? 0f : Mathf.Min(16f, 5f + ((shotCount - 1) * 2.2f));
                FireSpreadVolley(direction, shotCount, spread);
            }
            else if (pattern == 1)
            {
                float spread = Mathf.Min(26f, 10f + ((shotCount - 1) * 2.8f));
                FireSpreadVolley(direction, shotCount + 1, spread);
                FireSingleProjectile(Rotate(direction, -30f));
                FireSingleProjectile(Rotate(direction, 30f));
                cooldownFactor = 1.06f;
            }
            else if (pattern == 2)
            {
                int arcCount = Mathf.Clamp(shotCount + 3, 4, 8);
                FireSpreadVolley(direction, arcCount, 44f);
                cooldownFactor = 1.1f;
            }
            else if (pattern == 3)
            {
                float spread = shotCount <= 1 ? 0f : Mathf.Min(12f, 4f + ((shotCount - 1) * 1.6f));
                FireSpreadVolley(direction, shotCount, spread);
                FireSingleProjectile(Rotate(direction, 90f));
                FireSingleProjectile(Rotate(direction, -90f));
                FireSingleProjectile(Rotate(direction, 180f));
                cooldownFactor = 1.14f;
            }

            if (pattern == 4)
            {
                FireSpreadVolley(direction, Mathf.Clamp(shotCount + 1, 2, 7), 20f);
                FireSingleProjectile(Rotate(direction, 45f));
                FireSingleProjectile(Rotate(direction, -45f));
                FireSingleProjectile(Rotate(direction, 135f));
                FireSingleProjectile(Rotate(direction, -135f));
                cooldownFactor = 1.2f;
            }
            else if (pattern == 5)
            {
                FireSpreadVolley(direction, Mathf.Clamp(shotCount + 2, 3, 8), 20f);
                FireSingleProjectile(Rotate(direction, 180f));
                FireSingleProjectile(Rotate(direction, 150f));
                FireSingleProjectile(Rotate(direction, -150f));
                cooldownFactor = 1.16f;
            }

            attackTimer = GetEffectiveAttackCooldown() * cooldownFactor * Random.Range(0.95f, 1.06f);
        }

        private int ChooseAttackPattern(int shotCount)
        {
            attackPatternIndex += 1;

            const int patternCount = 6;
            int candidate;
            if (feverDurationRemaining > 0f && Random.value < 0.46f)
            {
                candidate = Random.value < 0.5f ? 4 : 5;
            }
            else if (shotCount <= 1 && Random.value < 0.5f)
            {
                candidate = Random.value < 0.5f ? 0 : 1;
            }
            else
            {
                int stride = 1 + Mathf.Abs((kills + level + attackPatternIndex) % 3);
                candidate = (attackPatternIndex * stride + Random.Range(0, patternCount)) % patternCount;
            }

            if (candidate == lastAttackPattern)
            {
                candidate = (candidate + 1 + (attackPatternIndex % 2)) % patternCount;
            }

            lastAttackPattern = candidate;
            return candidate;
        }

        private void FireSpreadVolley(Vector2 direction, int shotCount, float spread)
        {
            shotCount = Mathf.Max(1, shotCount);
            for (int i = 0; i < shotCount; i++)
            {
                float offset = shotCount <= 1 ? 0f : Mathf.Lerp(-spread, spread, i / (float)(shotCount - 1));
                FireSingleProjectile(Rotate(direction, offset));
            }
        }

        private void FireSingleProjectile(Vector2 direction)
        {
            if (player == null)
            {
                return;
            }

            Vector2 normalized = direction.sqrMagnitude > 0.0001f
                ? direction.normalized
                : Vector2.right;
            Vector3 spawnPosition = player.position + new Vector3(normalized.x, normalized.y, 0f) * 0.65f;
            SpawnProjectile(spawnPosition, normalized);
        }

        private Enemy FindNearestEnemy(out Vector2 direction)
        {
            direction = Vector2.right;
            Enemy nearest = null;
            float bestDistanceSq = float.MaxValue;

            if (player == null)
            {
                return null;
            }

            Vector3 playerPosition = player.position;
            for (int i = 0; i < enemies.Count; i++)
            {
                Enemy enemy = enemies[i];
                if (enemy == null || enemy.Transform == null)
                {
                    continue;
                }

                Vector3 offset = enemy.Transform.position - playerPosition;
                float distanceSq = offset.sqrMagnitude;
                if (distanceSq >= bestDistanceSq)
                {
                    continue;
                }

                nearest = enemy;
                bestDistanceSq = distanceSq;
                direction = offset.sqrMagnitude > 0.0001f
                    ? new Vector2(offset.x, offset.y).normalized
                    : Vector2.right;
            }

            return nearest;
        }

        private void SpawnProjectile(Vector3 position, Vector2 direction)
        {
            GameObject projectileObject = new GameObject("Projectile");
            projectileObject.transform.SetParent(worldRoot, false);
            projectileObject.transform.position = position;
            projectileObject.transform.localScale = new Vector3(0.34f, 0.34f, 1f);
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            projectileObject.transform.rotation = Quaternion.Euler(0f, 0f, angle - 90f);

            SpriteRenderer renderer = projectileObject.AddComponent<SpriteRenderer>();
            renderer.sprite = diamondSprite != null ? diamondSprite : squareSprite;
            renderer.sortingOrder = 18;
            renderer.color = new Color(0.98f, 0.95f, 0.64f, 1f);

            Projectile projectile = new Projectile
            {
                Transform = projectileObject.transform,
                Direction = direction.normalized,
                Damage = projectileDamage * GetProjectileDamageMultiplier(),
                Lifetime = 1.35f,
                Radius = 0.15f
            };

            projectiles.Add(projectile);

            SpawnFxBurst(
                position - new Vector3(direction.x, direction.y, 0f) * 0.2f,
                new Color(1f, 0.92f, 0.62f, 0.7f),
                2,
                1.5f,
                0.22f,
                0.16f,
                17);
        }

        private void UpdateProjectiles(float deltaTime)
        {
            for (int i = projectiles.Count - 1; i >= 0; i--)
            {
                Projectile projectile = projectiles[i];
                if (projectile == null || projectile.Transform == null)
                {
                    projectiles.RemoveAt(i);
                    continue;
                }

                projectile.Lifetime -= deltaTime;
                projectile.Transform.position +=
                    new Vector3(projectile.Direction.x, projectile.Direction.y, 0f) * projectileSpeed * deltaTime;
                projectile.Transform.Rotate(0f, 0f, 480f * deltaTime);

                Vector3 projectilePosition = projectile.Transform.position;
                if (Random.value < 0.42f)
                {
                    SpawnFxBurst(
                        projectilePosition,
                        new Color(1f, 0.92f, 0.66f, 0.38f),
                        1,
                        0.45f,
                        0.12f,
                        0.14f,
                        17);
                }

                if (projectile.Lifetime <= 0f || projectilePosition.sqrMagnitude > 360f)
                {
                    DestroyProjectileAt(i);
                    continue;
                }

                bool consumed = false;
                for (int e = enemies.Count - 1; e >= 0; e--)
                {
                    Enemy enemy = enemies[e];
                    if (enemy == null || enemy.Transform == null)
                    {
                        continue;
                    }

                    float distance = Vector3.Distance(projectilePosition, enemy.Transform.position);
                    if (distance > projectile.Radius + enemy.Radius)
                    {
                        continue;
                    }

                    DamageEnemy(e, projectile.Damage, projectile.Direction);
                    DestroyProjectileAt(i);
                    consumed = true;
                    break;
                }

                if (consumed)
                {
                    continue;
                }
            }
        }

        private void DestroyProjectileAt(int index)
        {
            if (index < 0 || index >= projectiles.Count)
            {
                return;
            }

            Projectile projectile = projectiles[index];
            if (projectile != null && projectile.Transform != null)
            {
                Destroy(projectile.Transform.gameObject);
            }

            projectiles.RemoveAt(index);
        }

        private void DamageEnemy(int enemyIndex, float damage, Vector2 hitDirection)
        {
            if (enemyIndex < 0 || enemyIndex >= enemies.Count)
            {
                return;
            }

            Enemy enemy = enemies[enemyIndex];
            if (enemy == null || enemy.Transform == null)
            {
                enemies.RemoveAt(enemyIndex);
                return;
            }

            enemy.Hp -= damage;
            if (enemy.Hp > 0f)
            {
                enemy.Transform.position += new Vector3(hitDirection.x, hitDirection.y, 0f) * 0.1f;
                SpawnImpactFlash(
                    enemy.Transform.position,
                    enemy.IsElite ? new Color(1f, 0.62f, 0.3f, 0.65f) : new Color(1f, 0.82f, 0.42f, 0.55f),
                    enemy.Radius * 1.8f,
                    0.08f,
                    22);
                return;
            }

            Vector3 deathPosition = enemy.Transform.position;
            bool wasElite = enemy.IsElite;
            int archetype = enemy.Archetype;
            int splitGeneration = enemy.SplitGeneration;
            Destroy(enemy.Transform.gameObject);
            enemies.RemoveAt(enemyIndex);

            if (archetype == EnemyArchetypeSplitter && splitGeneration <= 0)
            {
                SpawnSplitChildren(deathPosition);
            }

            OnEnemyKilled(deathPosition, wasElite, archetype);
        }

        private void OnEnemyKilled(Vector3 position, bool wasElite, int archetype)
        {
            if (Time.time <= streakExpiresAt)
            {
                streakCount += 1;
            }
            else
            {
                streakCount = 1;
            }

            streakExpiresAt = Time.time + StreakWindowSeconds;
            streakMultiplier = Mathf.Clamp(1 + Mathf.FloorToInt((streakCount - 1) / 6f), 1, 4);

            kills += 1;
            int coinGain = Mathf.Max(1, Mathf.RoundToInt(GetCoinMultiplier() * (wasElite ? 3.2f : 1f)));
            runCoins += coinGain;
            int baseScoreGain = 10 + (level * 2);
            if (archetype == EnemyArchetypeDasher || archetype == EnemyArchetypeOrbiter || archetype == EnemyArchetypeSplitter)
            {
                baseScoreGain += 4;
            }

            if (archetype == EnemyArchetypeTank)
            {
                baseScoreGain += 8;
            }

            if (wasElite)
            {
                baseScoreGain += 44;
            }

            float feverScoreMultiplier = feverDurationRemaining > 0f ? 1.65f : 1f;
            int scoreGain = Mathf.RoundToInt(baseScoreGain * streakMultiplier * feverScoreMultiplier);
            score += scoreGain;
            AddFeverCharge((wasElite ? 34f : 8f) + (streakMultiplier * 2.4f));
            NotifyContractKill();

            if (streakCount == 6 || streakCount == 12 || streakCount == 18)
            {
                SetStatusMessage("Streak x" + streakMultiplier, 0.8f);
            }
            else if (wasElite)
            {
                SetStatusMessage("Elite down.", 0.9f);
            }

            SpawnImpactFlash(
                position,
                wasElite ? new Color(1f, 0.66f, 0.36f, 0.68f) : new Color(0.42f, 1f, 0.62f, 0.55f),
                wasElite ? 2.5f : 1.8f,
                wasElite ? 0.18f : 0.11f,
                24);
            SpawnFxBurst(
                position,
                wasElite ? new Color(1f, 0.74f, 0.4f, 0.78f) : new Color(0.48f, 1f, 0.72f, 0.65f),
                wasElite ? 18 : 10,
                wasElite ? 4.8f : 3.2f,
                wasElite ? 0.22f : 0.16f,
                wasElite ? 0.34f : 0.24f,
                23);
            SpawnFloatingWorldText(
                position + new Vector3(0f, 0.35f, 0f),
                "+" + scoreGain + "  +" + coinGain + "c",
                wasElite ? new Color(1f, 0.84f, 0.48f, 1f) : new Color(1f, 0.96f, 0.65f, 1f),
                30f,
                0.48f);

            SpawnGem(position, 1);
            if (Random.value < 0.24f)
            {
                SpawnGem(position + new Vector3(Random.Range(-0.25f, 0.25f), Random.Range(-0.25f, 0.25f), 0f), 1);
            }

            if (Random.value < 0.08f)
            {
                SpawnGem(position + new Vector3(Random.Range(-0.35f, 0.35f), Random.Range(-0.35f, 0.35f), 0f), 2);
            }

            if (wasElite)
            {
                SpawnGem(position + new Vector3(Random.Range(-0.4f, 0.4f), Random.Range(-0.4f, 0.4f), 0f), 2);
                SpawnGem(position + new Vector3(Random.Range(-0.4f, 0.4f), Random.Range(-0.4f, 0.4f), 0f), 2);
            }
        }

        private void SpawnImpactFlash(
            Vector3 worldPosition,
            Color color,
            float scale,
            float duration,
            int sortingOrder)
        {
            if (worldRoot == null)
            {
                return;
            }

            StartCoroutine(AnimateImpactFlash(worldPosition, color, scale, duration, sortingOrder));
        }

        private IEnumerator AnimateImpactFlash(
            Vector3 worldPosition,
            Color color,
            float scale,
            float duration,
            int sortingOrder)
        {
            GameObject flashObject = new GameObject("ImpactFlash");
            flashObject.transform.SetParent(worldRoot, false);
            flashObject.transform.position = worldPosition;
            flashObject.transform.localScale = new Vector3(scale * 0.2f, scale * 0.2f, 1f);

            SpriteRenderer renderer = flashObject.AddComponent<SpriteRenderer>();
            renderer.sprite = ringSprite != null
                ? ringSprite
                : (circleSprite != null ? circleSprite : squareSprite);
            renderer.color = color;
            renderer.sortingOrder = sortingOrder;

            float elapsedTime = 0f;
            while (elapsedTime < duration)
            {
                float t = elapsedTime / duration;
                float pulseScale = Mathf.Lerp(0.2f, 1f, t);
                flashObject.transform.localScale = new Vector3(scale * pulseScale, scale * pulseScale, 1f);
                renderer.color = new Color(color.r, color.g, color.b, Mathf.Lerp(color.a, 0f, t));
                elapsedTime += Time.deltaTime;
                yield return null;
            }

            if (flashObject != null)
            {
                Destroy(flashObject);
            }
        }

        private void SpawnFloatingWorldText(Vector3 worldPosition, string message, Color color, float fontSize, float duration)
        {
            if (uiCanvas == null || uiFont == null)
            {
                return;
            }

            RectTransform canvasRect = uiCanvas.transform as RectTransform;
            if (canvasRect == null)
            {
                return;
            }

            Camera worldCamera = Camera.main;
            Vector3 screenPoint = worldCamera != null
                ? worldCamera.WorldToScreenPoint(worldPosition)
                : new Vector3(Screen.width * 0.5f, Screen.height * 0.5f, 0f);

            Vector2 localPoint;
            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(
                    canvasRect,
                    screenPoint,
                    uiCanvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : worldCamera,
                    out localPoint))
            {
                return;
            }

            Text floating = CreateText(uiCanvas.transform, "FloatingText", uiFont, Mathf.RoundToInt(fontSize), TextAnchor.MiddleCenter);
            floating.color = color;
            floating.text = message;
            ApplyTextChrome(
                floating,
                new Color(0f, 0f, 0f, 0.82f),
                new Vector2(2f, -2f),
                new Color(0f, 0f, 0f, 0.45f),
                new Vector2(0f, -1.3f));
            SetRect(
                floating.rectTransform,
                new Vector2(0.5f, 0.5f),
                new Vector2(0.5f, 0.5f),
                Vector2.zero,
                Vector2.zero);
            floating.rectTransform.anchoredPosition = localPoint;

            StartCoroutine(AnimateFloatingText(floating, duration));
        }

        private IEnumerator AnimateFloatingText(Text text, float duration)
        {
            if (text == null)
            {
                yield break;
            }

            RectTransform rect = text.rectTransform;
            Vector2 start = rect.anchoredPosition;
            Color startColor = text.color;
            float elapsedTime = 0f;

            while (elapsedTime < duration)
            {
                float t = elapsedTime / duration;
                rect.anchoredPosition = start + new Vector2(0f, Mathf.Lerp(0f, 92f, t));
                text.color = new Color(startColor.r, startColor.g, startColor.b, Mathf.Lerp(startColor.a, 0f, t));
                text.transform.localScale = Vector3.one * Mathf.Lerp(0.86f, 1.12f, Mathf.Sin(t * Mathf.PI));
                elapsedTime += Time.deltaTime;
                yield return null;
            }

            if (text != null)
            {
                Destroy(text.gameObject);
            }
        }

        private void SpawnPlayerTrail()
        {
            if (player == null || playerRenderer == null || worldRoot == null)
            {
                return;
            }

            GameObject ghost = new GameObject("PlayerTrail");
            ghost.transform.SetParent(worldRoot, false);
            ghost.transform.position = player.position;
            ghost.transform.rotation = player.rotation;
            ghost.transform.localScale = player.localScale * 0.84f;

            SpriteRenderer renderer = ghost.AddComponent<SpriteRenderer>();
            renderer.sprite = playerRenderer.sprite != null ? playerRenderer.sprite : circleSprite;
            renderer.sortingOrder = 19;
            renderer.color = new Color(0.35f, 0.93f, 1f, 0.24f);

            FxParticle particle = new FxParticle
            {
                Transform = ghost.transform,
                Renderer = renderer,
                Velocity = -lastMoveInput * 0.35f,
                Drag = 2.4f,
                SpinSpeed = 0f,
                Age = 0f,
                Lifetime = 0.24f,
                StartScale = ghost.transform.localScale.x,
                StartColor = renderer.color
            };

            fxParticles.Add(particle);
        }

        private void SpawnFxBurst(
            Vector3 center,
            Color color,
            int count,
            float speed,
            float size,
            float lifetime,
            int sortingOrder)
        {
            if (worldRoot == null)
            {
                return;
            }

            int safeCount = Mathf.Clamp(count, 1, 24);
            for (int i = 0; i < safeCount; i++)
            {
                Vector2 direction = Random.insideUnitCircle.normalized;
                if (direction.sqrMagnitude < 0.001f)
                {
                    direction = Vector2.up;
                }

                GameObject particleObject = new GameObject("FxParticle");
                particleObject.transform.SetParent(worldRoot, false);
                particleObject.transform.position = center;
                float scale = size * Random.Range(0.8f, 1.25f);
                particleObject.transform.localScale = new Vector3(scale, scale, 1f);

                SpriteRenderer renderer = particleObject.AddComponent<SpriteRenderer>();
                float shapePick = Random.value;
                if (shapePick < 0.34f && diamondSprite != null)
                {
                    renderer.sprite = diamondSprite;
                }
                else if (shapePick < 0.68f && circleSprite != null)
                {
                    renderer.sprite = circleSprite;
                }
                else
                {
                    renderer.sprite = squareSprite;
                }

                renderer.sortingOrder = sortingOrder;
                renderer.color = color;

                FxParticle particle = new FxParticle
                {
                    Transform = particleObject.transform,
                    Renderer = renderer,
                    Velocity = direction * (speed * Random.Range(0.65f, 1.35f)),
                    Drag = Random.Range(2.2f, 4.8f),
                    SpinSpeed = Random.Range(-280f, 280f),
                    Age = 0f,
                    Lifetime = lifetime * Random.Range(0.75f, 1.3f),
                    StartScale = scale,
                    StartColor = color
                };

                fxParticles.Add(particle);
            }
        }

        private void UpdateFxParticles(float deltaTime)
        {
            for (int i = fxParticles.Count - 1; i >= 0; i--)
            {
                FxParticle particle = fxParticles[i];
                if (particle == null || particle.Transform == null || particle.Renderer == null)
                {
                    fxParticles.RemoveAt(i);
                    continue;
                }

                particle.Age += deltaTime;
                if (particle.Age >= particle.Lifetime)
                {
                    Destroy(particle.Transform.gameObject);
                    fxParticles.RemoveAt(i);
                    continue;
                }

                float t = particle.Age / particle.Lifetime;
                particle.Velocity = Vector2.Lerp(particle.Velocity, Vector2.zero, deltaTime * particle.Drag);
                particle.Transform.position += new Vector3(particle.Velocity.x, particle.Velocity.y, 0f) * deltaTime;
                particle.Transform.Rotate(0f, 0f, particle.SpinSpeed * deltaTime);
                float scale = Mathf.Lerp(particle.StartScale, particle.StartScale * 0.25f, t);
                particle.Transform.localScale = new Vector3(scale, scale, 1f);
                particle.Renderer.color = new Color(
                    particle.StartColor.r,
                    particle.StartColor.g,
                    particle.StartColor.b,
                    Mathf.Lerp(particle.StartColor.a, 0f, t));
            }
        }

        private void SpawnGem(Vector3 position, int value)
        {
            GameObject gemObject = new GameObject("Gem");
            gemObject.transform.SetParent(worldRoot, false);
            gemObject.transform.position = position;
            gemObject.transform.localScale = value > 1
                ? new Vector3(0.3f, 0.3f, 1f)
                : new Vector3(0.24f, 0.24f, 1f);

            SpriteRenderer renderer = gemObject.AddComponent<SpriteRenderer>();
            renderer.sprite = value > 1
                ? (diamondSprite != null ? diamondSprite : squareSprite)
                : (circleSprite != null ? circleSprite : squareSprite);
            renderer.sortingOrder = 16;
            renderer.color = value > 1
                ? new Color(0.45f, 0.95f, 1f, 1f)
                : new Color(0.46f, 0.93f, 0.52f, 1f);

            Gem gem = new Gem
            {
                Transform = gemObject.transform,
                Value = Mathf.Max(1, value),
                Radius = 0.13f
            };

            gems.Add(gem);
        }

        private void UpdateGems(float deltaTime)
        {
            if (player == null)
            {
                return;
            }

            Vector3 playerPosition = player.position;
            for (int i = gems.Count - 1; i >= 0; i--)
            {
                Gem gem = gems[i];
                if (gem == null || gem.Transform == null)
                {
                    gems.RemoveAt(i);
                    continue;
                }

                Vector3 gemPosition = gem.Transform.position;
                Vector3 toPlayer = playerPosition - gemPosition;
                float distance = toPlayer.magnitude;

                if (distance <= pickupMagnetRadius && distance > 0.001f)
                {
                    Vector3 direction = toPlayer / distance;
                    float pullSpeed = 6f + (pickupMagnetRadius * 2f);
                    gem.Transform.position += direction * pullSpeed * deltaTime;
                    gemPosition = gem.Transform.position;
                    distance = Vector3.Distance(gemPosition, playerPosition);
                }

                if (distance <= gem.Radius + PlayerRadius)
                {
                    CollectGemAt(i);
                }
            }
        }

        private void CollectGemAt(int index)
        {
            if (index < 0 || index >= gems.Count)
            {
                return;
            }

            Gem gem = gems[index];
            int value = Mathf.Max(1, gem.Value);
            Vector3 collectPosition = gem.Transform != null ? gem.Transform.position : (player != null ? player.position : Vector3.zero);

            if (gem.Transform != null)
            {
                Destroy(gem.Transform.gameObject);
            }

            gems.RemoveAt(index);
            if (value > 1)
            {
                SpawnFxBurst(
                    collectPosition,
                    new Color(0.46f, 0.95f, 1f, 0.6f),
                    5,
                    1.8f,
                    0.12f,
                    0.2f,
                    20);
            }
            AddXp(value);
        }

        private void AddXp(int amount)
        {
            xp += Mathf.Max(1, amount);

            while (xp >= xpNext)
            {
                xp -= xpNext;
                level += 1;
                pendingUpgradeCount += 1;
                xpNext = Mathf.RoundToInt((xpNext * 1.24f) + 6f);
                cameraShake = Mathf.Max(cameraShake, 0.12f);
                SpawnImpactFlash(
                    player != null ? player.position : Vector3.zero,
                    new Color(0.36f, 0.82f, 1f, 0.45f),
                    2.8f,
                    0.18f,
                    23);
                SpawnFxBurst(
                    player != null ? player.position : Vector3.zero,
                    new Color(0.56f, 0.88f, 1f, 0.65f),
                    16,
                    3.8f,
                    0.2f,
                    0.36f,
                    24);
                SpawnFloatingWorldText(
                    (player != null ? player.position : Vector3.zero) + new Vector3(0f, 0.85f, 0f),
                    "LEVEL " + level,
                    new Color(0.84f, 0.96f, 1f, 1f),
                    38f,
                    0.58f);
            }

            if (pendingUpgradeCount > 0 && !selectingUpgrade && running)
            {
                OpenUpgradeOverlay();
            }
        }

        private int ChooseEnemyArchetype(float pressure)
        {
            float eliteChance = pressure > 0.2f
                ? Mathf.Lerp(0.006f, 0.072f, Mathf.InverseLerp(0.2f, 1f, pressure))
                : 0f;
            if (Random.value < eliteChance)
            {
                return EnemyArchetypeElite;
            }

            float roll = Random.value;
            float chaserGate = Mathf.Lerp(0.64f, 0.38f, pressure);
            float dasherGate = Mathf.Lerp(0.8f, 0.56f, pressure);
            float orbiterGate = Mathf.Lerp(0.93f, 0.78f, pressure);
            float tankGate = Mathf.Lerp(0.975f, 0.91f, pressure);

            if (roll < chaserGate)
            {
                return EnemyArchetypeChaser;
            }

            if (roll < dasherGate)
            {
                return EnemyArchetypeDasher;
            }

            if (roll < orbiterGate)
            {
                return EnemyArchetypeOrbiter;
            }

            if (roll < tankGate)
            {
                return EnemyArchetypeTank;
            }

            return EnemyArchetypeSplitter;
        }

        private float GetHardPressure()
        {
            float basePressure = Mathf.Clamp01(elapsed / RunDurationSeconds);
            float levelPressure = Mathf.Clamp01((level - 1) / 18f) * 0.18f;
            float contractPressure = Mathf.Clamp01(contractsCompleted / 9f) * 0.08f;
            return Mathf.Clamp01((basePressure + levelPressure + contractPressure) * runDifficultyMultiplier);
        }

        private void UpdateHardcoreWaves(float deltaTime, float pressure)
        {
            if (!running || player == null)
            {
                return;
            }

            assaultWaveTimer -= deltaTime;
            eliteHuntTimer -= deltaTime;
            majorEventCooldown = Mathf.Max(0f, majorEventCooldown - deltaTime);

            if (majorEventCooldown > 0f)
            {
                return;
            }

            int crowdBudget = pressure > 0.72f ? 20 : 15;
            if (enemies.Count > crowdBudget)
            {
                return;
            }

            if (assaultWaveTimer <= 0f && !contractActive)
            {
                SpawnAssaultWave(pressure);
                assaultWaveTimer = Mathf.Lerp(30f, 19f, pressure) * Random.Range(0.92f, 1.16f);
                eliteHuntTimer = Mathf.Max(eliteHuntTimer, 6f);
                majorEventCooldown = 13f;
            }
            else if (eliteHuntTimer <= 0f)
            {
                SpawnEliteHunterPack(pressure);
                eliteHuntTimer = Mathf.Lerp(42f, 26f, pressure) * Random.Range(0.94f, 1.14f);
                assaultWaveTimer = Mathf.Max(assaultWaveTimer, 6f);
                majorEventCooldown = 15f;
            }
        }

        private void SpawnAssaultWave(float pressure)
        {
            if (player == null)
            {
                return;
            }

            int count = Mathf.Clamp(Mathf.RoundToInt(Mathf.Lerp(2f, 5.5f, pressure)), 2, 6);
            float radius = EnemySpawnDistance + Random.Range(-0.6f, 0.6f);
            float startAngle = Random.Range(0f, Mathf.PI * 2f);

            for (int i = 0; i < count; i++)
            {
                float angle = startAngle + ((Mathf.PI * 2f) * (i / (float)count));
                Vector2 direction = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
                Vector3 spawnPosition = player.position + new Vector3(direction.x, direction.y, 0f) * radius;

                int archetype;
                float roll = Random.value;
                if (roll < 0.38f)
                {
                    archetype = EnemyArchetypeChaser;
                }
                else if (roll < 0.58f)
                {
                    archetype = EnemyArchetypeDasher;
                }
                else if (roll < 0.81f)
                {
                    archetype = EnemyArchetypeOrbiter;
                }
                else if (roll < 0.94f)
                {
                    archetype = EnemyArchetypeSplitter;
                }
                else
                {
                    archetype = EnemyArchetypeTank;
                }

                float scale = Random.Range(0.78f, 1.1f);
                StartCoroutine(SpawnEnemyWithTelegraph(spawnPosition, scale, pressure, archetype, false));
            }

            SetStatusMessage("Assault wave.", 1.2f);
        }

        private void SpawnEliteHunterPack(float pressure)
        {
            if (player == null)
            {
                return;
            }

            Vector2 axis = Random.insideUnitCircle.normalized;
            if (axis.sqrMagnitude < 0.001f)
            {
                axis = Vector2.up;
            }

            Vector3 center = player.position + new Vector3(axis.x, axis.y, 0f) * (EnemySpawnDistance + Random.Range(-0.8f, 0.8f));
            StartCoroutine(SpawnEnemyWithTelegraph(
                center,
                Random.Range(1.12f, 1.32f),
                pressure,
                EnemyArchetypeElite,
                true));

            int escorts = pressure > 0.82f ? 2 : 1;
            for (int i = 0; i < escorts; i++)
            {
                float angle = Random.Range(0f, Mathf.PI * 2f);
                Vector2 offset = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * Random.Range(0.75f, 1.4f);
                Vector3 escortSpawn = center + new Vector3(offset.x, offset.y, 0f);
                int escortType = Random.value < 0.45f ? EnemyArchetypeChaser : EnemyArchetypeOrbiter;
                StartCoroutine(SpawnEnemyWithTelegraph(
                    escortSpawn,
                    Random.Range(0.82f, 1.1f),
                    pressure,
                    escortType,
                    false));
            }

            SetStatusMessage("Elite hunter pack.", 1.2f);
        }

        private void SpawnSplitChildren(Vector3 position)
        {
            if (!running)
            {
                return;
            }

            float pressure = GetHardPressure();
            for (int i = 0; i < 2; i++)
            {
                Vector2 offset = Random.insideUnitCircle * Random.Range(0.18f, 0.36f);
                float scale = Random.Range(0.54f, 0.72f);
                CreateEnemyAt(
                    position + new Vector3(offset.x, offset.y, 0f),
                    scale,
                    pressure,
                    EnemyArchetypeSplitter,
                    false,
                    1);
            }
        }

        private float GetMoveSpeedMultiplier()
        {
            return feverDurationRemaining > 0f ? 1.22f : 1f;
        }

        private float GetEffectiveAttackCooldown()
        {
            float feverMultiplier = feverDurationRemaining > 0f ? 0.54f : 1f;
            return Mathf.Max(0.08f, attackCooldown * feverMultiplier);
        }

        private float GetProjectileDamageMultiplier()
        {
            return feverDurationRemaining > 0f ? 1.3f : 1f;
        }

        private float GetCoinMultiplier()
        {
            float multiplier = 1f + (metaEconomyLevel * 0.06f);
            if (feverDurationRemaining > 0f)
            {
                multiplier += 0.65f;
            }

            return multiplier;
        }

        private void AddFeverCharge(float amount)
        {
            if (!running)
            {
                return;
            }

            if (feverDurationRemaining > 0f)
            {
                return;
            }

            feverCharge = Mathf.Clamp(feverCharge + (Mathf.Max(0f, amount) * feverChargeMultiplier), 0f, 100f);
            if (feverCharge >= 100f)
            {
                ActivateFever();
            }
        }

        private void ActivateFever()
        {
            feverCharge = 0f;
            feverDurationRemaining = 12f;
            feverActivations += 1;
            attackTimer = Mathf.Min(attackTimer, 0.04f);
            cameraShake = Mathf.Max(cameraShake, 0.2f);

            SetStatusMessage("FEVER online.", 1.2f);
            SpawnImpactFlash(
                player != null ? player.position : Vector3.zero,
                new Color(1f, 0.68f, 0.24f, 0.55f),
                3f,
                0.24f,
                25);
            SpawnFxBurst(
                player != null ? player.position : Vector3.zero,
                new Color(1f, 0.8f, 0.42f, 0.72f),
                22,
                4.4f,
                0.24f,
                0.4f,
                24);
        }

        private void UpdateFever(float deltaTime)
        {
            if (!running)
            {
                return;
            }

            if (feverDurationRemaining <= 0f)
            {
                return;
            }

            feverDurationRemaining = Mathf.Max(0f, feverDurationRemaining - deltaTime);
            if (player != null && Random.value < deltaTime * 22f)
            {
                SpawnFxBurst(
                    player.position + new Vector3(Random.Range(-0.16f, 0.16f), Random.Range(-0.16f, 0.16f), 0f),
                    new Color(1f, 0.8f, 0.45f, 0.4f),
                    1,
                    0.5f,
                    0.12f,
                    0.14f,
                    22);
            }

            if (feverDurationRemaining <= 0f)
            {
                SetStatusMessage("Fever ended.", 1f);
            }
        }

        private void NotifyContractKill()
        {
            if (!contractActive)
            {
                return;
            }

            if (contractType == ContractTypeCull || contractType == ContractTypePerfect)
            {
                contractProgress = kills - contractStartKills;
            }
            else if (contractType == ContractTypeScore)
            {
                contractProgress = score - contractStartScore;
            }
        }

        private void UpdateContracts()
        {
            if (!running)
            {
                return;
            }

            if (!contractActive)
            {
                if (elapsed >= nextContractAt)
                {
                    StartContract();
                }

                return;
            }

            if (contractType == ContractTypeScore)
            {
                contractProgress = Mathf.Max(contractProgress, score - contractStartScore);
            }
            else
            {
                contractProgress = Mathf.Max(contractProgress, kills - contractStartKills);
            }

            if (contractType == ContractTypePerfect && contractFailedByHit)
            {
                ResolveContract(false, false);
                return;
            }

            if (contractProgress >= contractTarget)
            {
                ResolveContract(true, false);
                return;
            }

            if (elapsed >= contractEndTime)
            {
                ResolveContract(false, true);
            }
        }

        private void StartContract()
        {
            contractActive = true;
            contractFailedByHit = false;
            contractProgress = 0;
            contractStartKills = kills;
            contractStartScore = score;

            float pressure = GetHardPressure();
            float roll = Random.value;
            float duration;

            if (roll < 0.48f)
            {
                contractType = ContractTypeCull;
                contractTarget = Mathf.RoundToInt(Mathf.Lerp(14f, 40f, pressure));
                duration = Mathf.Lerp(20f, 15f, pressure);
                contractRewardCoins = Mathf.RoundToInt(Mathf.Lerp(20f, 64f, pressure));
                contractRewardXp = Mathf.RoundToInt(Mathf.Lerp(18f, 46f, pressure));
            }
            else if (roll < 0.82f)
            {
                contractType = ContractTypeScore;
                contractTarget = Mathf.RoundToInt(Mathf.Lerp(420f, 3200f, pressure));
                duration = Mathf.Lerp(23f, 16f, pressure);
                contractRewardCoins = Mathf.RoundToInt(Mathf.Lerp(24f, 74f, pressure));
                contractRewardXp = Mathf.RoundToInt(Mathf.Lerp(20f, 54f, pressure));
            }
            else
            {
                contractType = ContractTypePerfect;
                contractTarget = Mathf.RoundToInt(Mathf.Lerp(10f, 30f, pressure));
                duration = Mathf.Lerp(18f, 13f, pressure);
                contractRewardCoins = Mathf.RoundToInt(Mathf.Lerp(28f, 82f, pressure));
                contractRewardXp = Mathf.RoundToInt(Mathf.Lerp(24f, 60f, pressure));
            }

            contractRewardCoins = Mathf.Max(1, Mathf.RoundToInt(contractRewardCoins * contractRewardMultiplier));
            contractRewardXp = Mathf.Max(1, Mathf.RoundToInt(contractRewardXp * contractRewardMultiplier));

            contractEndTime = elapsed + duration;
            nextContractAt = elapsed + Random.Range(22f, 30f);
            majorEventCooldown = Mathf.Max(majorEventCooldown, 5f);

            SetStatusMessage("Contract: " + GetContractShortName(), 1f);
            SpawnFloatingWorldText(
                (player != null ? player.position : Vector3.zero) + new Vector3(0f, 1.1f, 0f),
                "CONTRACT: " + GetContractShortName(),
                new Color(0.86f, 0.95f, 1f, 1f),
                30f,
                0.9f);
        }

        private void ResolveContract(bool success, bool timedOut)
        {
            if (!contractActive)
            {
                return;
            }

            string shortName = GetContractShortName();
            if (success)
            {
                contractsCompleted += 1;
                runCoins += contractRewardCoins;
                AddXp(contractRewardXp);
                AddFeverCharge(26f);

                SetStatusMessage("Contract clear +" + contractRewardCoins + "c", 1.2f);
                SpawnFloatingWorldText(
                    (player != null ? player.position : Vector3.zero) + new Vector3(0f, 0.9f, 0f),
                    "CLEAR " + shortName + " +" + contractRewardCoins + "c",
                    new Color(1f, 0.9f, 0.48f, 1f),
                    34f,
                    0.82f);
            }
            else
            {
                contractsFailed += 1;
                if (contractType == ContractTypePerfect && contractFailedByHit)
                {
                    SetStatusMessage("Contract failed.", 1f);
                }
                else if (timedOut)
                {
                    SetStatusMessage("Contract timed out.", 1f);
                }
                else
                {
                    SetStatusMessage("Contract failed.", 1f);
                }
            }

            contractActive = false;
            contractFailedByHit = false;
            contractType = 0;
            contractTarget = 0;
            contractProgress = 0;
            contractRewardCoins = 0;
            contractRewardXp = 0;
            contractEndTime = 0f;
        }

        private string GetContractShortName()
        {
            if (contractType == ContractTypeCull)
            {
                return "Blitz Cleanup";
            }

            if (contractType == ContractTypeScore)
            {
                return "Score Spike";
            }

            if (contractType == ContractTypePerfect)
            {
                return "Perfect Flow";
            }

            return "None";
        }

        private void OpenUpgradeOverlay()
        {
            if (!running || pendingUpgradeCount <= 0)
            {
                return;
            }

            selectingUpgrade = true;
            ResetPointerDrag();

            if (upgradeOverlay != null)
            {
                upgradeOverlay.SetActive(true);
            }

            if (upgradeTitle != null)
            {
                upgradeTitle.text = "LEVEL " + level + " UPGRADE";
            }

            if (upgradeSub != null)
            {
                upgradeSub.text = "Pick one. This choice defines the run.";
            }

            List<int> bucket = new List<int>(upgradePool.Count);
            for (int i = 0; i < upgradePool.Count; i++)
            {
                bucket.Add(i);
            }

            for (int slot = 0; slot < upgradeButtons.Length; slot++)
            {
                ButtonWithLabel button = upgradeButtons[slot];
                if (button == null)
                {
                    continue;
                }

                if (bucket.Count == 0)
                {
                    button.Button.gameObject.SetActive(false);
                    activeUpgradeChoices[slot] = null;
                    continue;
                }

                int pickIndex = Random.Range(0, bucket.Count);
                UpgradeDefinition definition = upgradePool[bucket[pickIndex]];
                bucket.RemoveAt(pickIndex);
                activeUpgradeChoices[slot] = definition;

                button.Button.gameObject.SetActive(true);
                button.Button.onClick.RemoveAllListeners();
                string choiceId = definition.Id;
                button.Button.onClick.AddListener(() => ChooseUpgrade(choiceId));
                button.Label.text = definition.Title + "\n" + definition.Description;
                if (button.Background != null)
                {
                    button.Background.color = GetUpgradeColor(definition.Id);
                }

                if (button.Icon != null)
                {
                    button.Icon.sprite = GetUpgradeIconSprite(definition.Id);
                    button.Icon.color = GetUpgradeIconColor(definition.Id);
                }

                if (button.IconGlow != null)
                {
                    button.IconGlow.color = GetUpgradeIconGlowColor(definition.Id);
                }
            }

            SetStatusMessage("Level up.", 1f);
            UpdateHud();
        }

        private void ChooseUpgrade(string upgradeId)
        {
            if (!selectingUpgrade)
            {
                return;
            }

            string appliedLabel = ApplyUpgrade(upgradeId);
            pendingUpgradeCount = Mathf.Max(0, pendingUpgradeCount - 1);

            selectingUpgrade = false;
            if (upgradeOverlay != null)
            {
                upgradeOverlay.SetActive(false);
            }

            SetStatusMessage("Upgrade: " + appliedLabel, 1f);

            if (pendingUpgradeCount > 0)
            {
                OpenUpgradeOverlay();
                return;
            }

            UpdateHud();
        }

        private string ApplyUpgrade(string upgradeId)
        {
            if (upgradeId == "atk_speed")
            {
                attackCooldown = Mathf.Max(0.14f, attackCooldown * 0.82f);
                return "Rapid Fire";
            }

            if (upgradeId == "atk_damage")
            {
                projectileDamage *= 1.24f;
                return "Heavy Rounds";
            }

            if (upgradeId == "move_speed")
            {
                moveSpeed *= 1.15f;
                return "Quick Feet";
            }

            if (upgradeId == "projectile_speed")
            {
                projectileSpeed *= 1.22f;
                return "Velocity Core";
            }

            if (upgradeId == "extra_projectile")
            {
                projectileCount = Mathf.Clamp(projectileCount + 1, 1, 7);
                return "Split Shot";
            }

            if (upgradeId == "vitality")
            {
                playerMaxHp += 22f;
                playerHp = Mathf.Min(playerMaxHp, playerHp + 22f);
                return "Vitality";
            }

            if (upgradeId == "heal")
            {
                playerHp = Mathf.Min(playerMaxHp, playerHp + 35f);
                return "Emergency Patch";
            }

            if (upgradeId == "magnet")
            {
                pickupMagnetRadius += 0.45f;
                return "Vacuum Field";
            }

            if (upgradeId == "fever_gain")
            {
                feverChargeMultiplier *= 1.22f;
                return "Overdrive Battery";
            }

            if (upgradeId == "contract_bonus")
            {
                contractRewardMultiplier *= 1.24f;
                return "Broker Link";
            }

            return "Adaptive Core";
        }

        private static Color GetUpgradeColor(string upgradeId)
        {
            if (upgradeId == "atk_speed" || upgradeId == "atk_damage" || upgradeId == "extra_projectile")
            {
                return new Color(0.2f, 0.35f, 0.62f, 0.97f);
            }

            if (upgradeId == "move_speed" || upgradeId == "magnet" || upgradeId == "projectile_speed")
            {
                return new Color(0.15f, 0.42f, 0.42f, 0.97f);
            }

            if (upgradeId == "vitality" || upgradeId == "heal")
            {
                return new Color(0.42f, 0.24f, 0.3f, 0.97f);
            }

            if (upgradeId == "fever_gain" || upgradeId == "contract_bonus")
            {
                return new Color(0.48f, 0.34f, 0.16f, 0.97f);
            }

            return new Color(0.14f, 0.29f, 0.52f, 0.97f);
        }

        private Sprite GetUpgradeIconSprite(string upgradeId)
        {
            if (upgradeId == "atk_speed" || upgradeId == "atk_damage" || upgradeId == "extra_projectile")
            {
                return diamondSprite != null ? diamondSprite : (circleSprite != null ? circleSprite : squareSprite);
            }

            if (upgradeId == "move_speed" || upgradeId == "magnet" || upgradeId == "projectile_speed")
            {
                return circleSprite != null ? circleSprite : squareSprite;
            }

            if (upgradeId == "vitality" || upgradeId == "heal")
            {
                return ringSprite != null ? ringSprite : (circleSprite != null ? circleSprite : squareSprite);
            }

            if (upgradeId == "fever_gain")
            {
                return ringSprite != null ? ringSprite : diamondSprite;
            }

            if (upgradeId == "contract_bonus")
            {
                return diamondSprite != null ? diamondSprite : circleSprite;
            }

            return circleSprite != null ? circleSprite : squareSprite;
        }

        private static Color GetUpgradeIconColor(string upgradeId)
        {
            if (upgradeId == "atk_speed" || upgradeId == "atk_damage" || upgradeId == "extra_projectile")
            {
                return new Color(0.94f, 0.97f, 1f, 1f);
            }

            if (upgradeId == "move_speed" || upgradeId == "magnet" || upgradeId == "projectile_speed")
            {
                return new Color(0.78f, 1f, 0.9f, 1f);
            }

            if (upgradeId == "vitality" || upgradeId == "heal")
            {
                return new Color(1f, 0.86f, 0.88f, 1f);
            }

            if (upgradeId == "fever_gain")
            {
                return new Color(1f, 0.9f, 0.68f, 1f);
            }

            if (upgradeId == "contract_bonus")
            {
                return new Color(1f, 0.95f, 0.72f, 1f);
            }

            return new Color(0.95f, 0.97f, 1f, 1f);
        }

        private static Color GetUpgradeIconGlowColor(string upgradeId)
        {
            if (upgradeId == "atk_speed" || upgradeId == "atk_damage" || upgradeId == "extra_projectile")
            {
                return new Color(0.36f, 0.58f, 1f, 0.4f);
            }

            if (upgradeId == "move_speed" || upgradeId == "magnet" || upgradeId == "projectile_speed")
            {
                return new Color(0.32f, 0.92f, 0.78f, 0.4f);
            }

            if (upgradeId == "vitality" || upgradeId == "heal")
            {
                return new Color(0.95f, 0.52f, 0.66f, 0.4f);
            }

            if (upgradeId == "fever_gain" || upgradeId == "contract_bonus")
            {
                return new Color(1f, 0.72f, 0.28f, 0.42f);
            }

            return new Color(0.36f, 0.58f, 1f, 0.4f);
        }

        private void UpdateCameraRig(Vector2 moveInput, float deltaTime)
        {
            Camera mainCamera = Camera.main;
            if (mainCamera == null)
            {
                return;
            }

            Vector3 targetBase = new Vector3(0f, 0f, -10f);
            if (player != null)
            {
                Vector3 playerPos = player.position;
                targetBase.x = (playerPos.x * 0.14f) + (moveInput.x * 0.24f);
                targetBase.y = (playerPos.y * 0.1f) + (moveInput.y * 0.18f);
            }

            cameraBasePosition = Vector3.Lerp(cameraBasePosition, targetBase, deltaTime * 4f);

            if (cameraShake > 0.001f)
            {
                cameraShake = Mathf.Max(0f, cameraShake - (deltaTime * 1.9f));
                Vector2 jitter = Random.insideUnitCircle * (cameraShake * 0.22f);
                cameraCurrentPosition = Vector3.Lerp(
                    cameraCurrentPosition,
                    cameraBasePosition + new Vector3(jitter.x, jitter.y, 0f),
                    deltaTime * 18f);
                mainCamera.transform.position = cameraCurrentPosition;
                float shakeZoom = feverDurationRemaining > 0f ? 4.8f : 5.1f;
                mainCamera.orthographicSize = Mathf.Lerp(mainCamera.orthographicSize, shakeZoom, deltaTime * 3.2f);
                return;
            }

            cameraCurrentPosition = Vector3.Lerp(cameraCurrentPosition, cameraBasePosition, deltaTime * 9f);
            mainCamera.transform.position = cameraCurrentPosition;
            float targetZoom = feverDurationRemaining > 0f ? 4.8f : 5.2f;
            mainCamera.orthographicSize = Mathf.Lerp(mainCamera.orthographicSize, targetZoom, deltaTime * 2.4f);
        }

        private void UpdateArenaPulse()
        {
            if (arenaBackRenderer == null || arenaMiddleRenderer == null || arenaGlowRenderer == null)
            {
                return;
            }

            float pressure = Mathf.Clamp01(elapsed / RunDurationSeconds);
            float wave = 0.5f + (0.5f * Mathf.Sin((statusPulseTimer * 0.85f) + (pressure * 2.2f)));
            float fastWave = 0.5f + (0.5f * Mathf.Sin((statusPulseTimer * 1.9f) + 1.1f));

            arenaBackRenderer.color = Color.Lerp(
                new Color(0.05f, 0.08f, 0.14f, 1f),
                new Color(0.1f, 0.1f, 0.18f, 1f),
                wave * 0.45f);
            arenaMiddleRenderer.color = Color.Lerp(
                new Color(0.08f, 0.13f, 0.23f, 0.94f),
                new Color(0.15f, 0.18f, 0.3f, 0.96f),
                (pressure * 0.6f) + (wave * 0.2f));
            arenaGlowRenderer.color = Color.Lerp(
                new Color(0.18f, 0.42f, 0.88f, 0.1f),
                new Color(0.22f, 0.62f, 0.98f, 0.24f),
                (wave * 0.6f) + (pressure * 0.4f));

            float pulseScale = 1f + (((wave * 0.02f) + (fastWave * 0.015f)) * (0.7f + (pressure * 0.6f)));
            arenaGlowRenderer.transform.localScale = new Vector3(14.2f * pulseScale, 10.2f * pulseScale, 1f);
        }

        private void UpdateAmbientField(float deltaTime)
        {
            if (ambientOrbs.Count <= 0)
            {
                return;
            }

            float pressure = Mathf.Clamp01(elapsed / RunDurationSeconds);
            for (int i = 0; i < ambientOrbs.Count; i++)
            {
                AmbientOrb orb = ambientOrbs[i];
                if (orb == null || orb.Transform == null || orb.Renderer == null)
                {
                    continue;
                }

                Vector3 position = orb.Transform.position;
                position.x += orb.Drift.x * deltaTime;
                position.y += orb.Drift.y * deltaTime;
                position.x += Mathf.Sin((statusPulseTimer * 0.7f) + orb.Phase) * orb.Sway * deltaTime;

                if (position.x < -13.2f) position.x = 13.2f;
                if (position.x > 13.2f) position.x = -13.2f;
                if (position.y < -10f) position.y = 10f;
                if (position.y > 10f) position.y = -10f;
                orb.Transform.position = position;

                float pulse = 0.5f + (0.5f * Mathf.Sin((statusPulseTimer * 1.8f) + orb.Phase));
                float scale = orb.BaseScale * (0.9f + (pulse * 0.18f) + (pressure * 0.1f));
                orb.Transform.localScale = new Vector3(scale, scale, 1f);
                orb.Renderer.color = Color.Lerp(
                    orb.BaseColor * 0.82f,
                    orb.BaseColor * (1.05f + (pressure * 0.2f)),
                    pulse);
            }
        }

        private void UpdateDangerOverlay()
        {
            if (dangerVignette == null)
            {
                return;
            }

            if (!running)
            {
                dangerVignette.enabled = false;
                return;
            }

            float hpRatio = playerMaxHp <= 0.01f ? 0f : Mathf.Clamp01(playerHp / playerMaxHp);
            float hpDanger = 1f - hpRatio;

            float nearestDistance = float.MaxValue;
            if (player != null)
            {
                Vector3 playerPos = player.position;
                for (int i = 0; i < enemies.Count; i++)
                {
                    Enemy enemy = enemies[i];
                    if (enemy == null || enemy.Transform == null)
                    {
                        continue;
                    }

                    float distance = Vector3.Distance(enemy.Transform.position, playerPos);
                    if (distance < nearestDistance)
                    {
                        nearestDistance = distance;
                    }
                }
            }

            float proximityDanger = nearestDistance == float.MaxValue
                ? 0f
                : Mathf.Clamp01(1f - (nearestDistance / 3.5f));
            float danger = Mathf.Clamp01(Mathf.Max(hpDanger * 0.95f, proximityDanger * 0.75f));
            float pulse = 0.55f + (0.45f * Mathf.Sin(statusPulseTimer * 8.2f));

            dangerVignette.color = new Color(
                0.85f,
                0.1f + (0.12f * (1f - pulse)),
                0.14f,
                danger * (0.12f + (0.18f * pulse)));
            dangerVignette.enabled = danger > 0.01f;
        }

        private static Vector2 Rotate(Vector2 input, float degrees)
        {
            float rad = degrees * Mathf.Deg2Rad;
            float sin = Mathf.Sin(rad);
            float cos = Mathf.Cos(rad);
            return new Vector2((input.x * cos) - (input.y * sin), (input.x * sin) + (input.y * cos));
        }

        private void BuildWorld()
        {
            if (worldRoot != null)
            {
                Destroy(worldRoot.gameObject);
            }

            squareSprite = CreateSquareSprite();
            circleSprite = CreateCircleSprite(64, 0.09f);
            diamondSprite = CreateDiamondSprite(64, 0.08f);
            ringSprite = CreateRingSprite(96, 0.58f, 0.9f, 0.08f);
            vignetteSprite = CreateVignetteSprite(256, 0.42f, 0.98f);
            worldRoot = new GameObject("SurvivorWorld").transform;
            ambientOrbs.Clear();

            arenaBackRenderer = CreateWorldQuad(
                "ArenaBack",
                Vector3.zero,
                new Vector3(26f, 20f, 1f),
                new Color(0.06f, 0.09f, 0.15f, 1f),
                -30);

            arenaMiddleRenderer = CreateWorldQuad(
                "ArenaMiddle",
                new Vector3(0f, -0.3f, 0f),
                new Vector3(18f, 13.5f, 1f),
                new Color(0.09f, 0.14f, 0.24f, 0.92f),
                -25);

            arenaGlowRenderer = CreateWorldQuad(
                "ArenaGlow",
                new Vector3(0f, 0f, 0f),
                new Vector3(14.2f, 10.2f, 1f),
                new Color(0.2f, 0.45f, 0.92f, 0.11f),
                -20);

            CreateWorldQuad(
                "ArenaScan",
                new Vector3(0f, 0f, 0f),
                new Vector3(22f, 0.25f, 1f),
                new Color(0.7f, 0.92f, 1f, 0.05f),
                -19);

            ambientRoot = new GameObject("AmbientRoot").transform;
            ambientRoot.SetParent(worldRoot, false);
            CreateAmbientOrbs();

            GameObject playerObject = new GameObject("Player");
            playerObject.transform.SetParent(worldRoot, false);
            playerObject.transform.position = Vector3.zero;
            playerObject.transform.localScale = new Vector3(0.95f, 0.95f, 1f);

            playerRenderer = playerObject.AddComponent<SpriteRenderer>();
            playerRenderer.sprite = circleSprite;
            playerRenderer.sortingOrder = 20;
            playerRenderer.color = new Color(0.35f, 0.93f, 1f, 1f);

            GameObject playerCoreObject = new GameObject("PlayerCore");
            playerCoreObject.transform.SetParent(playerObject.transform, false);
            playerCoreObject.transform.localPosition = new Vector3(0f, -0.04f, 0f);
            playerCoreObject.transform.localScale = new Vector3(0.5f, 0.5f, 1f);
            playerCoreRenderer = playerCoreObject.AddComponent<SpriteRenderer>();
            playerCoreRenderer.sprite = diamondSprite;
            playerCoreRenderer.sortingOrder = 21;
            playerCoreRenderer.color = new Color(0.95f, 0.98f, 1f, 0.9f);

            GameObject eyeLeft = new GameObject("EyeLeft");
            eyeLeft.transform.SetParent(playerObject.transform, false);
            eyeLeft.transform.localPosition = new Vector3(-0.15f, 0.1f, 0f);
            eyeLeft.transform.localScale = new Vector3(0.18f, 0.18f, 1f);
            playerEyeLeft = eyeLeft.AddComponent<SpriteRenderer>();
            playerEyeLeft.sprite = circleSprite;
            playerEyeLeft.sortingOrder = 22;
            playerEyeLeft.color = new Color(0.04f, 0.08f, 0.16f, 0.95f);

            GameObject eyeRight = new GameObject("EyeRight");
            eyeRight.transform.SetParent(playerObject.transform, false);
            eyeRight.transform.localPosition = new Vector3(0.15f, 0.1f, 0f);
            eyeRight.transform.localScale = new Vector3(0.18f, 0.18f, 1f);
            playerEyeRight = eyeRight.AddComponent<SpriteRenderer>();
            playerEyeRight.sprite = circleSprite;
            playerEyeRight.sortingOrder = 22;
            playerEyeRight.color = new Color(0.04f, 0.08f, 0.16f, 0.95f);

            player = playerObject.transform;
        }

        private SpriteRenderer CreateWorldQuad(string name, Vector3 position, Vector3 scale, Color color, int sortingOrder)
        {
            GameObject quad = new GameObject(name);
            quad.transform.SetParent(worldRoot, false);
            quad.transform.position = position;
            quad.transform.localScale = scale;

            SpriteRenderer renderer = quad.AddComponent<SpriteRenderer>();
            renderer.sprite = squareSprite;
            renderer.color = color;
            renderer.sortingOrder = sortingOrder;
            return renderer;
        }

        private void CreateAmbientOrbs()
        {
            if (ambientRoot == null)
            {
                return;
            }

            int orbCount = 30;
            for (int i = 0; i < orbCount; i++)
            {
                GameObject orbObject = new GameObject("AmbientOrb_" + i);
                orbObject.transform.SetParent(ambientRoot, false);
                orbObject.transform.position = new Vector3(Random.Range(-12f, 12f), Random.Range(-9f, 9f), 0f);

                float scale = Random.Range(0.35f, 2.3f);
                orbObject.transform.localScale = new Vector3(scale, scale, 1f);

                SpriteRenderer renderer = orbObject.AddComponent<SpriteRenderer>();
                renderer.sprite = circleSprite != null ? circleSprite : squareSprite;
                renderer.sortingOrder = -26 + Random.Range(0, 5);

                Color baseColor = Color.Lerp(
                    new Color(0.2f, 0.36f, 0.72f, 0.06f),
                    new Color(0.4f, 0.62f, 0.95f, 0.12f),
                    Random.value);
                renderer.color = baseColor;

                AmbientOrb orb = new AmbientOrb
                {
                    Transform = orbObject.transform,
                    Renderer = renderer,
                    Drift = new Vector2(Random.Range(-0.12f, 0.12f), Random.Range(-0.3f, -0.08f)),
                    Sway = Random.Range(0.05f, 0.28f),
                    Phase = Random.Range(0f, Mathf.PI * 2f),
                    BaseScale = scale,
                    BaseColor = baseColor
                };

                ambientOrbs.Add(orb);
            }
        }

        private static Sprite CreateSquareSprite()
        {
            Texture2D texture = new Texture2D(1, 1, TextureFormat.RGBA32, false);
            texture.SetPixel(0, 0, Color.white);
            texture.Apply();
            texture.filterMode = FilterMode.Bilinear;

            return Sprite.Create(
                texture,
                new Rect(0f, 0f, 1f, 1f),
                new Vector2(0.5f, 0.5f),
                1f);
        }

        private static Sprite CreateCircleSprite(int size, float feather)
        {
            Texture2D texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
            texture.filterMode = FilterMode.Bilinear;

            Vector2 center = new Vector2((size - 1) * 0.5f, (size - 1) * 0.5f);
            float radius = (size - 1) * 0.5f;
            float featherPixels = Mathf.Max(1f, radius * feather);

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float distance = Vector2.Distance(new Vector2(x, y), center);
                    float alpha = Mathf.Clamp01((radius - distance) / featherPixels);
                    texture.SetPixel(x, y, new Color(1f, 1f, 1f, alpha));
                }
            }

            texture.Apply();
            return Sprite.Create(
                texture,
                new Rect(0f, 0f, size, size),
                new Vector2(0.5f, 0.5f),
                size);
        }

        private static Sprite CreateDiamondSprite(int size, float feather)
        {
            Texture2D texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
            texture.filterMode = FilterMode.Bilinear;

            Vector2 center = new Vector2((size - 1) * 0.5f, (size - 1) * 0.5f);
            float radius = (size - 1) * 0.5f;
            float featherPixels = Mathf.Max(1f, radius * feather);

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float dx = Mathf.Abs(x - center.x) / radius;
                    float dy = Mathf.Abs(y - center.y) / radius;
                    float manhattan = dx + dy;
                    float alpha = Mathf.Clamp01((1f - manhattan) / (featherPixels / radius));
                    texture.SetPixel(x, y, new Color(1f, 1f, 1f, alpha));
                }
            }

            texture.Apply();
            return Sprite.Create(
                texture,
                new Rect(0f, 0f, size, size),
                new Vector2(0.5f, 0.5f),
                size);
        }

        private static Sprite CreateRingSprite(int size, float innerRadiusNorm, float outerRadiusNorm, float feather)
        {
            Texture2D texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
            texture.filterMode = FilterMode.Bilinear;

            Vector2 center = new Vector2((size - 1) * 0.5f, (size - 1) * 0.5f);
            float radius = (size - 1) * 0.5f;
            float inner = radius * Mathf.Clamp01(innerRadiusNorm);
            float outer = radius * Mathf.Clamp(outerRadiusNorm, innerRadiusNorm + 0.02f, 1f);
            float featherPixels = Mathf.Max(1f, radius * feather);

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float distance = Vector2.Distance(new Vector2(x, y), center);
                    float outerAlpha = Mathf.Clamp01((outer - distance) / featherPixels);
                    float innerAlpha = Mathf.Clamp01((distance - inner) / featherPixels);
                    float alpha = outerAlpha * innerAlpha;
                    texture.SetPixel(x, y, new Color(1f, 1f, 1f, alpha));
                }
            }

            texture.Apply();
            return Sprite.Create(
                texture,
                new Rect(0f, 0f, size, size),
                new Vector2(0.5f, 0.5f),
                size);
        }

        private static Sprite CreateVignetteSprite(int size, float innerRadiusNorm, float outerRadiusNorm)
        {
            Texture2D texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
            texture.filterMode = FilterMode.Bilinear;

            Vector2 center = new Vector2((size - 1) * 0.5f, (size - 1) * 0.5f);
            float radius = (size - 1) * 0.5f;
            float inner = radius * Mathf.Clamp(innerRadiusNorm, 0.1f, 0.95f);
            float outer = radius * Mathf.Clamp(outerRadiusNorm, innerRadiusNorm + 0.02f, 1f);
            float range = Mathf.Max(1f, outer - inner);

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float distance = Vector2.Distance(new Vector2(x, y), center);
                    float alpha = Mathf.Clamp01((distance - inner) / range);
                    texture.SetPixel(x, y, new Color(1f, 1f, 1f, alpha));
                }
            }

            texture.Apply();
            return Sprite.Create(
                texture,
                new Rect(0f, 0f, size, size),
                new Vector2(0.5f, 0.5f),
                size);
        }

        private void BuildUi()
        {
            GameObject canvasObject = new GameObject(
                "HUD",
                typeof(Canvas),
                typeof(CanvasScaler),
                typeof(GraphicRaycaster));

            uiCanvas = canvasObject.GetComponent<Canvas>();
            uiCanvas.renderMode = RenderMode.ScreenSpaceOverlay;

            CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;

            uiFont = LoadUiFont();

            GameObject sceneTint = CreatePanel(
                canvasObject.transform,
                "SceneTint",
                new Color(0.01f, 0.03f, 0.07f, 0.24f),
                false);
            SetRect(sceneTint.GetComponent<RectTransform>(), Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);

            GameObject topGlow = CreatePanel(
                canvasObject.transform,
                "TopGlow",
                new Color(0.24f, 0.74f, 0.95f, 0.2f),
                false);
            SetRect(
                topGlow.GetComponent<RectTransform>(),
                new Vector2(0f, 0.58f),
                new Vector2(1f, 1f),
                Vector2.zero,
                Vector2.zero);

            GameObject topStrip = CreatePanel(
                canvasObject.transform,
                "TopStrip",
                new Color(0.03f, 0.07f, 0.14f, 0.78f),
                false);
            SetRect(
                topStrip.GetComponent<RectTransform>(),
                new Vector2(0f, 1f),
                new Vector2(1f, 1f),
                new Vector2(0f, -288f),
                Vector2.zero);
            hudTopStripRect = topStrip.GetComponent<RectTransform>();

            levelText = CreateStatCard(
                topStrip.transform,
                "LevelCard",
                "LEVEL",
                uiFont,
                new Vector2(0.028f, 0.56f),
                new Vector2(0.327f, 0.96f),
                diamondSprite,
                ringSprite,
                new Color(0.9f, 0.97f, 1f, 1f),
                new Color(0.24f, 0.58f, 0.94f, 0.44f));

            timeText = CreateStatCard(
                topStrip.transform,
                "TimeCard",
                "TIME",
                uiFont,
                new Vector2(0.337f, 0.56f),
                new Vector2(0.663f, 0.96f),
                ringSprite,
                circleSprite,
                new Color(1f, 0.9f, 0.66f, 1f),
                new Color(0.94f, 0.54f, 0.22f, 0.4f));

            scoreText = CreateStatCard(
                topStrip.transform,
                "ScoreCard",
                "SCORE",
                uiFont,
                new Vector2(0.673f, 0.56f),
                new Vector2(0.972f, 0.96f),
                circleSprite,
                ringSprite,
                new Color(0.88f, 1f, 0.84f, 1f),
                new Color(0.26f, 0.84f, 0.62f, 0.38f));

            walletText = CreateText(topStrip.transform, "WalletText", uiFont, 24, TextAnchor.MiddleCenter);
            walletText.color = new Color(0.9f, 0.98f, 1f, 0.9f);
            ApplyTextChrome(
                walletText,
                new Color(0f, 0f, 0f, 0.66f),
                new Vector2(1.2f, -1.2f),
                new Color(0f, 0f, 0f, 0.34f),
                new Vector2(0f, -1f));
            SetRect(
                walletText.rectTransform,
                new Vector2(0f, 0.38f),
                new Vector2(1f, 0.52f),
                new Vector2(14f, 0f),
                new Vector2(-14f, 0f));

            GameObject hpCard = CreatePanel(
                topStrip.transform,
                "HpCard",
                new Color(0.08f, 0.13f, 0.22f, 0.96f),
                false);
            SetRect(
                hpCard.GetComponent<RectTransform>(),
                new Vector2(0.045f, 0.2f),
                new Vector2(0.955f, 0.31f),
                Vector2.zero,
                Vector2.zero);

            GameObject hpBack = CreatePanel(
                hpCard.transform,
                "HpBarBack",
                new Color(0.14f, 0.09f, 0.1f, 0.98f),
                false);
            SetRect(
                hpBack.GetComponent<RectTransform>(),
                new Vector2(0.02f, 0.1f),
                new Vector2(0.98f, 0.9f),
                Vector2.zero,
                Vector2.zero);

            GameObject hpFront = CreatePanel(
                hpBack.transform,
                "HpBarFill",
                new Color(0.95f, 0.3f, 0.35f, 0.98f),
                false);
            SetRect(
                hpFront.GetComponent<RectTransform>(),
                Vector2.zero,
                Vector2.one,
                Vector2.zero,
                Vector2.zero);
            hpFill = hpFront.GetComponent<Image>();
            hpFill.type = Image.Type.Filled;
            hpFill.fillMethod = Image.FillMethod.Horizontal;
            hpFill.fillOrigin = (int)Image.OriginHorizontal.Left;
            hpFill.fillAmount = 1f;

            hpText = CreateText(hpCard.transform, "HpText", uiFont, 24, TextAnchor.MiddleCenter);
            hpText.color = new Color(0.96f, 0.96f, 0.96f, 1f);
            ApplyTextChrome(
                hpText,
                new Color(0f, 0f, 0f, 0.7f),
                new Vector2(1.3f, -1.3f),
                new Color(0f, 0f, 0f, 0.4f),
                new Vector2(0f, -1f));
            SetRect(
                hpText.rectTransform,
                new Vector2(0f, 0f),
                new Vector2(1f, 1f),
                new Vector2(12f, 0f),
                new Vector2(-12f, 0f));

            GameObject xpCard = CreatePanel(
                topStrip.transform,
                "XpCard",
                new Color(0.08f, 0.13f, 0.22f, 0.96f),
                false);
            SetRect(
                xpCard.GetComponent<RectTransform>(),
                new Vector2(0.045f, 0.06f),
                new Vector2(0.955f, 0.17f),
                Vector2.zero,
                Vector2.zero);

            GameObject xpBack = CreatePanel(
                xpCard.transform,
                "XpBarBack",
                new Color(0.09f, 0.13f, 0.15f, 0.98f),
                false);
            SetRect(
                xpBack.GetComponent<RectTransform>(),
                new Vector2(0.02f, 0.1f),
                new Vector2(0.98f, 0.9f),
                Vector2.zero,
                Vector2.zero);

            GameObject xpFront = CreatePanel(
                xpBack.transform,
                "XpBarFill",
                new Color(0.36f, 0.87f, 0.54f, 0.98f),
                false);
            SetRect(
                xpFront.GetComponent<RectTransform>(),
                Vector2.zero,
                Vector2.one,
                Vector2.zero,
                Vector2.zero);
            xpFill = xpFront.GetComponent<Image>();
            xpFill.type = Image.Type.Filled;
            xpFill.fillMethod = Image.FillMethod.Horizontal;
            xpFill.fillOrigin = (int)Image.OriginHorizontal.Left;
            xpFill.fillAmount = 0f;

            xpText = CreateText(xpCard.transform, "XpText", uiFont, 24, TextAnchor.MiddleCenter);
            xpText.color = new Color(0.95f, 0.98f, 1f, 0.98f);
            ApplyTextChrome(
                xpText,
                new Color(0f, 0f, 0f, 0.7f),
                new Vector2(1.3f, -1.3f),
                new Color(0f, 0f, 0f, 0.4f),
                new Vector2(0f, -1f));
            SetRect(
                xpText.rectTransform,
                new Vector2(0f, 0f),
                new Vector2(1f, 1f),
                new Vector2(12f, 0f),
                new Vector2(-12f, 0f));

            statusText = CreateText(canvasObject.transform, "StatusText", uiFont, 30, TextAnchor.MiddleCenter);
            statusText.color = new Color(0.94f, 0.98f, 1f, 0.9f);
            ApplyTextChrome(
                statusText,
                new Color(0f, 0f, 0f, 0.68f),
                new Vector2(1.5f, -1.5f),
                new Color(0f, 0f, 0f, 0.36f),
                new Vector2(0f, -1.1f));
            SetRect(
                statusText.rectTransform,
                new Vector2(0.12f, 0f),
                new Vector2(0.88f, 0f),
                new Vector2(0f, 212f),
                new Vector2(0f, 258f));

            hintText = CreateText(canvasObject.transform, "HintText", uiFont, 24, TextAnchor.MiddleCenter);
            hintText.color = new Color(0.82f, 0.92f, 1f, 0.84f);
            ApplyTextChrome(
                hintText,
                new Color(0f, 0f, 0f, 0.6f),
                new Vector2(1.1f, -1.1f),
                new Color(0f, 0f, 0f, 0.32f),
                new Vector2(0f, -1f));
            SetRect(
                hintText.rectTransform,
                new Vector2(0.12f, 0f),
                new Vector2(0.88f, 0f),
                new Vector2(0f, 170f),
                new Vector2(0f, 204f));

            streakText = CreateText(canvasObject.transform, "StreakText", uiFont, 30, TextAnchor.MiddleCenter);
            streakText.color = new Color(1f, 0.95f, 0.74f, 0.94f);
            ApplyTextChrome(
                streakText,
                new Color(0f, 0f, 0f, 0.68f),
                new Vector2(1.5f, -1.5f),
                new Color(0f, 0f, 0f, 0.34f),
                new Vector2(0f, -1.1f));
            SetRect(
                streakText.rectTransform,
                new Vector2(0.28f, 0f),
                new Vector2(0.72f, 0f),
                new Vector2(0f, 276f),
                new Vector2(0f, 316f));

            waveText = CreateText(canvasObject.transform, "WaveText", uiFont, 24, TextAnchor.MiddleCenter);
            waveText.color = new Color(0.82f, 0.95f, 1f, 0.82f);
            ApplyTextChrome(
                waveText,
                new Color(0f, 0f, 0f, 0.56f),
                new Vector2(1.1f, -1.1f),
                new Color(0f, 0f, 0f, 0.3f),
                new Vector2(0f, -1f));
            SetRect(
                waveText.rectTransform,
                new Vector2(0.3f, 0f),
                new Vector2(0.7f, 0f),
                new Vector2(0f, 336f),
                new Vector2(0f, 374f));

            contractIcon = null;
            contractText = CreateText(canvasObject.transform, "ContractText", uiFont, 20, TextAnchor.MiddleCenter);
            contractText.color = new Color(0.88f, 0.92f, 1f, 0.8f);
            ApplyTextChrome(
                contractText,
                new Color(0f, 0f, 0f, 0.54f),
                new Vector2(1f, -1f),
                new Color(0f, 0f, 0f, 0.28f),
                new Vector2(0f, -1f));
            SetRect(
                contractText.rectTransform,
                new Vector2(0.24f, 0f),
                new Vector2(0.76f, 0f),
                new Vector2(0f, 146f),
                new Vector2(0f, 184f));

            GameObject feverCard = CreatePanel(
                canvasObject.transform,
                "FeverCard",
                new Color(0.11f, 0.1f, 0.08f, 0.78f),
                false);
            SetRect(
                feverCard.GetComponent<RectTransform>(),
                new Vector2(0.22f, 0f),
                new Vector2(0.78f, 0f),
                new Vector2(0f, 76f),
                new Vector2(0f, 120f));
            hudBottomSafeRect = feverCard.GetComponent<RectTransform>();

            GameObject feverBack = CreatePanel(
                feverCard.transform,
                "FeverBarBack",
                new Color(0.22f, 0.14f, 0.1f, 0.98f),
                false);
            SetRect(
                feverBack.GetComponent<RectTransform>(),
                new Vector2(0.02f, 0.16f),
                new Vector2(0.98f, 0.84f),
                Vector2.zero,
                Vector2.zero);

            GameObject feverFront = CreatePanel(
                feverBack.transform,
                "FeverBarFill",
                new Color(0.98f, 0.66f, 0.22f, 0.98f),
                false);
            SetRect(
                feverFront.GetComponent<RectTransform>(),
                Vector2.zero,
                Vector2.one,
                Vector2.zero,
                Vector2.zero);
            feverFill = feverFront.GetComponent<Image>();
            feverFill.type = Image.Type.Filled;
            feverFill.fillMethod = Image.FillMethod.Horizontal;
            feverFill.fillOrigin = (int)Image.OriginHorizontal.Left;
            feverFill.fillAmount = 0f;

            feverText = CreateText(feverCard.transform, "FeverText", uiFont, 24, TextAnchor.MiddleCenter);
            feverText.color = new Color(1f, 0.94f, 0.82f, 0.98f);
            ApplyTextChrome(
                feverText,
                new Color(0f, 0f, 0f, 0.75f),
                new Vector2(1.4f, -1.4f),
                new Color(0f, 0f, 0f, 0.44f),
                new Vector2(0f, -1f));
            SetRect(
                feverText.rectTransform,
                Vector2.zero,
                Vector2.one,
                new Vector2(62f, 0f),
                new Vector2(-8f, 0f));

            GameObject feverIconSlot = CreatePanel(
                feverCard.transform,
                "FeverIconSlot",
                new Color(0.22f, 0.15f, 0.1f, 0.96f),
                false);
            SetRect(
                feverIconSlot.GetComponent<RectTransform>(),
                new Vector2(0.02f, 0.14f),
                new Vector2(0.11f, 0.86f),
                Vector2.zero,
                Vector2.zero);
            Image feverIconSlotImage = feverIconSlot.GetComponent<Image>();
            feverIconSlotImage.sprite = ringSprite != null ? ringSprite : circleSprite;
            feverIconSlotImage.type = Image.Type.Simple;
            feverIconSlotImage.color = new Color(1f, 0.66f, 0.24f, 0.42f);

            GameObject feverIconObject = CreatePanel(
                feverIconSlot.transform,
                "FeverIcon",
                new Color(1f, 0.92f, 0.74f, 1f),
                false);
            SetRect(
                feverIconObject.GetComponent<RectTransform>(),
                new Vector2(0.2f, 0.2f),
                new Vector2(0.8f, 0.8f),
                Vector2.zero,
                Vector2.zero);
            feverIcon = feverIconObject.GetComponent<Image>();
            feverIcon.sprite = diamondSprite != null ? diamondSprite : circleSprite;
            feverIcon.type = Image.Type.Simple;

            GameObject cinematic = CreatePanel(
                canvasObject.transform,
                "CinematicVignette",
                new Color(0f, 0f, 0f, 0.12f),
                false);
            SetRect(cinematic.GetComponent<RectTransform>(), Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            cinematicVignette = cinematic.GetComponent<Image>();
            cinematicVignette.sprite = vignetteSprite;
            cinematicVignette.type = Image.Type.Simple;

            GameObject vignette = CreatePanel(
                canvasObject.transform,
                "DangerVignette",
                new Color(0.92f, 0.14f, 0.18f, 0f),
                false);
            SetRect(vignette.GetComponent<RectTransform>(), Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            dangerVignette = vignette.GetComponent<Image>();
            dangerVignette.sprite = vignetteSprite;
            dangerVignette.type = Image.Type.Simple;
            dangerVignette.enabled = false;

            BuildUpgradeOverlay(canvasObject.transform);
            BuildEndOverlay(canvasObject.transform);
        }

        private void BuildUpgradeOverlay(Transform canvasRoot)
        {
            upgradeOverlay = CreatePanel(canvasRoot, "UpgradeOverlay", new Color(0f, 0f, 0f, 0.8f), true);
            SetRect(
                upgradeOverlay.GetComponent<RectTransform>(),
                Vector2.zero,
                Vector2.one,
                Vector2.zero,
                Vector2.zero);

            GameObject card = CreatePanel(
                upgradeOverlay.transform,
                "UpgradeCard",
                new Color(0.07f, 0.11f, 0.2f, 0.97f),
                false);
            SetRect(
                card.GetComponent<RectTransform>(),
                new Vector2(0.08f, 0.2f),
                new Vector2(0.92f, 0.8f),
                Vector2.zero,
                Vector2.zero);

            upgradeTitle = CreateText(card.transform, "Title", uiFont, 52, TextAnchor.MiddleCenter);
            upgradeTitle.color = new Color(0.95f, 0.98f, 1f, 1f);
            ApplyTextChrome(
                upgradeTitle,
                new Color(0f, 0f, 0f, 0.8f),
                new Vector2(2.2f, -2.2f),
                new Color(0f, 0f, 0f, 0.45f),
                new Vector2(0f, -1.6f));
            SetRect(
                upgradeTitle.rectTransform,
                new Vector2(0f, 0.82f),
                new Vector2(1f, 0.98f),
                new Vector2(12f, 0f),
                new Vector2(-12f, 0f));

            upgradeSub = CreateText(card.transform, "Sub", uiFont, 26, TextAnchor.MiddleCenter);
            upgradeSub.color = new Color(0.84f, 0.92f, 1f, 0.95f);
            ApplyTextChrome(
                upgradeSub,
                new Color(0f, 0f, 0f, 0.65f),
                new Vector2(1.5f, -1.5f),
                new Color(0f, 0f, 0f, 0.4f),
                new Vector2(0f, -1f));
            SetRect(
                upgradeSub.rectTransform,
                new Vector2(0f, 0.7f),
                new Vector2(1f, 0.82f),
                new Vector2(12f, 0f),
                new Vector2(-12f, 0f));

            for (int i = 0; i < upgradeButtons.Length; i++)
            {
                ButtonWithLabel button = CreateButton(
                    card.transform,
                    "UpgradeButton_" + i,
                    uiFont,
                    "",
                    28,
                    diamondSprite,
                    ringSprite);
                SetRect(
                    button.Button.GetComponent<RectTransform>(),
                    new Vector2(0.08f, 0.48f - (i * 0.18f)),
                    new Vector2(0.92f, 0.62f - (i * 0.18f)),
                    Vector2.zero,
                    Vector2.zero);
                button.Label.alignment = TextAnchor.MiddleLeft;
                upgradeButtons[i] = button;
            }

            upgradeOverlay.SetActive(false);
        }

        private void BuildEndOverlay(Transform canvasRoot)
        {
            endOverlay = CreatePanel(canvasRoot, "EndOverlay", new Color(0f, 0f, 0f, 0.74f), true);
            SetRect(
                endOverlay.GetComponent<RectTransform>(),
                Vector2.zero,
                Vector2.one,
                Vector2.zero,
                Vector2.zero);

            GameObject card = CreatePanel(
                endOverlay.transform,
                "EndCard",
                new Color(0.06f, 0.12f, 0.22f, 0.95f),
                false);
            SetRect(
                card.GetComponent<RectTransform>(),
                new Vector2(0.08f, 0.16f),
                new Vector2(0.92f, 0.82f),
                Vector2.zero,
                Vector2.zero);

            endTitle = CreateText(card.transform, "EndTitle", uiFont, 44, TextAnchor.MiddleCenter);
            endTitle.color = new Color(0.96f, 0.99f, 1f, 1f);
            ApplyTextChrome(
                endTitle,
                new Color(0f, 0f, 0f, 0.7f),
                new Vector2(2f, -2f),
                new Color(0f, 0f, 0f, 0.4f),
                new Vector2(0f, -1.2f));
            SetRect(
                endTitle.rectTransform,
                new Vector2(0f, 0.83f),
                new Vector2(1f, 0.97f),
                new Vector2(12f, 0f),
                new Vector2(-12f, 0f));

            endBody = CreateText(card.transform, "EndBody", uiFont, 28, TextAnchor.UpperCenter);
            endBody.color = new Color(0.9f, 0.97f, 1f, 0.96f);
            endBody.lineSpacing = 0.92f;
            endBody.resizeTextForBestFit = true;
            endBody.resizeTextMinSize = 18;
            endBody.resizeTextMaxSize = 28;
            endBody.horizontalOverflow = HorizontalWrapMode.Wrap;
            endBody.verticalOverflow = VerticalWrapMode.Overflow;
            ApplyTextChrome(
                endBody,
                new Color(0f, 0f, 0f, 0.62f),
                new Vector2(1.5f, -1.5f),
                new Color(0f, 0f, 0f, 0.34f),
                new Vector2(0f, -1f));
            SetRect(
                endBody.rectTransform,
                new Vector2(0f, 0.5f),
                new Vector2(1f, 0.78f),
                new Vector2(18f, 0f),
                new Vector2(-18f, 0f));

            endMetaText = CreateText(card.transform, "MetaText", uiFont, 22, TextAnchor.MiddleCenter);
            endMetaText.color = new Color(0.86f, 0.95f, 1f, 0.9f);
            endMetaText.resizeTextForBestFit = true;
            endMetaText.resizeTextMinSize = 14;
            endMetaText.resizeTextMaxSize = 22;
            endMetaText.horizontalOverflow = HorizontalWrapMode.Wrap;
            endMetaText.verticalOverflow = VerticalWrapMode.Overflow;
            ApplyTextChrome(
                endMetaText,
                new Color(0f, 0f, 0f, 0.58f),
                new Vector2(1.2f, -1.2f),
                new Color(0f, 0f, 0f, 0.28f),
                new Vector2(0f, -1f));
            SetRect(
                endMetaText.rectTransform,
                new Vector2(0f, 0.33f),
                new Vector2(1f, 0.44f),
                new Vector2(16f, 0f),
                new Vector2(-16f, 0f));

            metaPowerButton = CreateButton(card.transform, "MetaPowerButton", uiFont, "", 22);
            SetRect(
                metaPowerButton.Button.GetComponent<RectTransform>(),
                new Vector2(0.16f, 0.2f),
                new Vector2(0.84f, 0.31f),
                Vector2.zero,
                Vector2.zero);
            metaPowerButton.Label.alignment = TextAnchor.MiddleCenter;

            combatStyleButton = CreateButton(card.transform, "CombatStyleButton", uiFont, "", 22);
            SetRect(
                combatStyleButton.Button.GetComponent<RectTransform>(),
                new Vector2(0.16f, 0.11f),
                new Vector2(0.84f, 0.19f),
                Vector2.zero,
                Vector2.zero);
            combatStyleButton.Label.alignment = TextAnchor.MiddleCenter;
            combatStyleButton.Button.onClick.AddListener(CycleCombatStyle);

            endRestartButton = CreateButton(card.transform, "RestartButton", uiFont, "Restart Run", 30);
            SetRect(
                endRestartButton.Button.GetComponent<RectTransform>(),
                new Vector2(0.12f, 0.03f),
                new Vector2(0.88f, 0.095f),
                Vector2.zero,
                Vector2.zero);
            endRestartButton.Label.alignment = TextAnchor.MiddleCenter;
            endRestartButton.Button.onClick.AddListener(StartRun);

            endOverlay.SetActive(false);
        }

        private static Text CreateStatCard(
            Transform parent,
            string name,
            string title,
            Font font,
            Vector2 anchorMin,
            Vector2 anchorMax,
            Sprite iconSprite,
            Sprite iconHaloSprite,
            Color iconColor,
            Color iconHaloColor)
        {
            GameObject card = CreatePanel(parent, name, new Color(0.08f, 0.16f, 0.29f, 0.92f), false);
            SetRect(card.GetComponent<RectTransform>(), anchorMin, anchorMax, Vector2.zero, Vector2.zero);

            GameObject shine = CreatePanel(card.transform, "Shine", new Color(1f, 1f, 1f, 0.11f), false);
            SetRect(
                shine.GetComponent<RectTransform>(),
                new Vector2(0f, 0.52f),
                new Vector2(1f, 1f),
                Vector2.zero,
                Vector2.zero);

            GameObject iconPlate = CreatePanel(card.transform, "IconPlate", new Color(0.06f, 0.13f, 0.24f, 0.94f), false);
            SetRect(
                iconPlate.GetComponent<RectTransform>(),
                new Vector2(0.03f, 0.13f),
                new Vector2(0.28f, 0.87f),
                Vector2.zero,
                Vector2.zero);

            Image iconPlateImage = iconPlate.GetComponent<Image>();
            if (iconHaloSprite != null)
            {
                iconPlateImage.sprite = iconHaloSprite;
                iconPlateImage.type = Image.Type.Simple;
                iconPlateImage.color = iconHaloColor;
            }

            GameObject iconObject = CreatePanel(iconPlate.transform, "Icon", iconColor, false);
            SetRect(
                iconObject.GetComponent<RectTransform>(),
                new Vector2(0.22f, 0.2f),
                new Vector2(0.78f, 0.8f),
                Vector2.zero,
                Vector2.zero);

            Image iconImage = iconObject.GetComponent<Image>();
            if (iconSprite != null)
            {
                iconImage.sprite = iconSprite;
                iconImage.type = Image.Type.Simple;
            }

            Text titleText = CreateText(card.transform, "Title", font, 20, TextAnchor.MiddleCenter);
            titleText.color = new Color(0.76f, 0.89f, 1f, 0.9f);
            SetRect(
                titleText.rectTransform,
                new Vector2(0.275f, 0.66f),
                new Vector2(1f, 0.98f),
                new Vector2(10f, 0f),
                new Vector2(-10f, 0f));
            titleText.text = title;

            Text valueText = CreateText(card.transform, "Value", font, 48, TextAnchor.MiddleCenter);
            valueText.color = Color.white;
            ApplyTextChrome(
                valueText,
                new Color(0f, 0f, 0f, 0.7f),
                new Vector2(1.8f, -1.8f),
                new Color(0f, 0f, 0f, 0.38f),
                new Vector2(0f, -1.2f));
            SetRect(
                valueText.rectTransform,
                new Vector2(0.255f, 0.04f),
                new Vector2(1f, 0.68f),
                new Vector2(10f, 0f),
                new Vector2(-10f, 0f));

            return valueText;
        }

        private static GameObject CreatePanel(Transform parent, string name, Color color, bool raycastTarget)
        {
            GameObject panel = new GameObject(name, typeof(Image));
            panel.transform.SetParent(parent, false);
            Image image = panel.GetComponent<Image>();
            image.color = color;
            image.raycastTarget = raycastTarget;
            return panel;
        }

        private static Text CreateText(
            Transform parent,
            string name,
            Font font,
            int fontSize,
            TextAnchor alignment)
        {
            GameObject textObject = new GameObject(name, typeof(Text));
            textObject.transform.SetParent(parent, false);

            Text text = textObject.GetComponent<Text>();
            text.font = font;
            text.fontSize = fontSize;
            text.alignment = alignment;
            text.horizontalOverflow = HorizontalWrapMode.Wrap;
            text.verticalOverflow = VerticalWrapMode.Overflow;
            text.color = Color.white;
            text.raycastTarget = false;
            return text;
        }

        private static ButtonWithLabel CreateButton(
            Transform parent,
            string name,
            Font font,
            string labelText,
            int fontSize,
            Sprite iconSprite = null,
            Sprite iconGlowSprite = null)
        {
            GameObject buttonObject = new GameObject(name, typeof(Image), typeof(Button));
            buttonObject.transform.SetParent(parent, false);

            Image image = buttonObject.GetComponent<Image>();
            image.color = new Color(0.16f, 0.35f, 0.58f, 0.95f);
            image.raycastTarget = true;

            Outline border = buttonObject.AddComponent<Outline>();
            border.effectColor = new Color(0f, 0f, 0f, 0.32f);
            border.effectDistance = new Vector2(1.5f, -1.5f);

            Button button = buttonObject.GetComponent<Button>();
            ColorBlock colors = button.colors;
            colors.normalColor = Color.white;
            colors.highlightedColor = new Color(0.92f, 0.97f, 1f, 1f);
            colors.pressedColor = new Color(0.78f, 0.9f, 0.98f, 1f);
            colors.selectedColor = new Color(0.92f, 0.97f, 1f, 1f);
            colors.disabledColor = new Color(0.3f, 0.34f, 0.4f, 0.82f);
            colors.fadeDuration = 0.08f;
            button.colors = colors;

            Image iconGlow = null;
            Image icon = null;
            float labelLeftPadding = 14f;
            if (iconSprite != null || iconGlowSprite != null)
            {
                GameObject iconSlot = CreatePanel(buttonObject.transform, "IconSlot", new Color(0.06f, 0.12f, 0.2f, 0.86f), false);
                SetRect(
                    iconSlot.GetComponent<RectTransform>(),
                    new Vector2(0.02f, 0.16f),
                    new Vector2(0.2f, 0.84f),
                    Vector2.zero,
                    Vector2.zero);
                iconGlow = iconSlot.GetComponent<Image>();
                if (iconGlowSprite != null)
                {
                    iconGlow.sprite = iconGlowSprite;
                    iconGlow.type = Image.Type.Simple;
                }
                iconGlow.color = new Color(0.34f, 0.66f, 0.96f, 0.42f);

                GameObject iconObject = CreatePanel(iconSlot.transform, "Icon", new Color(0.95f, 0.98f, 1f, 1f), false);
                SetRect(
                    iconObject.GetComponent<RectTransform>(),
                    new Vector2(0.2f, 0.2f),
                    new Vector2(0.8f, 0.8f),
                    Vector2.zero,
                    Vector2.zero);
                icon = iconObject.GetComponent<Image>();
                if (iconSprite != null)
                {
                    icon.sprite = iconSprite;
                    icon.type = Image.Type.Simple;
                }

                labelLeftPadding = 54f;
            }

            Text label = CreateText(buttonObject.transform, "Label", font, fontSize, TextAnchor.MiddleCenter);
            label.text = labelText;
            label.color = new Color(0.95f, 0.99f, 1f, 1f);
            ApplyTextChrome(
                label,
                new Color(0f, 0f, 0f, 0.68f),
                new Vector2(1.5f, -1.5f),
                new Color(0f, 0f, 0f, 0.34f),
                new Vector2(0f, -1f));
            SetRect(
                label.rectTransform,
                Vector2.zero,
                Vector2.one,
                new Vector2(labelLeftPadding, 8f),
                new Vector2(-14f, -8f));

            return new ButtonWithLabel
            {
                Button = button,
                Label = label,
                Background = image,
                Icon = icon,
                IconGlow = iconGlow
            };
        }

        private static void ApplyTextChrome(
            Text text,
            Color outlineColor,
            Vector2 outlineDistance,
            Color shadowColor,
            Vector2 shadowDistance)
        {
            Outline outline = text.GetComponent<Outline>();
            if (outline == null)
            {
                outline = text.gameObject.AddComponent<Outline>();
            }

            outline.effectColor = outlineColor;
            outline.effectDistance = outlineDistance;

            Shadow shadow = text.GetComponent<Shadow>();
            if (shadow == null)
            {
                shadow = text.gameObject.AddComponent<Shadow>();
            }

            shadow.effectColor = shadowColor;
            shadow.effectDistance = shadowDistance;
        }

        private static void SetRect(
            RectTransform rect,
            Vector2 anchorMin,
            Vector2 anchorMax,
            Vector2 offsetMin,
            Vector2 offsetMax)
        {
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.offsetMin = offsetMin;
            rect.offsetMax = offsetMax;
        }

        private static Font LoadUiFont()
        {
            Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (font != null)
            {
                return font;
            }

            font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            if (font != null)
            {
                return font;
            }

            string[] fallbackNames =
            {
                "Arial",
                "Helvetica Neue",
                "Helvetica",
                "Segoe UI",
                "Noto Sans",
                "Liberation Sans"
            };

            for (int i = 0; i < fallbackNames.Length; i++)
            {
                font = Font.CreateDynamicFontFromOSFont(fallbackNames[i], 16);
                if (font != null)
                {
                    return font;
                }
            }

            string[] installed = Font.GetOSInstalledFontNames();
            if (installed != null && installed.Length > 0)
            {
                font = Font.CreateDynamicFontFromOSFont(installed, 16);
            }

            if (font == null)
            {
                Debug.LogError("PopRushGame: Failed to load UI font.");
            }

            return font;
        }

        private void UpdateHud()
        {
            if (levelText == null || timeText == null || scoreText == null)
            {
                return;
            }

            float timeLeft = Mathf.Max(0f, RunDurationSeconds - elapsed);
            levelText.text = level.ToString();
            timeText.text = Mathf.CeilToInt(timeLeft) + "s";
            scoreText.text = score.ToString("N0");

            if (timeLeft <= 20f)
            {
                float pulse = 0.5f + (0.5f * Mathf.Sin(statusPulseTimer * 10f));
                timeText.color = Color.Lerp(new Color(1f, 0.48f, 0.4f, 1f), Color.white, pulse);
            }
            else
            {
                timeText.color = Color.white;
            }

            if (walletText != null)
            {
                walletText.text =
                    "RUN +" + runCoins +
                    "   WALLET " + walletCoins;
            }

            if (waveText != null)
            {
                waveText.enabled = false;
            }

            if (contractText != null)
            {
                if (running && contractActive)
                {
                    int remaining = Mathf.CeilToInt(Mathf.Max(0f, contractEndTime - elapsed));
                    contractText.enabled = true;
                    contractText.text =
                        contractProgress + "/" + contractTarget +
                        "  ·  " + remaining + "s" +
                        "  ·  +" + contractRewardCoins + "c";
                    contractText.color = contractFailedByHit
                        ? new Color(1f, 0.62f, 0.58f, 0.98f)
                        : new Color(0.96f, 0.92f, 0.76f, 0.94f);
                }
                else if (running)
                {
                    int wait = Mathf.CeilToInt(Mathf.Max(0f, nextContractAt - elapsed));
                    contractText.enabled = wait <= 4;
                    contractText.text = "Contract in " + wait + "s";
                    contractText.color = new Color(0.84f, 0.92f, 1f, 0.78f);
                }
                else
                {
                    contractText.enabled = false;
                    contractText.text = "CONTRACTS CLEARED " + contractsCompleted + "   FAILED " + contractsFailed;
                    contractText.color = new Color(0.84f, 0.92f, 1f, 0.78f);
                }
            }

            if (contractIcon != null)
            {
                if (running && contractActive)
                {
                    contractIcon.enabled = true;
                    float pulse = 0.5f + (0.5f * Mathf.Sin(statusPulseTimer * 8.6f));
                    contractIcon.color = contractFailedByHit
                        ? Color.Lerp(new Color(1f, 0.62f, 0.58f, 0.96f), new Color(1f, 0.82f, 0.66f, 1f), pulse)
                        : Color.Lerp(new Color(1f, 0.86f, 0.56f, 0.94f), new Color(1f, 0.96f, 0.8f, 1f), pulse);
                }
                else if (running)
                {
                    contractIcon.enabled = contractText != null && contractText.enabled;
                    contractIcon.color = new Color(0.78f, 0.88f, 1f, 0.82f);
                }
                else
                {
                    contractIcon.enabled = false;
                    contractIcon.color = new Color(0.76f, 0.86f, 1f, 0.74f);
                }
            }

            if (hpFill != null)
            {
                float hpRatio = playerMaxHp <= 0.01f ? 0f : Mathf.Clamp01(playerHp / playerMaxHp);
                hpFill.fillAmount = hpRatio;
                hpFill.color = Color.Lerp(
                    new Color(0.95f, 0.3f, 0.35f, 0.98f),
                    new Color(0.95f, 0.77f, 0.3f, 0.98f),
                    Mathf.Clamp01((hpRatio - 0.45f) / 0.55f));
            }

            if (xpFill != null)
            {
                float xpRatio = xpNext <= 0 ? 0f : Mathf.Clamp01(xp / (float)xpNext);
                xpFill.fillAmount = xpRatio;
            }

            if (feverFill != null)
            {
                bool feverActive = feverDurationRemaining > 0f;
                float feverRatio = feverActive
                    ? Mathf.Clamp01(feverDurationRemaining / 12f)
                    : Mathf.Clamp01(feverCharge / 100f);
                feverFill.fillAmount = feverRatio;
                feverFill.color = feverActive
                    ? Color.Lerp(new Color(1f, 0.74f, 0.3f, 1f), new Color(1f, 0.4f, 0.22f, 1f), 0.5f + (0.5f * Mathf.Sin(statusPulseTimer * 11f)))
                    : new Color(0.98f, 0.66f, 0.22f, 0.98f);
            }

            if (feverText != null)
            {
                if (feverDurationRemaining > 0f)
                {
                    feverText.text = "FEVER " + Mathf.CeilToInt(feverDurationRemaining) + "s";
                }
                else
                {
                    feverText.text = "FEVER " + Mathf.RoundToInt(feverCharge) + "%";
                }
            }

            if (feverIcon != null)
            {
                if (feverDurationRemaining > 0f)
                {
                    float pulse = 0.5f + (0.5f * Mathf.Sin(statusPulseTimer * 12.5f));
                    feverIcon.color = Color.Lerp(new Color(1f, 0.86f, 0.58f, 0.95f), new Color(1f, 0.62f, 0.26f, 1f), pulse);
                }
                else
                {
                    feverIcon.color = Color.Lerp(
                        new Color(1f, 0.84f, 0.52f, 0.92f),
                        new Color(1f, 0.95f, 0.78f, 0.98f),
                        Mathf.Clamp01(feverCharge / 100f));
                }
            }

            if (hpText != null)
            {
                hpText.text = "HP " + Mathf.CeilToInt(playerHp) + " / " + Mathf.CeilToInt(playerMaxHp);
            }

            if (xpText != null)
            {
                xpText.text = "XP " + xp + " / " + xpNext;
            }

            if (hintText != null)
            {
                hintText.enabled = false;
            }

            if (cinematicVignette != null)
            {
                float pressure = Mathf.Clamp01(elapsed / RunDurationSeconds);
                float pulse = 0.5f + (0.5f * Mathf.Sin(statusPulseTimer * 1.7f));
                float feverBoost = feverDurationRemaining > 0f ? 0.08f : 0f;
                cinematicVignette.color = new Color(0f, 0f, 0f, 0.14f + (pressure * 0.08f) + (pulse * 0.03f) + feverBoost);
            }

            if (streakText != null)
            {
                bool streakActive = running && streakCount >= 10 && Time.time <= streakExpiresAt;
                streakText.enabled = streakActive;
                if (streakActive)
                {
                    float pulse = 0.5f + (0.5f * Mathf.Sin(statusPulseTimer * 12f));
                    streakText.color = Color.Lerp(new Color(1f, 0.82f, 0.35f, 1f), Color.white, pulse);
                    streakText.text = "STREAK " + streakCount + "  SCORE x" + streakMultiplier;
                }
            }

            if (statusText != null && running)
            {
                float hpRatio = playerMaxHp <= 0.01f ? 0f : Mathf.Clamp01(playerHp / playerMaxHp);
                bool critical = hpRatio <= 0.2f;
                bool showTransient = statusMessageTimer > 0f;
                statusText.enabled = critical || showTransient;

                if (critical)
                {
                    float pulse = 0.5f + (0.5f * Mathf.Sin(statusPulseTimer * 8.4f));
                    statusText.text = "LOW HP";
                    statusText.color = Color.Lerp(new Color(1f, 0.58f, 0.52f, 1f), Color.white, pulse);
                }
                else
                {
                    statusText.color = new Color(0.95f, 0.98f, 1f, 0.96f);
                }
            }
            else if (statusText != null)
            {
                statusText.enabled = false;
            }

        }

        private void ApplyMetaBonuses()
        {
            projectileDamage *= 1f + (metaPowerLevel * 0.06f);
            attackCooldown *= Mathf.Pow(0.988f, metaPowerLevel);
            moveSpeed *= 1f + (metaEngineLevel * 0.035f);
            playerMaxHp += metaEngineLevel * 2.2f;
            playerHp = playerMaxHp;
            pickupMagnetRadius += metaEconomyLevel * 0.08f;
        }

        private void ApplyCombatStylePreset()
        {
            combatStyleIndex = Mathf.Clamp(combatStyleIndex, CombatStyleBalanced, CombatStyleSafe);
            if (combatStyleIndex == CombatStyleAggressive)
            {
                moveSpeed *= 1.05f;
                attackCooldown = Mathf.Max(0.14f, attackCooldown * 0.9f);
                projectileDamage *= 1.08f;
                playerMaxHp *= 0.92f;
                runDifficultyMultiplier = 1.08f;
            }
            else if (combatStyleIndex == CombatStyleSafe)
            {
                moveSpeed *= 0.98f;
                attackCooldown *= 1.08f;
                projectileDamage *= 0.95f;
                playerMaxHp *= 1.16f;
                runDifficultyMultiplier = 0.9f;
            }
            else
            {
                runDifficultyMultiplier = 1f;
            }

            playerHp = playerMaxHp;
        }

        private void CycleCombatStyle()
        {
            combatStyleIndex += 1;
            if (combatStyleIndex > CombatStyleSafe)
            {
                combatStyleIndex = CombatStyleBalanced;
            }

            SaveCombatStyle();
            RefreshCombatStyleUi();
            SetStatusMessage("Combat style: " + GetCombatStyleDisplayName(combatStyleIndex), 1.2f);
        }

        private void RefreshCombatStyleUi()
        {
            if (combatStyleButton == null || combatStyleButton.Button == null || combatStyleButton.Label == null)
            {
                return;
            }

            string styleName = GetCombatStyleDisplayName(combatStyleIndex);
            combatStyleButton.Label.text = "STYLE " + styleName + " · TAP";

            if (combatStyleButton.Background == null)
            {
                return;
            }

            if (combatStyleIndex == CombatStyleAggressive)
            {
                combatStyleButton.Background.color = new Color(0.46f, 0.26f, 0.2f, 0.97f);
            }
            else if (combatStyleIndex == CombatStyleSafe)
            {
                combatStyleButton.Background.color = new Color(0.2f, 0.37f, 0.34f, 0.97f);
            }
            else
            {
                combatStyleButton.Background.color = new Color(0.22f, 0.33f, 0.52f, 0.97f);
            }
        }

        private static string GetCombatStyleDisplayName(int styleIndex)
        {
            if (styleIndex == CombatStyleAggressive)
            {
                return "AGGRO";
            }

            if (styleIndex == CombatStyleSafe)
            {
                return "SAFE";
            }

            return "BALANCED";
        }

        private void TryPurchaseMetaUpgrade(string upgradeId)
        {
            const int maxLevel = 12;
            int level;
            string title;
            if (upgradeId == "power")
            {
                level = metaPowerLevel;
                title = "Power";
            }
            else if (upgradeId == "engine")
            {
                level = metaEngineLevel;
                title = "Engine";
            }
            else
            {
                level = metaEconomyLevel;
                title = "Economy";
            }

            if (level >= maxLevel)
            {
                SetStatusMessage(title + " is maxed.", 1.1f);
                return;
            }

            int cost = GetMetaUpgradeCost(upgradeId, level);
            if (walletCoins < cost)
            {
                SetStatusMessage("Need " + cost + "c for " + title + ".", 1.2f);
                return;
            }

            walletCoins -= cost;
            if (upgradeId == "power")
            {
                metaPowerLevel += 1;
            }
            else if (upgradeId == "engine")
            {
                metaEngineLevel += 1;
            }
            else
            {
                metaEconomyLevel += 1;
            }

            SaveWallet();
            SaveMetaProgression();
            RefreshMetaShopUi();
            SetStatusMessage(title + " upgraded.", 1.1f);
            UpdateHud();
        }

        private int GetMetaUpgradeCost(string upgradeId, int currentLevel)
        {
            if (upgradeId == "power")
            {
                return 90 + (currentLevel * 85);
            }

            if (upgradeId == "engine")
            {
                return 80 + (currentLevel * 75);
            }

            return 110 + (currentLevel * 95);
        }

        private void RefreshMetaShopUi()
        {
            if (endMetaText == null)
            {
                return;
            }

            string recommendedId = GetRecommendedMetaUpgradeId();
            string recommendedName = GetMetaShortName(recommendedId);
            int recommendedLevel = GetMetaLevelById(recommendedId);

            endMetaText.text = "META SHOP  Wallet " + walletCoins + "  ·  Recommended " + recommendedName;
            UpdateMetaButton(metaPowerButton, recommendedName, recommendedId, recommendedLevel);
            if (metaPowerButton != null && metaPowerButton.Button != null)
            {
                metaPowerButton.Button.onClick.RemoveAllListeners();
                string captured = recommendedId;
                metaPowerButton.Button.onClick.AddListener(() => TryPurchaseMetaUpgrade(captured));
            }

            if (metaEngineButton != null && metaEngineButton.Button != null)
            {
                metaEngineButton.Button.gameObject.SetActive(false);
            }

            if (metaEconomyButton != null && metaEconomyButton.Button != null)
            {
                metaEconomyButton.Button.gameObject.SetActive(false);
            }
        }

        private string GetRecommendedMetaUpgradeId()
        {
            string[] ids = { "power", "engine", "economy" };
            string bestId = ids[0];
            int bestLevel = int.MaxValue;
            int bestCost = int.MaxValue;

            for (int i = 0; i < ids.Length; i++)
            {
                string id = ids[i];
                int level = GetMetaLevelById(id);
                if (level >= 12)
                {
                    continue;
                }

                int cost = GetMetaUpgradeCost(id, level);
                if (level < bestLevel || (level == bestLevel && cost < bestCost))
                {
                    bestId = id;
                    bestLevel = level;
                    bestCost = cost;
                }
            }

            return bestId;
        }

        private int GetMetaLevelById(string upgradeId)
        {
            if (upgradeId == "power")
            {
                return metaPowerLevel;
            }

            if (upgradeId == "engine")
            {
                return metaEngineLevel;
            }

            return metaEconomyLevel;
        }

        private static string GetMetaShortName(string upgradeId)
        {
            if (upgradeId == "power")
            {
                return "PWR";
            }

            if (upgradeId == "engine")
            {
                return "ENG";
            }

            return "ECO";
        }

        private void UpdateMetaButton(ButtonWithLabel button, string shortName, string upgradeId, int level)
        {
            if (button == null || button.Button == null || button.Label == null)
            {
                return;
            }

            const int maxLevel = 12;
            bool maxed = level >= maxLevel;
            int cost = maxed ? 0 : GetMetaUpgradeCost(upgradeId, level);
            bool affordable = walletCoins >= cost;

            button.Button.interactable = !maxed;
            if (button.Background != null)
            {
                if (maxed)
                {
                    button.Background.color = new Color(0.2f, 0.35f, 0.24f, 0.97f);
                }
                else if (affordable)
                {
                    button.Background.color = new Color(0.22f, 0.42f, 0.62f, 0.97f);
                }
                else
                {
                    button.Background.color = new Color(0.34f, 0.25f, 0.28f, 0.97f);
                }
            }

            if (button.Icon != null)
            {
                if (upgradeId == "power")
                {
                    button.Icon.color = new Color(0.88f, 0.94f, 1f, 1f);
                }
                else if (upgradeId == "engine")
                {
                    button.Icon.color = new Color(0.76f, 1f, 0.9f, 1f);
                }
                else
                {
                    button.Icon.color = new Color(1f, 0.94f, 0.74f, 1f);
                }
            }

            if (button.IconGlow != null)
            {
                if (upgradeId == "power")
                {
                    button.IconGlow.color = new Color(0.35f, 0.64f, 1f, 0.42f);
                }
                else if (upgradeId == "engine")
                {
                    button.IconGlow.color = new Color(0.3f, 0.9f, 0.72f, 0.42f);
                }
                else
                {
                    button.IconGlow.color = new Color(1f, 0.74f, 0.3f, 0.42f);
                }
            }

            if (maxed)
            {
                button.Label.text = shortName + " Lv" + level + " · MAX";
            }
            else
            {
                button.Label.text = shortName + " Lv" + level + " · " + cost + "c";
            }
        }

        private void LoadCombatStyle()
        {
            combatStyleIndex = Mathf.Clamp(PlayerPrefs.GetInt(CombatStyleKey, CombatStyleBalanced), CombatStyleBalanced, CombatStyleSafe);
        }

        private void SaveCombatStyle()
        {
            PlayerPrefs.SetInt(CombatStyleKey, combatStyleIndex);
            PlayerPrefs.Save();
        }

        private void LoadMetaProgression()
        {
            metaPowerLevel = Mathf.Clamp(PlayerPrefs.GetInt(MetaPowerKey, 0), 0, 12);
            metaEngineLevel = Mathf.Clamp(PlayerPrefs.GetInt(MetaEngineKey, 0), 0, 12);
            metaEconomyLevel = Mathf.Clamp(PlayerPrefs.GetInt(MetaEconomyKey, 0), 0, 12);
        }

        private void SaveMetaProgression()
        {
            PlayerPrefs.SetInt(MetaPowerKey, metaPowerLevel);
            PlayerPrefs.SetInt(MetaEngineKey, metaEngineLevel);
            PlayerPrefs.SetInt(MetaEconomyKey, metaEconomyLevel);
            PlayerPrefs.Save();
        }

        private void LoadWallet()
        {
            walletCoins = PlayerPrefs.GetInt(CoinsKey, 0);
        }

        private void SaveWallet()
        {
            PlayerPrefs.SetInt(CoinsKey, walletCoins);
            PlayerPrefs.Save();
        }
    }
}
