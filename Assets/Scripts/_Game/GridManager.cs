using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class GridManager : MonoBehaviour, IGrid
{
    [Header("Grid Settings")]
    public int width = 8;
    public int height = 8;
    public float tileSize = 1.0f;
    public Vector2 startPosition = new Vector2(-3.5f, -3.5f);

    [Header("Tile Types")]
    public GameObject[] tilePrefabs;
    public GameObject selectedTile;

    [SerializeField] private Tile[] _tiles;
   
    private bool isProcessing = false;

    void Start()
    {
        InitializeGrid();
    }

    void InitializeGrid()
    {
        _tiles = new Tile[width * height];
        print(width * height);

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                Vector2 position = GetPositionFromGrid(x, y);
                int randomType = Random.Range(0, tilePrefabs.Length);
                GameObject tile = Instantiate(tilePrefabs[randomType], position, Quaternion.identity, transform);
                tile.name = $"Tile_{x}_{y}";

                Tile tileScript = tile.GetComponent<Tile>();
                tileScript.SetPosition(x, y);
                tileScript.SetType(randomType);

                // tiles[x, y] = tile;
                // tileDictionary[new Vector2Int(x, y)] = tileScript;
                _tiles[y * width + x] = tileScript;
            }
        }
        // Xóa match có sẵn khi khởi tạo
        StartCoroutine(ClearInitialMatches());
    }

    public Vector2 GetPositionFromGrid(int x, int y)
    {
        return new Vector2(startPosition.x + (x * tileSize), startPosition.y + (y * tileSize));
    }

    public Vector2Int GetGridFromPosition(Vector2 position)
    {
        int x = Mathf.RoundToInt((position.x - startPosition.x) / tileSize);
        int y = Mathf.RoundToInt((position.y - startPosition.y) / tileSize);

        x = Mathf.Clamp(x, 0, width - 1);
        y = Mathf.Clamp(y, 0, height - 1);

        return new Vector2Int(x, y);
    }

    IEnumerator ClearInitialMatches()
    {
        yield return new WaitForSeconds(0.1f);
        while (CheckAndClearMatches())
        {
            yield return new WaitForSeconds(0.2f);
        }
    }

    public bool CheckAndClearMatches()
    {
        bool hasMatches = false;
        List<GameObject> tilesToClear = new List<GameObject>();

        // Check horizontal matches
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width - 2; x++)
            {
                int currentType = GetTileType(x, y);
                if (currentType == -1) continue;

                int matchLength = 1;
                while (x + matchLength < width && GetTileType(x + matchLength, y) == currentType)
                {
                    matchLength++;
                }

                if (matchLength >= 3)
                {
                    for (int i = 0; i < matchLength; i++)
                    {
                        if (!tilesToClear.Contains(GetTile(x + i, y).gameObject))
                        {
                            tilesToClear.Add(GetTile(x + i, y).gameObject);
                        }
                    }
                    hasMatches = true;
                }
                x += matchLength - 1;
            }
        }

        // Check vertical matches
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height - 2; y++)
            {
                int currentType = GetTileType(x, y);
                if (currentType == -1) continue;

                int matchLength = 1;
                while (y + matchLength < height && GetTileType(x, y + matchLength) == currentType)
                {
                    matchLength++;
                }

                if (matchLength >= 3)
                {
                    for (int i = 0; i < matchLength; i++)
                    {
                        if (!tilesToClear.Contains(GetTile(x, y + i).gameObject))
                        {
                            tilesToClear.Add(GetTile(x, y + i).gameObject);
                        }
                    }
                    hasMatches = true;
                }
                y += matchLength - 1;
            }
        }

        if (hasMatches)
        {
            print("Match");
            StartCoroutine(ClearAndRefill(tilesToClear));
        }

        return hasMatches;
    }

    IEnumerator ClearAndRefill(List<GameObject> tilesToClear)
    {
        isProcessing = true;

        // Clear tiles
        foreach (GameObject tile in tilesToClear)
        {
            Tile tileScript = tile.GetComponent<Tile>();
            tileScript.ClearTile();
        }

        yield return new WaitForSeconds(0.3f); // Wait for clear tween

        // Drop tiles
        yield return StartCoroutine(DropTiles());

        // Refill grid
        yield return StartCoroutine(RefillGrid());

        yield return new WaitForSeconds(0.2f);

        // Check new matches
        while (CheckAndClearMatches())
        {
            yield return new WaitForSeconds(0.3f);
        }

        isProcessing = false;
    }

    IEnumerator RefillGrid()
    {
        List<Tween> refillTweens = new List<Tween>();
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                if (GetTile(x, y) == null)
                {
                    int randomType = Random.Range(0, tilePrefabs.Length);
                    Vector2 position = GetPositionFromGrid(x, y);
                    Vector2 startPosition = position + Vector2.up * tileSize * 2; // Start from above
                    GameObject newTile = Instantiate(tilePrefabs[randomType], startPosition, Quaternion.identity, transform);
                    newTile.name = $"Tile_{x}_{y}";

                    Tile tileScript = newTile.GetComponent<Tile>();
                    tileScript.SetPosition(x, y);
                    tileScript.SetType(randomType);

                    SetTile(x, y, tileScript);

                    // Tween down
                    refillTweens.Add(newTile.transform.DOMove(position, 0.5f).SetEase(Ease.OutBounce));
                }
            }
        }
        if (refillTweens.Count > 0)
        {
            Sequence seq = DOTween.Sequence();
            foreach (var tween in refillTweens) seq.Join(tween);
            yield return seq.WaitForCompletion();
        }
    }

    IEnumerator DropTiles()
    {
        List<Tween> dropTweens = new List<Tween>();
        print("Drop Tiles");
        for (int x = 0; x < width; x++)
        {
            int emptyCount = 0;
            for (int y = 0; y < height; y++)
            {
                if (GetTile(x, y) == null)
                {
                    emptyCount++;
                }
                else if (emptyCount > 0)
                {
                    // Move tile down
                    Tile tile = GetTile(x, y);
                    Vector2Int newPos = new Vector2Int(x, y - emptyCount);
                    SetTile(x, y, null);
                    SetTile(newPos.x, newPos.y, tile);
                    tile.SetPosition(newPos.x, newPos.y);
                    
                    Vector2 targetPosition = GetPositionFromGrid(newPos.x, newPos.y);
                    dropTweens.Add(tile.transform.DOMove(targetPosition, 0.2f).SetEase(Ease.OutQuad));
                }
            }
        }
        if (dropTweens.Count > 0)
        {
            Sequence seq = DOTween.Sequence();
            foreach (var tween in dropTweens) seq.Join(tween);
            yield return seq.WaitForCompletion();
        }
    }

    public void SwapTiles(GameObject tileA, GameObject tileB)
    {
        if (isProcessing) return;

        StartCoroutine(SwapAndCheck(tileA, tileB));
    }

    IEnumerator SwapAndCheck(GameObject tileA, GameObject tileB)
    {
        isProcessing = true;

        Tile scriptA = tileA.GetComponent<Tile>();
        Tile scriptB = tileB.GetComponent<Tile>();

        // Swap positions in array
        Vector2Int posA = scriptA.GetPosition();
        Vector2Int posB = scriptB.GetPosition();

        SetTile(posA.x, posA.y, scriptB);
        SetTile(posB.x, posB.y, scriptA);

        // Update tile positions
        scriptA.SetPosition(posB.x, posB.y);
        scriptB.SetPosition(posA.x, posA.y);

        // Animate swap
        yield return StartCoroutine(AnimateSwap(tileA, tileB));

        // Check if swap created matches
        if (CheckAndClearMatches())
        {
            isProcessing = false;
        }
        else
        {
            // Swap back if no matches
            yield return StartCoroutine(AnimateSwap(tileA, tileB));

            SetTile(posA.x, posA.y, scriptA);
            SetTile(posB.x, posB.y, scriptB);

            scriptA.SetPosition(posA.x, posA.y);
            scriptB.SetPosition(posB.x, posB.y);

            isProcessing = false;
        }
    }

    IEnumerator AnimateSwap(GameObject tileA, GameObject tileB)
    {
        Vector3 startPosA = tileA.transform.position;
        Vector3 startPosB = tileB.transform.position;
        float duration = 0.15f;

        // Tween both tiles
        Tween tweenA = tileA.transform.DOMove(startPosB, duration).SetEase(Ease.OutQuad);
        Tween tweenB = tileB.transform.DOMove(startPosA, duration).SetEase(Ease.OutQuad);

        yield return DOTween.Sequence().Join(tweenA).Join(tweenB).WaitForCompletion();
    }

    int GetIndex(int x, int y)
    {
        return y * width + x;
    }

    bool IsValid(int x, int y)
    {
        return x >= 0 && x < width && y >= 0 && y < height;
    }

    public Tile GetTile(int x, int y)
    {
        if (!IsValid(x, y)) return null;
        return _tiles[GetIndex(x, y)];
    }

    public void SetTile(int x, int y, Tile tile)
    {
        if (!IsValid(x, y)) return;
        _tiles[GetIndex(x, y)] = tile;
    }
    int GetTileType(int x, int y)
    {
        Tile tile = GetTile(x, y);
        return tile != null ? tile.type : -1;
    }

    // Tile IGrid.GetTile(int x, int y)
    // {
    //     return GetTile(x, y);
    // }
}