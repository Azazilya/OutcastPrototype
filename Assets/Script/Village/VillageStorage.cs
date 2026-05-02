using UnityEngine;

public class VillageStorage : MonoBehaviour
{
    public static VillageStorage Instance;

    public int wood;
    public int food;
    public int stone;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void AddResource(ResourceType type, int amount)
    {
        switch (type)
        {
            case ResourceType.Wood:
                wood += amount;
                Debug.Log("Wood: " + wood);
                break;

            case ResourceType.Food:
                food += amount;
                break;

            case ResourceType.Stone:
                stone += amount;
                break;
        }
    }

    public bool UseWood(int amount)
    {
        if (wood >= amount)
        {
            wood -= amount;
            return true;
        }

        return false;
    }
}