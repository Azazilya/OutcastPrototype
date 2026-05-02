using UnityEngine;

public enum ResourceType
{
    Wood,
    Food,
    Stone
}

public class ResourceNode : MonoBehaviour
{
    public ResourceType resourceType = ResourceType.Wood;
    public int amount = 5;

    public void Harvest(int value)
    {
        amount -= value;

        if (amount <= 0)
        {
            Destroy(gameObject);
        }
    }
}