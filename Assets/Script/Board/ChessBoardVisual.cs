using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ChessBoardVisual : MonoBehaviour
{
    [Header("边框设置")]
    [Tooltip("棋盘边框宽度（与BoardGrid中的borderOffset对应）")]
    public float borderWidth = 0.5f;

    [Header("棋盘视觉设置")]
    public Sprite boardSprite;
    public Material boardMaterial;

    [Header("尺寸调整")]
    [Tooltip("是否自动调整尺寸以匹配逻辑网格")]
    public bool autoSizeToGrid = true;

    [Tooltip("手动设置的棋盘宽度")]
    public float manualBoardWidth = 9f;

    [Tooltip("手动设置的棋盘高度")]
    public float manualBoardHeight = 10f;


    private SpriteRenderer spriteRenderer;
    private Bounds visualBounds;


    public void InitializeVisual(float logicalWidth,float logicalHeight)
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        if(spriteRenderer == null)
        {
            spriteRenderer = gameObject.AddComponent<SpriteRenderer>();
        }

        if(boardSprite != null)
        {
            spriteRenderer.sprite = boardSprite;
        }

        if(boardMaterial != null)
        {
            spriteRenderer.material = boardMaterial;
        }

        if(autoSizeToGrid)
        {
            // 计算包含边框的总尺寸
            float totalWidth = logicalWidth + 2 * borderWidth;
            float totalHeight = logicalHeight + 2 * borderWidth;
            AdjustSizeToGrid(totalWidth, totalHeight);
        }
        else
        {
            SetManualSize();
        }

        spriteRenderer.sortingLayerName = "Board";
        spriteRenderer.sortingOrder = 0;
        Debug.Log("棋盘初始化完成");

    }

    //棋盘图片自适应网格
    public void AdjustSizeToGrid(float logicalWidth, float logicalHeight)
    {
        if(boardSprite == null)
        {
            Debug.LogWarning("棋盘Sprite未设置，无法自动调整尺寸");
            return;
        }

        Vector2 spriteSize = boardSprite.bounds.size;

        float scaleX = logicalWidth / spriteSize.x;
        float scaleY = logicalHeight / spriteSize.y;

        transform.localScale = new Vector3(scaleX, scaleY, 1f);

        Debug.Log($"棋盘视觉尺寸调整: 原始({spriteSize.x:F2}, {spriteSize.y:F2}) -> 目标({logicalWidth:F2}, {logicalHeight:F2}) -> 缩放({scaleX:F2}, {scaleY:F2})");
    }

    
    private void SetManualSize()
    {
        if(boardSprite == null)
        {
            return;
        }

        Vector2 spriteSize = boardSprite.bounds.size;
        float scaleX = manualBoardWidth / spriteSize.x;
        float scaleY = manualBoardHeight / spriteSize.y;

        transform.localScale = new Vector3(scaleX, scaleY, 1f);
    }

    //获取棋盘边界
    public Bounds GetVisualBounds()
    {
        if (spriteRenderer != null)
        {
            visualBounds = spriteRenderer.bounds;
        }
        else
        {
            visualBounds = new Bounds(transform.position,new Vector3(manualBoardWidth,manualBoardHeight,0));
        }
        return visualBounds;
    }

    //在编辑器中显示调试信息
    private void OnDrawGizmosSelected()
    {
        Bounds bounds = GetVisualBounds();
        Gizmos.color = Color.green;
        Gizmos.DrawWireCube(bounds.center, bounds.size);

        //显示尺寸标签
#if UNITY_EDITOR
        UnityEditor.Handles.Label(bounds.center + Vector3.right* bounds.extents.y, $"棋盘视觉\n尺寸：{bounds.size.x:F1} * {bounds.size.y:F1}");
#endif
    }
}
