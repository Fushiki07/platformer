using UnityEngine;
using UnityEngine.Tilemaps;

public class LevelGenerator : MonoBehaviour
{
    [Header("Referensi")]
    [SerializeField] Tilemap tilemap;
    [SerializeField] Transform player;
    [SerializeField] TileBase grassTile;
    [SerializeField] TileBase dirtTile;
    [SerializeField] GameObject coinPrefab;
    [SerializeField] GameObject enemyPrefab;
    [SerializeField] GameObject flyerPrefab;
    [SerializeField] GameObject spikePrefab;
    [SerializeField] GameObject bossPrefab;

    [Header("Pengaturan")]
    [SerializeField] int startX = -10;
    [SerializeField] int safeColumns = 14;
    [SerializeField] int generateAhead = 30;
    [SerializeField] int keepBehind = 20;
    [SerializeField] int minHeight = -4;
    [SerializeField] int maxHeight = 2;
    [SerializeField] int dirtDepth = 6;
    [SerializeField] float difficultyDistance = 250f;
    [SerializeField, Range(0f, 1f)] float gapChance = 0.10f;
    [SerializeField, Range(0f, 1f)] float groundCoinChance = 0.03f;
    [SerializeField, Range(0f, 1f)] float platformCoinChance = 0.25f;
    [SerializeField, Range(0f, 1f)] float platformChance = 0.06f;
    [SerializeField, Range(0f, 1f)] float enemyChance = 0.05f;
    [SerializeField, Range(0f, 1f)] float flyerChance = 0.03f;
    [SerializeField, Range(0f, 1f)] float spikeChance = 0.03f;

    int nextX, cleanX, height, gapLeft, platformLeft, platformY;
    int enemyCooldown, flyerCooldown, spikeCooldown;
    bool bossMode, arenaStarted, bossSpawned;
    int arenaStartX, arenaEndX, arenaHeight;

    public bool HasBoss => bossPrefab != null;
    public void StartBoss() { bossMode = true; }

    void Start()
    {
        tilemap.ClearAllTiles();
        nextX = startX;
        cleanX = startX;
        height = 0;
    }

    void Update()
    {
        while (nextX < player.position.x + generateAhead) GenerateColumn();

        while (cleanX < player.position.x - keepBehind)
        {
            ClearColumn(cleanX);
            cleanX++;
        }
    }

    void GenerateColumn()
    {
        if (bossMode && gapLeft == 0)
        {
            GenerateArenaColumn();
            return;
        }

        float diff = Mathf.Clamp01((nextX - startX) / difficultyDistance);
        bool safe = nextX < startX + safeColumns;

        // platform melayang
        if (platformLeft == 0 && !safe && Random.value < platformChance)
        {
            platformLeft = Random.Range(3, 6);
            platformY = height + Random.Range(3, 5);
        }
        if (platformLeft > 0)
        {
            tilemap.SetTile(new Vector3Int(nextX, platformY, 0), grassTile);
            if (Random.value < platformCoinChance) SpawnCoin(nextX, platformY + 1);
            platformLeft--;
        }

        // celah
        if (gapLeft == 0 && !safe && Random.value < gapChance + diff * 0.08f)
            gapLeft = Random.Range(2, 5);

        if (gapLeft > 0)
        {
            gapLeft--;
            nextX++;
            return;
        }

        if (!safe && Random.value < 0.3f)
            height = Mathf.Clamp(height + Random.Range(-1, 2), minHeight, maxHeight);

        PlaceGround(nextX, height);

        if (!safe && Random.value < groundCoinChance)
            SpawnCoin(nextX, height + 2);

        // duri
        bool spikeHere = false;
        if (spikeCooldown > 0) spikeCooldown--;
        if (!safe && spikePrefab != null && spikeCooldown == 0 && Random.value < spikeChance + diff * 0.04f)
        {
            Vector3 pos = tilemap.GetCellCenterWorld(new Vector3Int(nextX, height + 1, 0));
            Instantiate(spikePrefab, pos, Quaternion.identity);
            spikeHere = true;
            spikeCooldown = 9;
        }

        // musuh darat
        if (enemyCooldown > 0) enemyCooldown--;
        if (!spikeHere && !safe && enemyPrefab != null && enemyCooldown == 0 && Random.value < enemyChance + diff * 0.07f)
        {
            Vector3 pos = tilemap.GetCellCenterWorld(new Vector3Int(nextX, height + 1, 0));
            Instantiate(enemyPrefab, pos, Quaternion.identity);
            enemyCooldown = Mathf.RoundToInt(Mathf.Lerp(8, 4, diff));
        }

        // musuh terbang
        if (flyerCooldown > 0) flyerCooldown--;
        if (!safe && flyerPrefab != null && flyerCooldown == 0 && Random.value < flyerChance + diff * 0.04f)
        {
            Vector3 pos = tilemap.GetCellCenterWorld(new Vector3Int(nextX, height + 4, 0));
            Instantiate(flyerPrefab, pos, Quaternion.identity);
            flyerCooldown = 12;
        }

        nextX++;
    }

    void GenerateArenaColumn()
    {
        platformLeft = 0;

        if (!arenaStarted)
        {
            arenaStarted = true;
            arenaStartX = nextX + 6;
            arenaEndX = arenaStartX + 20;
            arenaHeight = height;
        }

        PlaceGround(nextX, arenaHeight);

        if (!bossSpawned && bossPrefab != null && nextX == arenaStartX + 10)
        {
            bossSpawned = true;
            Vector3 pos = tilemap.GetCellCenterWorld(new Vector3Int(nextX, arenaHeight + 3, 0));
            GameObject boss = Instantiate(bossPrefab, pos, Quaternion.identity);

            float minX = tilemap.GetCellCenterWorld(new Vector3Int(arenaStartX + 2, arenaHeight, 0)).x;
            float maxX = tilemap.GetCellCenterWorld(new Vector3Int(arenaEndX - 2, arenaHeight, 0)).x;
            Boss b = boss.GetComponent<Boss>();
            if (b != null) b.SetBounds(minX, maxX);
        }

        nextX++;
    }

    void PlaceGround(int x, int y)
    {
        tilemap.SetTile(new Vector3Int(x, y, 0), grassTile);
        for (int depth = 1; depth <= dirtDepth; depth++)
            tilemap.SetTile(new Vector3Int(x, y - depth, 0), dirtTile);
    }

    void SpawnCoin(int x, int y)
    {
        Vector3 pos = tilemap.GetCellCenterWorld(new Vector3Int(x, y, 0));
        Instantiate(coinPrefab, pos, Quaternion.identity);
    }

    void ClearColumn(int x)
    {
        for (int y = minHeight - dirtDepth; y <= maxHeight + 6; y++)
            tilemap.SetTile(new Vector3Int(x, y, 0), null);
    }
}