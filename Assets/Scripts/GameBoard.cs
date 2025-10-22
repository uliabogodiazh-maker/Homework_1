using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

[DefaultExecutionOrder(-1)]
public class GameBoard : MonoBehaviour
{
    [SerializeField] private Tilemap currentState;
    [SerializeField] private Tilemap nextState;
    [SerializeField] private Tile aliveTile;
    [SerializeField] private Tile deadTile;
    [SerializeField] private Pattern pattern;
    [SerializeField] private float updateInterval = 0.05f;
    [SerializeField] private Pattern[] availablePatterns;
    private int currentPatternIndex = 0;

    private readonly HashSet<Vector3Int> aliveCells = new();
    private readonly HashSet<Vector3Int> cellsToCheck = new();

    public int population { get; private set; }
    public int iterations { get; private set; }
    public float time { get; private set; }

    // Добавляем переменную для управления симуляцией
    private bool simulationRunning = false;

public void Start()
{
    SetPattern(pattern);
    
    // НЕ запускаем симуляцию автоматически
    simulationRunning = false;
    enabled = false;
    
    Debug.Log("Игра готова, но на паузе");
}

    public void SetPattern(Pattern pattern)
    {
        Clear();

        Vector2Int center = pattern.GetCenter();

        for (int i = 0; i < pattern.cells.Length; i++)
        {
            Vector3Int cell = (Vector3Int)(pattern.cells[i] - center);
            currentState.SetTile(cell, aliveTile);
            aliveCells.Add(cell);
        }

        population = aliveCells.Count;
    }

    private void Clear()
    {
        aliveCells.Clear();
        cellsToCheck.Clear();
        currentState.ClearAllTiles();
        nextState.ClearAllTiles();
        population = 0;
        iterations = 0;
        time = 0f;
    }

   /* private void OnEnable()
    {
        if (simulationRunning)
        {
            StartCoroutine(Simulate());
        }
    }*/

    private IEnumerator Simulate()
    {
        var interval = new WaitForSeconds(updateInterval);
        yield return interval;

        // Добавляем проверку simulationRunning
        while (enabled && simulationRunning)
        {
            UpdateState();
            population = aliveCells.Count;
            iterations++;
            time += updateInterval;
            yield return interval;
        }
    }

    private void UpdateState()
    {
        cellsToCheck.Clear();

        // Gather cells to check
        foreach (Vector3Int cell in aliveCells)
        {
            for (int x = -1; x <= 1; x++)
            {
                for (int y = -1; y <= 1; y++)
                {
                    cellsToCheck.Add(cell + new Vector3Int(x, y));
                }
            }
        }

        // Transition cells to the next state
        foreach (Vector3Int cell in cellsToCheck)
        {
            int neighbors = CountNeighbors(cell);
            bool alive = IsAlive(cell);

            if (!alive && neighbors == 3)
            {
                nextState.SetTile(cell, aliveTile);
                aliveCells.Add(cell);
            }
            else if (alive && (neighbors < 2 || neighbors > 3))
            {
                nextState.SetTile(cell, deadTile);
                aliveCells.Remove(cell);
            }
            else // no change
            {
                nextState.SetTile(cell, currentState.GetTile(cell));
            }
        }

        // Swap current state with next state
        Tilemap temp = currentState;
        currentState = nextState;
        nextState = temp;
        nextState.ClearAllTiles();
    }

    private int CountNeighbors(Vector3Int cell)
    {
        int count = 0;

        for (int x = -1; x <= 1; x++)
        {
            for (int y = -1; y <= 1; y++)
            {
                Vector3Int neighbor = cell + new Vector3Int(x, y);

                if (x == 0 && y == 0) {
                    continue;
                } else if (IsAlive(neighbor)) {
                    count++;
                }
            }
        }

        return count;
    }

    private bool IsAlive(Vector3Int cell)
    {
        return currentState.GetTile(cell) == aliveTile;
    }

    // Методы для смены паттернов
    public void NextPattern()
    {
        if (availablePatterns != null && availablePatterns.Length > 0)
        {
            currentPatternIndex = (currentPatternIndex + 1) % availablePatterns.Length;
            SetPattern(availablePatterns[currentPatternIndex]);
            Debug.Log($"Next Pattern: {currentPatternIndex}");
        }
        else
        {
            Debug.LogWarning("No available patterns in array!");
            Clear();
        }
    }

    public void PreviousPattern()
    {
        if (availablePatterns != null && availablePatterns.Length > 0)
        {
            currentPatternIndex--;
            if (currentPatternIndex < 0) 
                currentPatternIndex = availablePatterns.Length - 1;
            
            SetPattern(availablePatterns[currentPatternIndex]);
            Debug.Log($"Previous Pattern: {currentPatternIndex}");
        }
        else
        {
            Debug.LogWarning("No available patterns in array!");
            Clear();
        }
    }

    public void SetRandomPattern()
    {
        Clear();
        
        // Простая случайная генерация
        for (int x = -10; x <= 10; x++)
        {
            for (int y = -10; y <= 10; y++)
            {
                if (Random.Range(0, 100) < 20) // 20% chance
                {
                    Vector3Int cell = new Vector3Int(x, y, 0);
                    currentState.SetTile(cell, aliveTile);
                    aliveCells.Add(cell);
                }
            }
        }
        
        population = aliveCells.Count;
    }

    // Методы управления симуляцией
    public void StartSimulation()
    {
        simulationRunning = true;
        enabled = true;
        
        // Запускаем корутину если она не запущена
        if (!IsInvoking("SimulateCoroutine"))
        {
            StartCoroutine(Simulate());
        }
        StartCoroutine(Simulate());
        Debug.Log("🎮 СИМУЛЯЦИЯ ЗАПУЩЕНА!");
    }

    public void StopSimulation()
    {
        simulationRunning = false;
        enabled = false;
        StopAllCoroutines();
        Debug.Log("🛑 СИМУЛЯЦИЯ ОСТАНОВЛЕНА!");
    }

    public void ToggleSimulation()
    {
        simulationRunning = !simulationRunning;
        enabled = simulationRunning;
        
        if (simulationRunning)
        {
            Debug.Log("⏯️ СИМУЛЯЦИЯ ВОЗОБНОВЛЕНА");
            StartCoroutine(Simulate());
        }
        else
        {
            Debug.Log("⏸️ СИМУЛЯЦИЯ НА ПАУЗЕ");
            StopAllCoroutines();
        }
    }

    public void NextStep()
    {
        if (!simulationRunning)
        {
            UpdateState();
            population = aliveCells.Count;
            iterations++;
            Debug.Log("➡️ СДЕЛАН ОДИН ШАГ");
        }
    }
}