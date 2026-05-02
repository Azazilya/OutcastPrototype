using UnityEngine;

public enum JobType
{
    None,
    Lumberjack
}

public class NPCWorker : MonoBehaviour
{
    [Header("Job")]
    public JobType job = JobType.Lumberjack;

    [Header("Movement")]
    public float speed = 2f;

    [Header("Work Settings")]
    public float workInterval = 2f; // detik per kerja
    public int resourcePerWork = 1; // hasil per kerja

    private float workTimer;
    private Transform target;

    void Update()
    {
        if (job == JobType.Lumberjack)
        {
            DoLumberjack();
        }
    }

    void DoLumberjack()
    {
        if (target == null)
        {
            FindNewTarget();
            return;
        }

        MoveToTarget();

        if (Vector2.Distance(transform.position, target.position) < 1f)
        {
            Work();
        }
    }

    void FindNewTarget()
    {
        GameObject[] trees = GameObject.FindGameObjectsWithTag("Resource");

        if (trees.Length > 0)
        {
            target = trees[Random.Range(0, trees.Length)].transform;
        }
    }

    void MoveToTarget()
    {
        transform.position = Vector2.MoveTowards(
            transform.position,
            target.position,
            speed * Time.deltaTime
        );
    }

    void Work()
    {
        workTimer += Time.deltaTime;

        if (workTimer >= workInterval)
        {
            ResourceNode node = target.GetComponent<ResourceNode>();

            if (node != null)
            {
                VillageStorage.Instance.AddResource(ResourceType.Wood, resourcePerWork);
                node.Harvest(resourcePerWork);
            }

            workTimer = 0f;

            // cari target baru setelah kerja
            target = null;
        }
    }
}