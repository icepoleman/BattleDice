using UnityEngine;
using System.Collections.Generic;
using Pathfinding;

public class PacManManager : MonoBehaviour
{
    [SerializeField] GameObject wallPrefab;
    [SerializeField] float cellSize = 1f;
    [SerializeField] string mapFileName = "pacMan_map1";
    [SerializeField] AstarPath astarPath;
    [SerializeField] List<Ghost> ghosts = new List<Ghost>();
    [SerializeField] PacManPlayer pacManPlayer;
    [SerializeField] Transform wallRoot;

    void Awake()
    {
        if (pacManPlayer != null)
            pacManPlayer.enabled = false;

        foreach (Ghost ghost in ghosts)
        {
            if (ghost != null)
                ghost.enabled = false;
        }
    }

    void Start()
    {
        List<string[]> mapRows = CSVReader.Instance.LoadPacManMapCSV(mapFileName);
        if (mapRows == null)
            return;

        if (wallPrefab == null)
        {
            Debug.LogError("PacManManager 未設定 wallPrefab");
            return;
        }

        for (int row = 0; row < mapRows.Count; row++)
        {
            string[] mapRow = mapRows[row];
            for (int column = 0; column < mapRow.Length; column++)
            {
                string wallType = mapRow[column].Trim();
                if (string.IsNullOrEmpty(wallType))
                    continue;

                Vector3 position = transform.position + new Vector3(column * cellSize, -row * cellSize, 0f);
                GameObject wallObject = Instantiate(wallPrefab, position, Quaternion.identity, wallRoot);
                wallObject.name = $"Wall_{wallType}_{row}_{column}";

                PacManWall wall = wallObject.GetComponent<PacManWall>();
                if (wall == null)
                {
                    Debug.LogError($"wallPrefab 缺少 PacManWall 元件: {wallObject.name}");
                    continue;
                }

                wall.SetUp(wallType);
            }
        }

        Physics2D.SyncTransforms();

        if (astarPath == null)
            astarPath = AstarPath.active;

        if (astarPath == null)
        {
            Debug.LogError("PacManManager 找不到 AstarPath");
            return;
        }

        astarPath.Scan();
        GameStart();
    }

    public void GameStart()
    {
        if (pacManPlayer != null)
            pacManPlayer.enabled = true;

        foreach (Ghost ghost in ghosts)
        {
            if (ghost != null)
                ghost.enabled = true;
        }
    }
}
