using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using DG.Tweening;

public class GrassSellService : MonoBehaviour
{
    [SerializeField] private MoneyService moneyService;
    [SerializeField] private List<GameObject> npcPrefabs;
    [Space]
    [SerializeField] private Transform spawnPoint;
    [SerializeField] private Transform queuePoint;
    [SerializeField] private Transform turnPoint;
    [SerializeField] private Transform exitPoint;
    [Space]
    [SerializeField] private int sellAmount = 100;
    [SerializeField] private int pricePerSale = 100;
    [SerializeField] private float sellInterval = 0.5f;
    [SerializeField] private float itemFlyDuration = 0.5f;
    [SerializeField] private float itemTransferScale = 1.0f;
    [Space]
    [SerializeField] private float npcSpeed = 3f;
    [SerializeField] private float npcSpacing = 1.5f;
    [SerializeField] private int queueCapacity = 3;

    private List<NpcItemReceiver> queue = new List<NpcItemReceiver>();
    private PlayerInventoryService currentInventory;
    private float nextSellTime;
    private bool isTransactionProcessing;

    private void Start()
    {
        InitializeQueue();
    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.TryGetComponent(out PlayerInventoryService inv)) currentInventory = inv;
    }

    private void OnTriggerExit(Collider other)
    {
        if(other.TryGetComponent(out PlayerInventoryService inv) && currentInventory == inv) currentInventory = null;
    }

    private void Update()
    {
        if (currentInventory != null && Time.time >= nextSellTime && !isTransactionProcessing)
        {
            ProcessTransaction();
        }
    }

    private async void InitializeQueue()
    {
        for (int i = 0; i < queueCapacity; i++)
        {
            await SpawnAndAlignNpc(i);
        }
    }

    private async Task SpawnAndAlignNpc(int index)
    {
        GameObject prefab = npcPrefabs[Random.Range(0, npcPrefabs.Count)];
        GameObject npcObj = Instantiate(prefab, spawnPoint.position, spawnPoint.rotation, transform);
        NpcItemReceiver npc = npcObj.GetComponent<NpcItemReceiver>();
        
        queue.Add(npc);
        Vector3 targetPos = CalculateQueuePosition(index);
        
        await MoveNpc(npc, targetPos);
        npc.transform.rotation = queuePoint.rotation;
    }

    private async void ProcessTransaction()
    {
        Grass.GrassType? typeToSell = null;

        if (currentInventory.GreenGrassAmount >= sellAmount)
        {
            typeToSell = Grass.GrassType.GreenGrass;
        }
        else if (currentInventory.BlueGrassAmount >= sellAmount)
        {
            typeToSell = Grass.GrassType.BlueGrass;
        }

        if (typeToSell.HasValue)
        {
            isTransactionProcessing = true;
            
            InventoryViewService view = currentInventory.GetView(typeToSell.Value);
            GameObject visualBlock = view.GetVisualBlockForSale();

            if (visualBlock != null)
            {
                currentInventory.RemoveGrass(typeToSell.Value, sellAmount);
                moneyService.AddMoney(typeToSell.Value, pricePerSale);
                
                NpcItemReceiver customer = queue[0];
                await customer.CatchItem(visualBlock, itemFlyDuration, itemTransferScale);
                
                CycleQueue(customer);
                nextSellTime = Time.time + sellInterval;
            }
            
            isTransactionProcessing = false;
        }
    }

    private async void CycleQueue(NpcItemReceiver servedNpc)
    {
        queue.RemoveAt(0);

        _ = HandleCustomerExit(servedNpc);
        
        List<Task> moveTasks = new List<Task>();
        for (int i = 0; i < queue.Count; i++)
        {
            moveTasks.Add(MoveNpc(queue[i], CalculateQueuePosition(i)));
        }

        await Task.WhenAll(moveTasks);
        await SpawnAndAlignNpc(queue.Count);
    }

    private async Task HandleCustomerExit(NpcItemReceiver npc)
    {
        await MoveNpc(npc, turnPoint.position);
        await MoveNpc(npc, exitPoint.position);
        
        Destroy(npc.gameObject);
    }

    private Task MoveNpc(NpcItemReceiver npc, Vector3 target)
    {
        if (npc == null) return Task.CompletedTask;

        var tcs = new TaskCompletionSource<bool>();
        npc.SetWalking(true);
        npc.transform.DOLookAt(target, 0.2f, AxisConstraint.Y);
        
        float dist = Vector3.Distance(npc.transform.position, target);
        float duration = dist / npcSpeed;

        npc.transform.DOMove(target, duration).SetEase(Ease.Linear).OnComplete(() =>
        {
            if (npc != null) npc.SetWalking(false);
            tcs.SetResult(true);
        });

        return tcs.Task;
    }

    private Vector3 CalculateQueuePosition(int index)
    {
        return queuePoint.position - (queuePoint.forward * (index * npcSpacing));
    }
}