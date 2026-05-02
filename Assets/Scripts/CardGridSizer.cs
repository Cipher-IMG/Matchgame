using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(GridLayoutGroup))]
public class CardGridSizer : MonoBehaviour
{
    [Header("Grid Dimensions")]
    public int columns = 3;
    public int rows = 4;

    [Header("Card Aspect")]
    [Tooltip("Height = Width * aspect. Example: 1.3 means taller than wide.")]
    public float heightAspect = 1.3f;

    [Header("Limits")]
    public float minCellWidth = 140f;
    public float maxCellWidth = 360f;

    GridLayoutGroup grid;
    RectTransform rect;

    void Awake()
    {
        grid = GetComponent<GridLayoutGroup>();
        rect = GetComponent<RectTransform>();
    }

    void Start() => Resize();
    void OnRectTransformDimensionsChange() => Resize();

    void Resize()
    {
        if (!grid || !rect) return;

        float totalWidth = rect.rect.width;
        float totalHeight = rect.rect.height;

        // Subtract padding
        totalWidth -= (grid.padding.left + grid.padding.right);
        totalHeight -= (grid.padding.top + grid.padding.bottom);

        // Subtract spacing
        totalWidth -= grid.spacing.x * (columns - 1);
        totalHeight -= grid.spacing.y * (rows - 1);

        // Compute candidate sizes
        float cellWidthFromWidth = totalWidth / columns;
        float cellHeightFromHeight = totalHeight / rows;

        // We want consistent aspect (height = width * heightAspect)
        float cellWidthFromHeight = cellHeightFromHeight / heightAspect;

        float finalCellWidth = Mathf.Min(cellWidthFromWidth, cellWidthFromHeight);
        finalCellWidth = Mathf.Clamp(finalCellWidth, minCellWidth, maxCellWidth);

        float finalCellHeight = finalCellWidth * heightAspect;

        grid.cellSize = new Vector2(finalCellWidth, finalCellHeight);
    }
}

