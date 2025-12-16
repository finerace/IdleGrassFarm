using System.Collections.Generic;
using UnityEngine;

public class InventoryViewService : MonoBehaviour
{
    [SerializeField] private InventoryWobbleService wobbleService;
    [Space]
    [SerializeField] private GameObject itemPrefab;
    [SerializeField] private Transform stackParent;
    [SerializeField] private int valuePerItem = 10;
    [SerializeField] private float itemHeightOffset = 1f;
    [SerializeField] private float scaleDamping = 0.1f;

    private List<Transform> spawnedItems = new List<Transform>();
    private List<float> targetScalesY = new List<float>();
    private List<Vector3> scaleVelocities = new List<Vector3>();

    private void Update()
    {
        wobbleService.UpdateWobblePhysics();
        UpdateVisuals();
    }
    
    public void SetCapacity(int newCapacity)
    {
        if (valuePerItem <= 0) return;
        
        int itemsNeeded = Mathf.CeilToInt((float)newCapacity / valuePerItem);

        while (spawnedItems.Count < itemsNeeded)
        {
            GameObject item = Instantiate(itemPrefab, stackParent.position, stackParent.rotation, stackParent);
            item.transform.localScale = Vector3.zero;
            
            spawnedItems.Add(item.transform);
            targetScalesY.Add(0f);
            scaleVelocities.Add(Vector3.zero);
        }

        while (spawnedItems.Count > itemsNeeded)
        {
            int lastIndex = spawnedItems.Count - 1;
            Destroy(spawnedItems[lastIndex].gameObject);

            spawnedItems.RemoveAt(lastIndex);
            targetScalesY.RemoveAt(lastIndex);
            scaleVelocities.RemoveAt(lastIndex);
        }

        wobbleService.ResizePool(spawnedItems.Count);
    }

    public void UpdateView(int currentAmount)
    {
        CalculateTargetScales(currentAmount);
    }

    public GameObject GetVisualBlockForSale()
    {
        int indexToTake = -1;

        for (int i = spawnedItems.Count - 1; i >= 0; i--)
        {
            if (targetScalesY[i] >= 0.99f)
            {
                indexToTake = i;
                break;
            }
        }

        if (indexToTake == -1 && spawnedItems.Count > 0 && targetScalesY[0] > 0.01f)
            indexToTake = 0;

        if (indexToTake != -1)
        {
            Transform original = spawnedItems[indexToTake];
            GameObject visualCopy = Instantiate(itemPrefab, original.position, original.rotation);
            visualCopy.transform.localScale = original.localScale;
            
            original.localScale = Vector3.zero;
            targetScalesY[indexToTake] = 0f; 
            
            return visualCopy;
        }

        return null;
    }
    
    private void CalculateTargetScales(int currentAmount)
    {
        int remainingAmount = currentAmount;
        for (int i = 0; i < spawnedItems.Count; i++)
        {
            float scaleY = Mathf.Clamp01((float)remainingAmount / valuePerItem);
            targetScalesY[i] = scaleY;
            remainingAmount -= valuePerItem;
        }
    }

    private void UpdateVisuals()
    {
        Vector3 parentPosition = stackParent.position;
        Quaternion parentRotation = stackParent.rotation;

        for (int i = 0; i < spawnedItems.Count; i++)
        {
            Transform item = spawnedItems[i];
            
            wobbleService.GetWobbleCorrection(i, out Vector3 wobblePos, out Quaternion wobbleRot);

            Vector3 targetScale = Vector3.one * targetScalesY[i];
            Vector3 scaleVel = scaleVelocities[i];
            item.localScale = Vector3.SmoothDamp(item.localScale, targetScale, ref scaleVel, scaleDamping);
            scaleVelocities[i] = scaleVel;

            item.rotation = parentRotation * wobbleRot;
            item.position = parentPosition + parentRotation * wobblePos;

            parentPosition = item.position + item.rotation * (Vector3.up * item.localScale.y * itemHeightOffset);
            parentRotation = item.rotation;
        }
    }
}