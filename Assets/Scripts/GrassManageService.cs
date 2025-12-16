using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using DG.Tweening;

public class GrassManageService : MonoBehaviour
{
    [SerializeField] private List<BoxCollider> spawnAreas;
    [SerializeField] private List<GameObject> grassPrefabs;

    [Header("Spawning")]
    [SerializeField] private int grassCount = 100;

    [Header("Regrowth")]
    [SerializeField] private float regrowthSpeed = 0.5f;
    [SerializeField] private float afterMowScale = 0.01f;

    [Header("Collect Animation")]
    [SerializeField] private Transform playerTransform;
    [SerializeField] private float collectAnimationDuration = 0.7f;
    [SerializeField] private float collectJumpPower = 1.5f;
    [SerializeField] private LayerMask temporaryLayer;

    private readonly List<Grass> managedGrass = new List<Grass>();
    private readonly List<Grass> regrowingGrass = new List<Grass>();
    private int _tempLayerIndex;

    private void Awake()
    {
        _tempLayerIndex = ToLayerIndex(temporaryLayer.value);
        InitializeField();
    }

    private void Update()
    {
        ProcessRegrowth();
    }

    private void OnDestroy()
    {
        foreach (var grass in managedGrass)
        {
            if (grass != null)
            {
                grass.onMow -= HandleGrassMowed;
            }
        }
        DOTween.KillAll();
    }

    private void InitializeField()
    {
        if (spawnAreas.Count == 0 || grassPrefabs.Count == 0 || playerTransform == null) return;

        for (int i = 0; i < grassCount; i++)
        {
            GameObject prefab = grassPrefabs[Random.Range(0, grassPrefabs.Count)];
            Vector3 spawnPoint = GetRandomSpawnPoint();
            
            GameObject grassObject = Instantiate(prefab, spawnPoint, GetRandomRotation(), transform);
            Grass grassComponent = grassObject.GetComponent<Grass>();
            
            grassComponent.onMow += HandleGrassMowed;
            managedGrass.Add(grassComponent);
        }
    }

    private async void HandleGrassMowed(Grass mowedGrass)
    {
        GameObject grassObject = mowedGrass.gameObject;
        Transform grassTransform = mowedGrass.transform;
        int originalLayer = grassObject.layer;
        
        grassObject.layer = _tempLayerIndex;
        Vector3 startPosition = grassTransform.position;
        Vector3 startScale = grassTransform.localScale;

        float elapsedTime = 0f;
        while (elapsedTime < collectAnimationDuration)
        {
            if(grassTransform == null)
                return;
            
            elapsedTime += Time.deltaTime;
            float progress = Mathf.Clamp01(elapsedTime / collectAnimationDuration);
            
            Vector3 targetPosition = playerTransform.position;
            float jumpHeight = collectJumpPower * Mathf.Sin(progress * Mathf.PI);
            
            grassTransform.position = Vector3.Lerp(startPosition, targetPosition, progress) + Vector3.up * jumpHeight;
            grassTransform.localScale = Vector3.Lerp(startScale, Vector3.zero, progress);
            
            await Task.Yield();
        }

        if(grassTransform == null)
            return;
        
        grassTransform.position = GetRandomSpawnPoint();
        grassTransform.rotation = GetRandomRotation();
        grassTransform.localScale = Vector3.one * afterMowScale;
        grassObject.layer = originalLayer;

        if (!regrowingGrass.Contains(mowedGrass))
        {
            regrowingGrass.Add(mowedGrass);
        }
    }

    private void ProcessRegrowth()
    {
        for (int i = regrowingGrass.Count - 1; i >= 0; i--)
        {
            Grass grass = regrowingGrass[i];
            if (grass == null)
            {
                regrowingGrass.RemoveAt(i);
                continue;
            }
            Transform grassTransform = grass.transform;
            
            grassTransform.localScale = Vector3.MoveTowards(grassTransform.localScale, Vector3.one, regrowthSpeed * Time.deltaTime);

            if (grassTransform.localScale == Vector3.one)
            {
                regrowingGrass.RemoveAt(i);
            }
        }
    }

    private Vector3 GetRandomSpawnPoint()
    {
        BoxCollider randomArea = spawnAreas[Random.Range(0, spawnAreas.Count)];
        Bounds bounds = randomArea.bounds;

        float x = Random.Range(bounds.min.x, bounds.max.x);
        float y = bounds.center.y;
        float z = Random.Range(bounds.min.z, bounds.max.z);

        return new Vector3(x, y, z);
    }

    private Quaternion GetRandomRotation()
    {
        return Quaternion.Euler(new Vector3(0, Random.Range(0f, 360f), 0));
    }

    private int ToLayerIndex(int bitmask)
    {
        int result = bitmask > 0 ? 0 : -1;
        while (bitmask > 1)
        {
            bitmask >>= 1;
            result++;
        }
        return result;
    }
}