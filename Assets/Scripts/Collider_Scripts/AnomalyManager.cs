using System.Collections.Generic;
using UnityEngine;

public class AnomalyManager : MonoBehaviour
{
    // These correspond to the buttons displayed by UIManager.anomalyMenu.
    public enum AnomalyCategory
    {
        WrongFloorNumber,
        WrongObjectOrder,
        WrongSizeOrShape,
        SpookyElements,
        Chase,
        None
    }

    [Header("Anomaly Spawning")]
    public Transform[] spawnPoints;
    public GameObject[] anomalies;

    [Header("Answer for Each Anomaly Prefab")]
    [Tooltip("Assign one category for each prefab in anomalies, using the same array index.")]
    [SerializeField] private AnomalyCategory[] anomalyCategories;

    // Persist across scene reloads, but not between separate play sessions.
    private static readonly HashSet<int> completedAnomalies = new HashSet<int>();
    private static int activeAnomalyIndex = -1;
    private static int activeSpawnIndex = -1;

    public int CurrentAnomalyIndex { get; private set; } = -1;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void InitializeRun()
    {
        ResetRun();
    }

    private void Start()
    {
        if (anomalies == null || anomalies.Length == 0 ||
            anomalyCategories == null || anomalyCategories.Length != anomalies.Length)
        {
            Debug.LogError("AnomalyManager: The Anomalies and Anomaly Categories arrays " +
                           "must be non-empty and have the same number of elements.");
            return;
        }

        SpawnAnomaly();
    }

    private void SpawnAnomaly()
    {
        if (spawnPoints == null || spawnPoints.Length == 0)
        {
            Debug.LogError("AnomalyManager: No spawn points are assigned.");
            return;
        }

        bool retryPrevious =
            activeAnomalyIndex >= 0 &&
            activeAnomalyIndex < anomalies.Length &&
            anomalies[activeAnomalyIndex] != null &&
            !completedAnomalies.Contains(activeAnomalyIndex);

        if (!retryPrevious)
        {
            List<int> available = new List<int>();
            for (int i = 0; i < anomalies.Length; i++)
            {
                if (anomalies[i] != null && !completedAnomalies.Contains(i))
                    available.Add(i);
            }

            if (available.Count == 0)
            {
                Debug.Log("AnomalyManager: All anomalies completed.");
                return;
            }

            activeAnomalyIndex = available[Random.Range(0, available.Count)];
            activeSpawnIndex = -1;
        }

        bool reuseSpawn = activeSpawnIndex >= 0 &&
                          activeSpawnIndex < spawnPoints.Length &&
                          spawnPoints[activeSpawnIndex] != null;

        if (!reuseSpawn)
        {
            List<int> validSpawnIndices = new List<int>();
            for (int i = 0; i < spawnPoints.Length; i++)
            {
                if (spawnPoints[i] != null)
                    validSpawnIndices.Add(i);
            }

            if (validSpawnIndices.Count == 0)
            {
                Debug.LogError("AnomalyManager: No valid spawn points found.");
                return;
            }

            activeSpawnIndex = validSpawnIndices[Random.Range(0, validSpawnIndices.Count)];
        }

        CurrentAnomalyIndex = activeAnomalyIndex;

        Instantiate(
            anomalies[activeAnomalyIndex],
            spawnPoints[activeSpawnIndex].position,
            Quaternion.identity);

        Debug.Log((retryPrevious ? "Retrying anomaly: " : "New anomaly: ") +
                  anomalies[activeAnomalyIndex].name);
    }

    public bool TryGetCurrentAnomalyCategory(out AnomalyCategory category)
    {
        category = default(AnomalyCategory);

        if (CurrentAnomalyIndex < 0 ||
            anomalies == null ||
            anomalyCategories == null ||
            anomalyCategories.Length != anomalies.Length ||
            CurrentAnomalyIndex >= anomalies.Length)
        {
            return false;
        }

        category = anomalyCategories[CurrentAnomalyIndex];
        return true;
    }

    // Called only after the player selects the correct category.
    // Returns true if no unused anomaly prefabs remain.
    public bool CompleteCurrentAnomaly()
    {
        if (CurrentAnomalyIndex < 0)
        {
            Debug.LogError("AnomalyManager: No active anomaly to complete.");
            return false;
        }

        completedAnomalies.Add(CurrentAnomalyIndex);
        Debug.Log("Completed anomaly index: " + CurrentAnomalyIndex);

        activeAnomalyIndex = -1;
        activeSpawnIndex = -1;
        CurrentAnomalyIndex = -1;

        return !HasUnusedAnomalies();
    }

    public bool HasUnusedAnomalies()
    {
        if (anomalies == null)
            return false;

        for (int i = 0; i < anomalies.Length; i++)
        {
            if (anomalies[i] != null && !completedAnomalies.Contains(i))
                return true;
        }

        return false;
    }

    public int GetCompletedAnomalyCount()
    {
        return completedAnomalies.Count;
    }

    public static void ResetRun()
    {
        completedAnomalies.Clear();
        activeAnomalyIndex = -1;
        activeSpawnIndex = -1;
    }
}


