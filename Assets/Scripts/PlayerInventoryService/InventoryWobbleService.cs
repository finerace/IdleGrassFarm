using System.Collections.Generic;
using UnityEngine;

public class InventoryWobbleService : MonoBehaviour
{
    [SerializeField] private PlayerMovementService movementService;
    [Space]
    [SerializeField] private float positionIntensity = 0.5f;
    [SerializeField] private float rotationIntensity = 1.5f;
    [SerializeField] private float wobbleDamping = 0.3f;
    [SerializeField] private float propagationFactor = 0.2f;

    private List<Vector3> wobblePosOffsets = new List<Vector3>();
    private List<Vector3> wobblePosVelocities = new List<Vector3>();
    private List<Quaternion> wobbleRotations = new List<Quaternion>();
    private List<Vector3> wobbleRotVelocities = new List<Vector3>();
    
    private Vector3 lastPlayerVelocity;

    public void ResizePool(int targetCount)
    {
        while (wobblePosOffsets.Count < targetCount)
        {
            wobblePosOffsets.Add(Vector3.zero);
            wobblePosVelocities.Add(Vector3.zero);
            wobbleRotations.Add(Quaternion.identity);
            wobbleRotVelocities.Add(Vector3.zero);
        }

        while (wobblePosOffsets.Count > targetCount)
        {
            int lastIndex = wobblePosOffsets.Count - 1;
            wobblePosOffsets.RemoveAt(lastIndex);
            wobblePosVelocities.RemoveAt(lastIndex);
            wobbleRotations.RemoveAt(lastIndex);
            wobbleRotVelocities.RemoveAt(lastIndex);
        }
    }

    public void UpdateWobblePhysics()
    {
        CalculateInputImpulse();
        ApplyDamping();
    }

    public void GetWobbleCorrection(int index, out Vector3 positionOffset, out Quaternion rotationOffset)
    {
        if (index < wobblePosOffsets.Count)
        {
            positionOffset = wobblePosOffsets[index];
            rotationOffset = wobbleRotations[index];
        }
        else
        {
            positionOffset = Vector3.zero;
            rotationOffset = Quaternion.identity;
        }
    }

    private void CalculateInputImpulse()
    {
        if (movementService == null || Time.deltaTime <= 0) return;

        Vector3 currentPlayerVelocity = movementService.CurrentVelocity;
        Vector3 acceleration = (currentPlayerVelocity - lastPlayerVelocity) / Time.deltaTime;
        lastPlayerVelocity = currentPlayerVelocity;

        Vector3 impulse = new Vector3(-acceleration.z, 0, acceleration.x) * Time.deltaTime;

        for (int i = 1; i < wobblePosOffsets.Count; i++)
        {
            float propagation = 1f + (i * propagationFactor);
            wobblePosVelocities[i] += impulse * (positionIntensity * propagation);
            wobbleRotVelocities[i] += impulse * (rotationIntensity * propagation);
        }
    }

    private void ApplyDamping()
    {
        for (int i = 0; i < wobblePosOffsets.Count; i++)
        {
            Vector3 posVel = wobblePosVelocities[i];
            wobblePosOffsets[i] = Vector3.SmoothDamp(wobblePosOffsets[i], Vector3.zero, ref posVel, wobbleDamping);
            wobblePosVelocities[i] = posVel;

            Vector3 rotVel = wobbleRotVelocities[i];
            Quaternion currentWobble = wobbleRotations[i];
            Vector3 currentEulers = currentWobble.eulerAngles;

            currentEulers.x = Mathf.SmoothDampAngle(currentEulers.x, 0, ref rotVel.x, wobbleDamping);
            currentEulers.y = Mathf.SmoothDampAngle(currentEulers.y, 0, ref rotVel.y, wobbleDamping);
            currentEulers.z = Mathf.SmoothDampAngle(currentEulers.z, 0, ref rotVel.z, wobbleDamping);

            wobbleRotations[i] = Quaternion.Euler(currentEulers);
            wobbleRotVelocities[i] = rotVel;
        }
    }
}