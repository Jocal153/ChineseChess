using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BoardCameraController : MonoBehaviour
{
    [Header("相机设置")]
    [Tooltip("边界填充（在棋盘周围留出的空间）")]
    public float padding = 1.0f;

    [Tooltip("动画过渡时间")]
    public float transitionDuration = 1.0f;

    [Tooltip("是否在开始时自动调整")]
    public bool autoAdjustOnStart = true;

    private Camera boardCamera;
    private BoardGrid targetGrid;
    private ChessBoardVisual targetVisual;

    private void Start()
    {
        boardCamera = GetComponent<Camera>();
        if (boardCamera == null)
        {
            boardCamera = Camera.main;
        }

        if (autoAdjustOnStart)
        {
            // 延迟一帧执行，确保其他组件已初始化
            Invoke(nameof(AutoAdjustCamera), 0.1f);
        }
    }

    [ContextMenu("自动调整相机")]
    public void AutoAdjustCamera()
    {
        // 查找棋盘网格和视觉组件
        if (targetGrid == null)
            targetGrid = FindObjectOfType<BoardGrid>();

        if (targetVisual == null)
            targetVisual = FindObjectOfType<ChessBoardVisual>();

        if (targetGrid != null)
        {
            AdjustCameraToGrid();
        }
        else if (targetVisual != null)
        {
            AdjustCameraToVisual();
        }
        else
        {
            Debug.LogWarning("未找到棋盘网格或视觉组件，无法调整相机");
        }
    }

    private void AdjustCameraToGrid()
    {
        Vector2 gridSize = targetGrid.GetGridSize();
        Vector2 gridCenter = targetGrid.GetGridCenter();

        AdjustCamera(gridSize, gridCenter);
        Debug.Log($"相机已调整到逻辑网格: 中心 {gridCenter}, 尺寸 {gridSize}");
    }

    private void AdjustCameraToVisual()
    {
        Bounds visualBounds = targetVisual.GetVisualBounds();
        Vector2 gridSize = new Vector2(visualBounds.size.x, visualBounds.size.y);
        Vector2 gridCenter = visualBounds.center;

        AdjustCamera(gridSize, gridCenter);
        Debug.Log($"相机已调整到视觉棋盘: 中心 {gridCenter}, 尺寸 {gridSize}");
    }

    private void AdjustCamera(Vector2 contentSize, Vector2 contentCenter)
    {
        if (boardCamera == null) return;

        // 确保是正交相机
        boardCamera.orthographic = true;

        // 计算需要的正交大小
        float aspectRatio = boardCamera.aspect;
        float requiredHeight = (contentSize.y + padding * 2) * 0.5f;
        float requiredWidth = (contentSize.x + padding * 2) * 0.5f / aspectRatio;

        boardCamera.orthographicSize = Mathf.Max(requiredHeight, requiredWidth);

        // 添加水平偏移 - 向左偏移（负值为左，正值为右）
        float horizontalOffset = 1.0f; // 向左偏移1个单位，可以调整这个值

        // 定位相机（带偏移）
        transform.position = new Vector3(contentCenter.x + horizontalOffset, contentCenter.y, -10f);

        Debug.Log($"相机调整完成: 正交大小 {boardCamera.orthographicSize}, 位置 {transform.position}");
    }

    // 手动设置目标网格（用于动态切换）
    public void SetTargetGrid(BoardGrid grid)
    {
        targetGrid = grid;
        if (targetGrid != null)
        {
            AdjustCameraToGrid();
        }
    }

    // 手动设置目标视觉（用于动态切换）
    public void SetTargetVisual(ChessBoardVisual visual)
    {
        targetVisual = visual;
        if (targetVisual != null)
        {
            AdjustCameraToVisual();
        }
    }
}
