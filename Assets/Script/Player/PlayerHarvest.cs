using UnityEngine;

public class PlayerHarvest : MonoBehaviour
{
    public float range = 1.5f;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            Harvest();
        }
    }

    void Harvest()
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, range);

        foreach (Collider2D hit in hits)
        {
            if (hit.CompareTag("Resource"))
            {
                ResourceNode node = hit.GetComponent<ResourceNode>();

                if (node != null)
                {
                    VillageStorage.Instance.AddResource(node.resourceType, 1);
                    node.Harvest(1);

                    Debug.Log("Harvested wood!");
                    return;
                }
            }
        }
    }
}