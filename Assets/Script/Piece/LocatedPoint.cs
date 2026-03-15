using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class LocatedPoint : MonoBehaviour
{
    private SpriteRenderer spriteRenderer;
    private Color originalColor;
    private Sprite sprite;

    public Vector2Int gridPosition;

    // 新增：来源棋子的网络ID
    public int sourcePieceId = -1;

    // 新增：网络组件引用
    private NetworkPlayerManager localPlayer;
    private LocatedPointManager pointManager;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        sprite = spriteRenderer.sprite;
        originalColor = spriteRenderer.color;

        // 查找本地玩家
        FindLocalPlayer();

        // 获取LocatedPointManager
        if (Location.Instance != null)
        {
            pointManager = Location.Instance.GetComponent<LocatedPointManager>();
        }
    }

    private void FindLocalPlayer()
    {
        foreach (var player in FindObjectsOfType<NetworkPlayerManager>())
        {
            if (player.isLocalPlayer)
            {
                localPlayer = player;
                break;
            }
        }
    }

    private void OnMouseEnter()
    {
        // 显示当前选中的棋子图标作为预览
        if (Location.Instance != null && Location.Instance.currentPiece != null)
        {
            GamePieceUI pieceUI = Location.Instance.currentPiece.GetComponent<GamePieceUI>();
            if (pieceUI != null && pieceUI.pieceData != null && pieceUI.pieceData.icon != null)
            {
                spriteRenderer.sprite = pieceUI.pieceData.icon;
            }
            else
            {
                // 如果无法获取图标，使用Image组件
                Image pieceImage = Location.Instance.currentPiece.GetComponent<Image>();
                if (pieceImage != null && pieceImage.sprite != null)
                {
                    spriteRenderer.sprite = pieceImage.sprite;
                }
            }
        }

        // 设置透明度
        Color newColor = new Color(originalColor.r, originalColor.g, originalColor.b, 0.3f);
        spriteRenderer.color = newColor;
    }

    private void OnMouseExit()
    {
        spriteRenderer.sprite = sprite;
        spriteRenderer.color = originalColor;
    }

    private void OnMouseDown()
    {
        // 修改点1：查找本地玩家
        if (localPlayer == null)
        {
            FindLocalPlayer();
            if (localPlayer == null)
            {
                Debug.LogError("找不到本地玩家");
                return;
            }
        }

        // 修改点2：检查是否是自己的回合
        if (!localPlayer.isMyTurn)
        {
            Debug.Log("不是你的回合，不能放置棋子");
            return;
        }

        // 修改点3：获取要放置的棋子ID
        int pieceId = -1;

        // 优先使用sourcePieceId（从路标直接设置的）
        if (sourcePieceId != -1)
        {
            pieceId = sourcePieceId;
        }
        // 其次从LocatedPointManager获取
        else if (pointManager != null && pointManager.currentPieceId != -1)
        {
            pieceId = pointManager.currentPieceId;
        }
        // 最后从currentPiece获取
        else if (Location.Instance != null && Location.Instance.currentPiece != null)
        {
            NetworkHandPiece handPiece = Location.Instance.currentPiece.GetComponent<NetworkHandPiece>();
            if (handPiece != null)
            {
                pieceId = handPiece.pieceId;
            }
        }

        if (pieceId == -1)
        {
            Debug.LogError("无法获取要放置的棋子ID");
            return;
        }

        // 修改点4：检查棋子是否属于当前玩家（可选，服务器会验证）
        if (Location.Instance != null && Location.Instance.currentPiece != null)
        {
            GamePieceUI pieceUI = Location.Instance.currentPiece.GetComponent<GamePieceUI>();
            if (pieceUI != null && pieceUI.pieceData.pieceCamp != localPlayer.playerCamp)
            {
                Debug.Log("不能放置对方的棋子");
                return;
            }
        }

        // 修改点5：发送放置命令
        localPlayer.CmdPlacePiece(pieceId, gridPosition);

        // 修改点6：清除当前选中的棋子（由NetworkPlayerManager的DeselectPiece处理）
        // 不需要手动销毁，因为服务器成功后会同步状态，手牌UI会被移除

        // 修改点7：清除所有定位点（由NetworkPlayerManager处理）
        // 不需要手动清除
    }
}