// BoardGrid.cs
using UnityEngine;
using System.Collections.Generic;

[System.Serializable]
public class GridConfig
{
    [Header("基础配置")]
    [Tooltip("网格列数（中国象棋为9）")]
    public int columns = 9;

    [Tooltip("网格行数（中国象棋为10）")]
    public int rows = 10;

    [Header("位置配置")]
    [Tooltip("棋盘左下角起始位置（世界坐标）")]
    public Vector2 startPosition = new Vector2(-10f, -4.5f);

    [Tooltip("交叉点之间的间距")]
    public float spacing = 1.0f;

    [Header("边框偏移")]
    [Tooltip("棋盘边框的宽度（从边缘到第一个交叉点的距离）")]
    public float borderOffset = 0.5f;

    [Header("调试设置")]
    [Tooltip("是否在Scene中显示调试网格")]
    public bool showDebugGrid = true;

    [Tooltip("调试网格颜色")]
    public Color debugColor = Color.cyan;
}

public class BoardGrid : MonoBehaviour
{
    [Header("网格配置")]
    public GridConfig config = new GridConfig();

    [Header("视觉参考")]
    [Tooltip("可选的棋盘视觉参考，用于自动对齐")]
    public ChessBoardVisual boardVisual;

    // 存储所有交叉点的世界坐标
    private Vector2[,] gridPoints;

    // 网格变化事件
    public System.Action OnGridInitialized;

    void Start()
    {
        // 确保在游戏开始时初始化网格
        InitializeGrid();
    }

    public void InitializeGrid()
    {
        // 如果提供了棋盘视觉参考，尝试自动对齐
        if (boardVisual != null)
        {
            AutoAlignWithVisual();
        }

        CalculateGridPoints();
        Debug.Log($"逻辑网格初始化: {config.columns}x{config.rows} 网格，边框偏移: {config.borderOffset}");

        OnGridInitialized?.Invoke();
    }

    private void AutoAlignWithVisual()
    {
        Bounds visualBounds = boardVisual.GetVisualBounds();

        // 计算逻辑网格应有的尺寸（考虑边框偏移）
        float logicalWidth = (config.columns - 1) * config.spacing;
        float logicalHeight = (config.rows - 1) * config.spacing;

        // 自动调整起始位置，使逻辑网格在视觉棋盘内考虑边框
        config.startPosition = new Vector2(
            visualBounds.min.x + config.borderOffset,
            visualBounds.min.y + config.borderOffset
        );

        Debug.Log($"自动对齐: 逻辑网格起始位置调整为 {config.startPosition}");
        Debug.Log($"视觉边界: min={visualBounds.min}, max={visualBounds.max}, size={visualBounds.size}");
    }

    private void CalculateGridPoints()
    {
        gridPoints = new Vector2[config.columns, config.rows];

        for (int x = 0; x < config.columns; x++)
        {
            for (int y = 0; y < config.rows; y++)
            {
                gridPoints[x, y] = config.startPosition +
                    new Vector2(x * config.spacing, y * config.spacing);
            }
        }
    }

    #region 公共API

    public bool WorldToGridPosition(Vector2 worldPos, out int gridX, out int gridY)
    {
        gridX = Mathf.RoundToInt((worldPos.x - config.startPosition.x) / config.spacing);
        gridY = Mathf.RoundToInt((worldPos.y - config.startPosition.y) / config.spacing);

        return IsValidGridPosition(gridX, gridY);
    }

    public Vector2 GridToWorldPosition(int gridX, int gridY)
    {
        if (IsValidGridPosition(gridX, gridY))
            return gridPoints[gridX, gridY];

        Debug.LogWarning($"无效的网格坐标: ({gridX}, {gridY})");
        return Vector2.zero;
    }

    public bool IsValidGridPosition(int x, int y)
    {
        return x >= 0 && x < config.columns && y >= 0 && y < config.rows;
    }

    public bool IsGeneralValidGridPosition(PieceCamp pieceCamp,int x,int y)
    {
        if(pieceCamp==PieceCamp.Red)
        {
            return x >= 3 && x <= 5 && y >= 0 && y <= 2;
        }
        else
        {
            return x >= 3 && x <= 5 && y >= 7 && y < config.rows;
        }
            
    }

    public Vector2 GetGridCenter()
    {
        return config.startPosition + new Vector2(
            (config.columns - 1) * config.spacing * 0.5f,
            (config.rows - 1) * config.spacing * 0.5f
        );
    }

    public Vector2 GetGridSize()
    {
        return new Vector2(
            (config.columns - 1) * config.spacing,
            (config.rows - 1) * config.spacing
        );
    }

    // 获取包含边框的完整尺寸
    public Vector2 GetTotalSizeWithBorder()
    {
        return new Vector2(
            (config.columns - 1) * config.spacing + 2 * config.borderOffset,
            (config.rows - 1) * config.spacing + 2 * config.borderOffset
        );
    }

    #endregion

    #region 调试可视化

    private void OnDrawGizmos()
    {
        if (!config.showDebugGrid) return;

        // 确保在编辑模式下也能看到网格
        if (gridPoints == null || Application.isPlaying == false)
        {
            CalculateGridPoints();
        }

        Gizmos.color = config.debugColor;

        // 绘制交叉点
        for (int x = 0; x < config.columns; x++)
        {
            for (int y = 0; y < config.rows; y++)
            {
                Gizmos.DrawWireSphere(gridPoints[x, y], 0.05f);
            }
        }

        // 绘制水平网格线
        for (int y = 0; y < config.rows; y++)
        {
            Vector2 startPoint = new Vector2(config.startPosition.x, config.startPosition.y + y * config.spacing);
            Vector2 endPoint = new Vector2(config.startPosition.x + (config.columns - 1) * config.spacing,
                                         config.startPosition.y + y * config.spacing);
            Gizmos.DrawLine(startPoint, endPoint);
        }

        // 绘制垂直网格线
        for (int x = 0; x < config.columns; x++)
        {
            Vector2 startPoint = new Vector2(config.startPosition.x + x * config.spacing, config.startPosition.y);
            Vector2 endPoint = new Vector2(config.startPosition.x + x * config.spacing,
                                         config.startPosition.y + (config.rows - 1) * config.spacing);
            Gizmos.DrawLine(startPoint, endPoint);
        }

        // 绘制坐标标签
#if UNITY_EDITOR
        for (int x = 0; x < config.columns; x++)
        {
            for (int y = 0; y < config.rows; y++)
            {
                UnityEditor.Handles.Label(
                    gridPoints[x, y] + Vector2.up * 0.15f,
                    $"({x},{y})",
                    new GUIStyle()
                    {
                        normal = new GUIStyleState() { textColor = config.debugColor },
                        fontSize = 8
                    }
                );
            }
        }
#endif

        // 绘制网格边界（黄色）
        Gizmos.color = Color.yellow;
        Vector2 gridSize = GetGridSize();
        Vector2 gridCenter = GetGridCenter();
        Gizmos.DrawWireCube(gridCenter, gridSize);

        // 绘制包含边框的边界（红色）
        if (config.borderOffset > 0)
        {
            Gizmos.color = Color.red;
            Vector2 totalSize = GetTotalSizeWithBorder();
            Vector2 totalCenter = GetGridCenter(); // 中心点不变
            Gizmos.DrawWireCube(totalCenter, totalSize);

            // 绘制边框偏移提示
            Gizmos.color = Color.white;
            Vector2 borderStart = config.startPosition - new Vector2(config.borderOffset, config.borderOffset);
            Gizmos.DrawWireSphere(borderStart, 0.08f);
#if UNITY_EDITOR
            UnityEditor.Handles.Label(borderStart + Vector2.up * 0.2f, $"边框起点\n偏移: {config.borderOffset}");
#endif
        }
    }

    #endregion
}