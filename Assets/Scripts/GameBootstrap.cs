using System.Collections.Generic;
using UnityEngine;

public static class GameBootstrap
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void StartPrototype()
    {
        if (Object.FindObjectOfType<GameRunner>() != null) return;
        new GameObject("Forest Action RPG").AddComponent<GameRunner>();
    }
}

public class GameRunner : MonoBehaviour
{
    private Camera gameCamera;
    private GameObject player;
    private Sprite squareSprite;
    private readonly List<GameObject> enemies = new List<GameObject>();
    private readonly Dictionary<GameObject, float> enemyHealth = new Dictionary<GameObject, float>();
    private readonly List<ParticleBurst> particles = new List<ParticleBurst>();
    private readonly List<GameObject> pickups = new List<GameObject>();
    private float playerHealth = 100f;
    private float nextAttackTime;
    private float nextEnemyAttackTime;
    private float screenShake;
    private bool areaCleared;

    private void Awake()
    {
        CreateCamera();
        squareSprite = CreateSquareSprite();
        CreateForestArena();
        CreateActors();
    }

    private void CreateCamera()
    {
        GameObject cameraObject = new GameObject("Main Camera");
        gameCamera = cameraObject.AddComponent<Camera>();
        gameCamera.orthographic = true;
        gameCamera.orthographicSize = 6.5f;
        gameCamera.clearFlags = CameraClearFlags.SolidColor;
        gameCamera.backgroundColor = new Color(0.035f, 0.075f, 0.055f);
        cameraObject.tag = "MainCamera";
        cameraObject.transform.position = new Vector3(0f, 0f, -10f);
    }

    private Sprite CreateSquareSprite()
    {
        Texture2D texture = new Texture2D(32, 32);
        Color32[] pixels = new Color32[32 * 32];
        for (int i = 0; i < pixels.Length; i++)
            pixels[i] = new Color32(255, 255, 255, 255);
        texture.SetPixels32(pixels);
        texture.Apply();
        texture.filterMode = FilterMode.Point;
        return Sprite.Create(texture, new Rect(0f, 0f, 32f, 32f), new Vector2(0.5f, 0.5f), 32f);
    }

    private void CreateForestArena()
    {
        CreateGround(new Vector3(0f, 0f, 2f), new Vector3(18f, 11f, 1f), new Color(0.12f, 0.24f, 0.12f));

        for (int i = -8; i <= 8; i += 2)
        {
            CreateTree(new Vector3(i, 5.1f, 1f), i % 4 == 0);
            CreateTree(new Vector3(i, -5.1f, 1f), i % 4 == 0);
        }

        for (int i = -5; i <= 5; i += 2)
        {
            CreateRuins(new Vector3(-8.1f, i, 1f));
            CreateRuins(new Vector3(8.1f, i, 1f));
        }

        CreateRuinArch(new Vector3(-6.5f, 2.8f, 1f));
        CreateRuinArch(new Vector3(6.5f, -2.8f, 1f));
        CreatePickup(new Vector3(-5f, -2f, 0f));
        CreatePickup(new Vector3(4f, 3f, 0f));
    }

    private void CreateGround(Vector3 position, Vector3 scale, Color color)
    {
        GameObject ground = new GameObject("Forest floor");
        ground.transform.position = position;
        ground.transform.localScale = scale;
        SpriteRenderer renderer = ground.AddComponent<SpriteRenderer>();
        renderer.sprite = squareSprite;
        renderer.color = color;
        renderer.sortingOrder = -20;
    }

    private void CreateTree(Vector3 position, bool large)
    {
        float height = large ? 1.8f : 1.3f;
        GameObject trunk = CreateVisual("Ancient tree", position, new Vector3(0.55f, height, 1f),
            large ? new Color(0.22f, 0.12f, 0.055f) : new Color(0.16f, 0.09f, 0.04f));
        trunk.AddComponent<BoxCollider2D>();

        CreateVisual("Tree crown", position + new Vector3(0f, height * 0.72f, -0.1f),
            new Vector3(large ? 2.2f : 1.7f, 1.5f, 1f),
            large ? new Color(0.08f, 0.32f, 0.12f) : new Color(0.06f, 0.26f, 0.1f));

        CreateVisual("Glowing moss", position + new Vector3(0f, -height * 0.15f, -0.2f),
            new Vector3(1.0f, 0.25f, 1f), new Color(0.45f, 0.95f, 0.22f));
    }

    private void CreateRuins(Vector3 position)
    {
        GameObject ruin = CreateVisual("Stone ruin", position, new Vector3(0.8f, 1.5f, 1f),
            new Color(0.28f, 0.31f, 0.24f));
        ruin.AddComponent<BoxCollider2D>();
        CreateVisual("Rune moss", position + new Vector3(0f, 0.15f, -0.2f),
            new Vector3(0.28f, 0.28f, 1f), new Color(0.5f, 1f, 0.28f));
    }

    private void CreateRuinArch(Vector3 position)
    {
        CreateVisual("Arch left", position + new Vector3(-0.7f, 0f, 0f),
            new Vector3(0.7f, 2.2f, 1f), new Color(0.30f, 0.32f, 0.24f));
        CreateVisual("Arch right", position + new Vector3(0.7f, 0f, 0f),
            new Vector3(0.7f, 2.2f, 1f), new Color(0.30f, 0.32f, 0.24f));
        CreateVisual("Arch top", position + new Vector3(0f, 0.9f, 0f),
            new Vector3(2.1f, 0.55f, 1f), new Color(0.34f, 0.35f, 0.26f));
    }

    private void CreateActors()
    {
        player = CreateVisual("Hero", new Vector3(-3f, 0f, 0f), new Vector3(0.85f, 0.85f, 1f),
            new Color(0.16f, 0.65f, 0.95f));
        player.tag = "Player";
        player.AddComponent<BoxCollider2D>();
        Rigidbody2D playerBody = player.AddComponent<Rigidbody2D>();
        playerBody.gravityScale = 0f;
        playerBody.freezeRotation = true;
        playerBody.collisionDetectionMode = CollisionDetectionMode2D.Continuous;

        CreateVisual("Hero cape", new Vector3(-3f, -0.48f, 0.1f), new Vector3(0.6f, 0.45f, 1f),
            new Color(0.07f, 0.28f, 0.55f));

        SpawnEnemy(new Vector3(3f, 1f), 46f);
        SpawnEnemy(new Vector3(5f, -2f), 46f);
        SpawnEnemy(new Vector3(1f, 3f), 46f);
        SpawnEnemy(new Vector3(6f, 2.5f), 34f);
    }

    private GameObject CreateVisual(string name, Vector3 position, Vector3 scale, Color color)
    {
        GameObject visual = new GameObject(name);
        visual.transform.position = position;
        visual.transform.localScale = scale;
        SpriteRenderer renderer = visual.AddComponent<SpriteRenderer>();
        renderer.sprite = squareSprite;
        renderer.color = color;
        renderer.sortingOrder = 5;
        return visual;
    }

    private void SpawnEnemy(Vector3 position, float health)
    {
        GameObject enemy = CreateVisual("Forest enemy", position, new Vector3(0.72f, 0.72f, 1f),
            new Color(0.78f, 0.18f, 0.13f));
        enemy.AddComponent<BoxCollider2D>();
        Rigidbody2D body = enemy.AddComponent<Rigidbody2D>();
        body.gravityScale = 0f;
        body.freezeRotation = true;
        body.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        enemies.Add(enemy);
        enemyHealth[enemy] = health;

        CreateVisual("Enemy glow", position + new Vector3(0f, 0f, 0.1f),
            new Vector3(0.16f, 0.16f, 1f), new Color(0.3f, 1f, 0.22f));
    }

    private void CreatePickup(Vector3 position)
    {
        GameObject pickup = CreateVisual("Forest essence", position, new Vector3(0.38f, 0.38f, 1f),
            new Color(0.45f, 1f, 0.25f));
        pickup.AddComponent<CircleCollider2D>();
        pickups.Add(pickup);
    }

    private void Update()
    {
        if (player == null) return;

        Vector2 movement = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical")).normalized;
        player.transform.position += (Vector3)(movement * 4.8f * Time.deltaTime);
        UpdateEnemies();
        UpdatePickups();
        UpdateParticles();

        if ((Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0)) && Time.time >= nextAttackTime)
        {
            nextAttackTime = Time.time + 0.28f;
            Attack();
        }

        Vector3 targetPosition = player.transform.position;
        targetPosition.z = -10f;
        gameCamera.transform.position = Vector3.Lerp(gameCamera.transform.position, targetPosition,
            1f - Mathf.Exp(-5f * Time.deltaTime));

        if (screenShake > 0f)
        {
            gameCamera.transform.position += (Vector3)(Random.insideUnitCircle * screenShake);
            screenShake = Mathf.Max(0f, screenShake - Time.deltaTime * 0.18f);
        }

        if (playerHealth <= 0f && Input.GetKeyDown(KeyCode.R))
            UnityEngine.SceneManagement.SceneManager.LoadScene(
                UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex);
    }

    private void UpdateEnemies()
    {
        for (int i = enemies.Count - 1; i >= 0; i--)
        {
            GameObject enemy = enemies[i];
            if (enemy == null)
            {
                enemies.RemoveAt(i);
                continue;
            }

            Vector3 offset = player.transform.position - enemy.transform.position;
            if (offset.magnitude <= 8f)
                enemy.transform.position += offset.normalized * 1.9f * Time.deltaTime;

            if (offset.magnitude <= 0.9f && Time.time >= nextEnemyAttackTime)
            {
                nextEnemyAttackTime = Time.time + 0.85f;
                playerHealth -= 10f;
                screenShake = 0.18f;
                SpawnParticleBurst(player.transform.position, new Color(1f, 0.28f, 0.18f), 8);
            }
        }

        areaCleared = enemies.Count == 0;
    }

    private void UpdatePickups()
    {
        for (int i = pickups.Count - 1; i >= 0; i--)
        {
            GameObject pickup = pickups[i];
            if (pickup == null)
            {
                pickups.RemoveAt(i);
                continue;
            }

            if (Vector2.Distance(player.transform.position, pickup.transform.position) < 0.75f)
            {
                playerHealth = Mathf.Min(100f, playerHealth + 25f);
                SpawnParticleBurst(pickup.transform.position, new Color(0.5f, 1f, 0.28f), 14);
                Destroy(pickup);
                pickups.RemoveAt(i);
            }
        }
    }

    private void Attack()
    {
        screenShake = 0.08f;
        SpawnAttackArc();

        for (int i = enemies.Count - 1; i >= 0; i--)
        {
            GameObject enemy = enemies[i];
            if (enemy == null) continue;

            float distance = Vector2.Distance(player.transform.position, enemy.transform.position);
            if (distance > 1.55f) continue;

            enemyHealth[enemy] -= 22f;
            Vector3 push = (enemy.transform.position - player.transform.position).normalized * 0.42f;
            enemy.transform.position += push;
            screenShake = 0.14f;
            SpawnParticleBurst(enemy.transform.position, new Color(0.62f, 1f, 0.32f), 10);

            if (enemyHealth[enemy] <= 0f)
            {
                SpawnParticleBurst(enemy.transform.position, new Color(0.3f, 1f, 0.55f), 18);
                Destroy(enemy);
                enemies.RemoveAt(i);
            }
        }
    }

    private void SpawnAttackArc()
    {
        for (int i = 0; i < 5; i++)
        {
            Vector3 direction = (i - 2) * 0.35f * player.transform.right;
            GameObject arc = CreateVisual("Attack arc", player.transform.position + direction +
                new Vector3(0f, 0f, -0.3f), new Vector3(0.22f, 0.22f, 1f),
                new Color(0.55f, 1f, 0.32f));
            ParticleBurst particle = arc.AddComponent<ParticleBurst>();
            particle.Initialize(Random.insideUnitCircle * 0.35f, 0.18f);
            particles.Add(particle);
        }
    }

    private void SpawnParticleBurst(Vector3 position, Color color, int count)
    {
        for (int i = 0; i < count; i++)
        {
            GameObject particle = CreateVisual("Magic particle", position,
                new Vector3(Random.Range(0.08f, 0.18f), Random.Range(0.08f, 0.18f), 1f), color);
            particle.transform.position = position + (Vector3)(Random.insideUnitCircle * 0.25f);
            ParticleBurst burst = particle.AddComponent<ParticleBurst>();
            burst.Initialize(Random.insideUnitCircle * Random.Range(0.8f, 2.2f), 0.45f);
            particles.Add(burst);
        }
    }

    private void UpdateParticles()
    {
        for (int i = particles.Count - 1; i >= 0; i--)
        {
            ParticleBurst particle = particles[i];
            if (particle == null)
            {
                particles.RemoveAt(i);
            }
        }
    }

    private void OnGUI()
    {
        GUI.Box(new Rect(18f, 18f, 280f, 92f), "FOREST TRIAL");

        GUI.Label(new Rect(32f, 48f, 220f, 20f), "Health");
        GUI.Box(new Rect(32f, 68f, 220f, 18f), "");
        GUI.DrawTexture(new Rect(34f, 70f, 216f * Mathf.Max(0f, playerHealth) / 100f, 14f),
            Texture2D.whiteTexture);

        GUI.Label(new Rect(32f, 86f, 220f, 20f),
            "Enemies: " + enemies.Count);

        GUI.Label(new Rect(Screen.width / 2f - 180f, Screen.height - 38f, 360f, 20f),
            "WASD / Arrows  -  Move    Space / Click  -  Attack");

        foreach (GameObject enemy in enemies)
        {
            if (enemy == null || enemyHealth.ContainsKey(enemy) == false) continue;
            Vector3 screenPoint = gameCamera.WorldToScreenPoint(enemy.transform.position);
            float healthRatio = Mathf.Clamp01(enemyHealth[enemy] / 46f);
            GUI.Box(new Rect(screenPoint.x - 26f, Screen.height - screenPoint.y - 42f, 52f, 7f), "");
            GUI.DrawTexture(new Rect(screenPoint.x - 25f, Screen.height - screenPoint.y - 41f,
                50f * healthRatio, 5f), Texture2D.whiteTexture);
        }

        if (playerHealth <= 0f)
        {
            GUI.Box(new Rect(Screen.width / 2f - 160f, Screen.height / 2f - 50f, 320f, 100f),
                "THE FOREST CLAIMS YOU");
            GUI.Label(new Rect(Screen.width / 2f - 65f, Screen.height / 2f + 10f, 130f, 30f),
                "Press R to restart");
        }
        else if (areaCleared)
        {
            GUI.Box(new Rect(Screen.width / 2f - 160f, 55f, 320f, 70f),
                "FOREST CLEARED");
        }
    }
}

public class ParticleBurst : MonoBehaviour
{
    private Vector2 velocity;
    private float lifetime;
    private float age;
    private SpriteRenderer rendererComponent;

    public void Initialize(Vector2 initialVelocity, float duration)
    {
        velocity = initialVelocity;
        lifetime = duration;
    }

    private void Awake()
    {
        rendererComponent = GetComponent<SpriteRenderer>();
    }

    private void Update()
    {
        transform.position += (Vector3)(velocity * Time.deltaTime);
        velocity *= 1f - 3f * Time.deltaTime;
        age += Time.deltaTime;

        if (rendererComponent != null)
        {
            Color color = rendererComponent.color;
            color.a = Mathf.Clamp01(1f - age / lifetime);
            rendererComponent.color = color;
        }

        if (age >= lifetime) Destroy(gameObject);
    }
}
