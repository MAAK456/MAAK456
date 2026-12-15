using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Match3Board : MonoBehaviour
{
    [Min(3)] public int width = 8, height = 8;
    public float cellSize = 1f;
    public Transform tileParent;
    public GameObject[] tilePrefabs;
    public int movesRemaining = 30, scorePerTile = 10;
    public int Score { get; private set; }

    private GameObject[,] grid;
    private Vector2Int? selected;
    private bool resolving;

    private void Start()
    {
        if (tilePrefabs == null || tilePrefabs.Length < 3)
        {
            Debug.LogError("Assign at least three tile prefabs.");
            enabled = false;
            return;
        }
        grid = new GameObject[width, height];
        for (int x = 0; x < width; x++)
            for (int y = 0; y < height; y++) Spawn(x, y);
        StartCoroutine(Resolve());
    }

    private void Update()
    {
        if (resolving || movesRemaining <= 0 || !Input.GetMouseButtonDown(0) || Camera.main == null) return;
        Vector3 p = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        Vector2Int cell = new Vector2Int(Mathf.RoundToInt(p.x / cellSize), Mathf.RoundToInt(p.y / cellSize));
        if (!Inside(cell)) return;
        if (selected == null) { selected = cell; return; }
        Vector2Int first = selected.Value;
        selected = null;
        if (Mathf.Abs(first.x-cell.x) + Mathf.Abs(first.y-cell.y) == 1) StartCoroutine(Swap(first, cell));
        else selected = cell;
    }

    private Vector3 Pos(int x, int y) => new Vector3(x * cellSize, y * cellSize, 0);
    private bool Inside(Vector2Int p) => p.x >= 0 && p.x < width && p.y >= 0 && p.y < height;

    private void Spawn(int x, int y)
    {
        GameObject prefab = tilePrefabs[Random.Range(0, tilePrefabs.Length)];
        grid[x,y] = Instantiate(prefab, Pos(x,y), Quaternion.identity, tileParent);
    }

    private void SwapCells(Vector2Int a, Vector2Int b)
    {
        GameObject t = grid[a.x,a.y];
        grid[a.x,a.y] = grid[b.x,b.y];
        grid[b.x,b.y] = t;
        grid[a.x,a.y].transform.position = Pos(a.x,a.y);
        grid[b.x,b.y].transform.position = Pos(b.x,b.y);
    }

    private IEnumerator Swap(Vector2Int a, Vector2Int b)
    {
        resolving = true;
        SwapCells(a,b);
        yield return new WaitForSeconds(.12f);
        if (Matches().Count == 0) SwapCells(a,b);
        else { movesRemaining--; yield return Resolve(); }
        resolving = false;
    }

    private bool Same(int ax, int ay, int bx, int by)
    {
        if (grid[ax,ay] == null || grid[bx,by] == null) return false;
        var a = grid[ax,ay].GetComponent<SpriteRenderer>();
        var b = grid[bx,by].GetComponent<SpriteRenderer>();
        return a != null && b != null && a.sprite == b.sprite;
    }

    private HashSet<Vector2Int> Matches()
    {
        var found = new HashSet<Vector2Int>();
        for (int y=0; y<height; y++)
        for (int x=0; x<width; x++)
        {
            if (grid[x,y] == null) continue;
            int n=1;
            while (x+n<width && Same(x,y,x+n,y)) n++;
            if (n>=3) for(int i=0;i<n;i++) found.Add(new Vector2Int(x+i,y));
            n=1;
            while (y+n<height && Same(x,y,x,y+n)) n++;
            if (n>=3) for(int i=0;i<n;i++) found.Add(new Vector2Int(x,y+i));
        }
        return found;
    }

    private IEnumerator Resolve()
    {
        resolving = true;
        while (true)
        {
            var matches = Matches();
            if (matches.Count == 0) break;
            foreach (var p in matches) { Destroy(grid[p.x,p.y]); grid[p.x,p.y] = null; }
            Score += matches.Count * scorePerTile;
            yield return new WaitForSeconds(.15f);
            for (int x=0; x<width; x++)
            {
                int write=0;
                for (int y=0; y<height; y++)
                    if (grid[x,y] != null)
                    {
                        if (write != y) { grid[x,write]=grid[x,y]; grid[x,y]=null; grid[x,write].transform.position=Pos(x,write); }
                        write++;
                    }
                for (int y=write; y<height; y++) Spawn(x,y);
            }
            yield return new WaitForSeconds(.15f);
        }
        resolving = false;
    }
}
