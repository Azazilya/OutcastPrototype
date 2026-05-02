using UnityEngine;

public class BuildSystem : MonoBehaviour
{
    [Header("Setup")]
    public GameObject campfirePrefab;
    public int woodCost = 5;

    [Header("Ghost")]
    public Color validColor = new Color(0f, 1f, 0f, 0.5f);
    public Color invalidColor = new Color(1f, 0f, 0f, 0.5f);

    private GameObject ghost;
    private bool isPlacing = false;

    void Update()
    {
        HandleInput();

        if (isPlacing)
        {
            UpdateGhost();
        }
    }

    void HandleInput()
    {
        // Enter build mode
        if (Input.GetKeyDown(KeyCode.B))
        {
            StartPlacing();
        }

        // Cancel
        if (Input.GetKeyDown(KeyCode.Escape) || Input.GetMouseButtonDown(1))
        {
            CancelPlacing();
        }

        // Confirm placement
        if (isPlacing && Input.GetMouseButtonDown(0))
        {
            TryPlace();
        }
    }

    void StartPlacing()
    {
        if (campfirePrefab == null) return;

        if (ghost != null) Destroy(ghost);

        ghost = Instantiate(campfirePrefab);
        SetGhostMaterial(ghost, validColor);

        isPlacing = true;
    }

    void CancelPlacing()
    {
        if (ghost != null)
        {
            Destroy(ghost);
        }

        isPlacing = false;
    }

    void UpdateGhost()
    {
        Vector2 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        ghost.transform.position = SnapToGrid(mousePos);

        bool canBuild = VillageStorage.Instance.wood >= woodCost;

        SetGhostMaterial(ghost, canBuild ? validColor : invalidColor);
    }

    void TryPlace()
    {
        if (VillageStorage.Instance.UseWood(woodCost))
        {
            Instantiate(campfirePrefab, ghost.transform.position, Quaternion.identity);
            Debug.Log("Built Campfire!");
        }
        else
        {
            Debug.Log("Not enough wood!");
        }
    }

    Vector2 SnapToGrid(Vector2 pos)
    {
        float gridSize = 1f;
        float x = Mathf.Round(pos.x / gridSize) * gridSize;
        float y = Mathf.Round(pos.y / gridSize) * gridSize;
        return new Vector2(x, y);
    }

    void SetGhostMaterial(GameObject obj, Color color)
    {
        SpriteRenderer sr = obj.GetComponent<SpriteRenderer>();

        if (sr != null)
        {
            sr.color = color;
        }
    }
}