using System.Collections.Generic;
using UnityEngine;

public class MapGen : MonoBehaviour
{
    [Header("Prefabs")]
    [SerializeField] private GameObject floorPrefab;
    [SerializeField] private GameObject wallPrefab;
    [SerializeField] private GameObject platformPrefab;
    [SerializeField] private GameObject enemyPrefab;
    [SerializeField] private Transform player;

    [Header("Map Settings")]
    [SerializeField] private float sectionSize = 6f;
    [SerializeField] private int sectionsAhead = 14;
    [SerializeField] private int sectionsBehind = 6;
    [SerializeField] private int minStraight = 2;
    [SerializeField] private int maxStraight = 5;

    [Header("Enemies Spawn Settings")]
    [SerializeField] private int safesections = 3;
    [SerializeField] private float enemyChance = 0.6f;
    [SerializeField] private float platformSize = 1.5f;
    [SerializeField] private float minHeight = 0.5f;
    [SerializeField] private float maxHeight = 4f;
    private Vector2Int[] Dirs = new Vector2Int[]
    {
        new Vector2Int(0, 1),
        new Vector2Int(1, 0),
        new Vector2Int(0, -1),
        new Vector2Int(-1, 0)
    };

    private List<Vector2Int> sections = new List<Vector2Int>();
    private List<GameObject> built = new List<GameObject>();

    private int nextBuild = 0;
    private int oldest = 0;
    private int playerIndex = 0;
    private int forgetBefore = 0;

    Vector2Int pos;
    private int dir = 0;
    private int straightLeft = 0;
    private int lastSide = 0;
    private int sameSideCount = 0;

    void Start()
    {
        GameObject p = GameObject.FindWithTag("Player");
        if (p != null)
        {
            player = p.transform;
        }

        if (minStraight < 1)
        {
            minStraight = 1;
        }
        if (maxStraight < minStraight)
        {
            maxStraight = minStraight;
        }
        // Initialize the starting position and direction for the map generation
        sections.Add(pos);
        straightLeft = Random.Range(minStraight, maxStraight + 1);

        while (nextBuild < sectionsAhead)
        {
            Buildsection(nextBuild);
            nextBuild++;
        }

    }

    void Update()
    {
        UpdatePlayerIndex();

        while (nextBuild < playerIndex + sectionsAhead)
        {
            Buildsection(nextBuild);
            nextBuild++;
        }

        while (oldest < playerIndex - sectionsBehind)
        {
            RemoveSection(oldest);
            oldest++;
        }
    }

    void UpdatePlayerIndex()
    {
        // Find the closest section to the player's position and update the playerIndex
        float best = float.MaxValue;
        int closest = playerIndex;

        for (int i = oldest; i < nextBuild; i++)
        {
            Vector3 offset = SectionToWorld(sections[i]) - player.position;
            offset.y = 0f;

            if (offset.sqrMagnitude < best)
            {
                best = offset.sqrMagnitude;
                closest = i;
            }
        }

        if (closest > playerIndex)
        {
            playerIndex = closest;
        }
    }

    bool IsUsed(Vector2Int spot)
    {
        // Check if the given section spot has already been used in the generated sections
        int start = oldest;
        if (forgetBefore > start)
        {
            start = forgetBefore;
        }

        for (int i = start; i < sections.Count; i++)
        {
            if (sections[i] == spot)
            {
                return true;
            }
        }
        return false;
    }

    void AddSection()
    {
        // Add a new section to the map, determining its direction and position based on the current state
        if (straightLeft <= 0)
        {
            TryTurn(true);
            straightLeft = Random.Range(minStraight, maxStraight + 1);
        }

        if (IsUsed(pos + Dirs[dir]))
        {
            bool turned = TryTurn(false);

            if (turned == false)
            {
                forgetBefore = sections.Count - 1;
            }
        }

        pos = pos + Dirs[dir];
        sections.Add(pos);
        straightLeft--;
    }

    bool TryTurn(bool limitSameSide)
    {
        // Attempt to turn the path in a random direction
        int firstSide = 3;
        if (Random.value < 0.5f)
        {
            firstSide = 1;
        }
        int secondSide = 4 - firstSide;

        if (TrySide(firstSide, limitSameSide))
        {
            return true;
        }
        if (TrySide(secondSide, limitSameSide))
        {
            return true;
        }
        return false;
    }

    bool TrySide(int side, bool limitSameSide)
    {
        // Check if turning in the specified side direction is valid
        if (limitSameSide == true && side == lastSide && sameSideCount >= 2)
        {
            return false;
        }

        int newDir = (dir + side) % 4;

        if (IsUsed(pos + Dirs[newDir]))
        {
            return false;
        }

        dir = newDir;

        if (side == lastSide)
        {
            sameSideCount++;
        }
        else
        {
            sameSideCount = 1;
        }
        lastSide = side;

        return true;
    }

    void Buildsection(int i)
    {
        
        while (sections.Count <= i + 1)
        {
            AddSection();
        }
        // Calculate the world position of the section and create its GameObject representation
        Vector3 center = SectionToWorld(sections[i]);

        GameObject section = new GameObject("section " + i);
        section.transform.SetParent(transform, false);
        section.transform.position = center;
        built.Add(section);

        Instantiate(floorPrefab, center, Quaternion.identity, section.transform);

        for (int d = 0; d < 4; d++)
        {
            Vector2Int neighbour = sections[i] + Dirs[d];

            bool open = false;
            if (i > 0 && sections[i - 1] == neighbour)
            {
                open = true;
            }
            if (sections[i + 1] == neighbour)
            {
                open = true;
            }
            // Instantiate walls for the section if there are no adjacent sections in that direction
            if (open == false)
            {
                Vector3 wallPos = center + new Vector3(Dirs[d].x, 0f, Dirs[d].y) * (sectionSize * 0.5f);

                float wallAngle = 0f;
                if (d == 1 || d == 3)
                {
                    wallAngle = 90f;
                }

                Instantiate(wallPrefab, wallPos, Quaternion.Euler(0f, wallAngle, 0f), section.transform);
            }
        }
        if (i >= safesections)
        {
            if (Random.value < enemyChance)
            {
                SpawnEnemy(section.transform, center);
            }
        }
    }

    void SpawnEnemy(Transform parent, Vector3 center)
    {
        float range = sectionSize * 0.5f - platformSize * 0.5f - 0.5f;
        if (range < 0f)
        {
            range = 0f;
        }
        // Randomly determine the height and position for the enemy platform and instantiate
        float height = Random.Range(minHeight, maxHeight);
        float offsetX = Random.Range(-range, range);
        float offsetZ = Random.Range(-range, range);
        Vector3 spot = center + new Vector3(offsetX, 0f, offsetZ);

        GameObject stand = Instantiate(platformPrefab, spot + Vector3.up * (height * 0.5f), Quaternion.identity, parent);
        stand.transform.localScale = new Vector3(platformSize, height, platformSize);

        Instantiate(enemyPrefab, spot + Vector3.up * height, Quaternion.identity, parent);
    }

    void RemoveSection(int i)
    {
        if (built[i] != null)
        {
            Destroy(built[i]);
        }
        built[i] = null;
    }

    Vector3 SectionToWorld(Vector2Int section)
    {
        // Convert the section coordinates to world position
        return transform.position + new Vector3(section.x * sectionSize, 0f, section.y * sectionSize);
    }
}