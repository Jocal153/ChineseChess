using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DirectPoints : MonoBehaviour
{
    [SerializeField] Sprite blackPoint;
    [SerializeField] Sprite redPoint;
    private SpriteRenderer spriteRenderer;
    private Color originalColor;
    private Transform piece;

    public Vector2Int gridPosition;

    // 新增：来源棋子的网络ID
    public int sourcePieceId = -1;

    // 新增：网络组件引用
    private NetworkPlayerManager localPlayer;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();

        // 查找本地玩家来决定路标颜色
        FindLocalPlayer();

        if (localPlayer != null)
        {
            spriteRenderer.sprite = localPlayer.playerCamp == PieceCamp.Red ? redPoint : blackPoint;
        }
        else
        {
            // 如果找不到本地玩家，默认使用红色
            spriteRenderer.sprite = redPoint;
        }

        originalColor = spriteRenderer.color;
    }

    private void Start()
    {
        piece = transform.parent;

        // 如果没有设置sourcePieceId，尝试从父物体获取
        if (sourcePieceId == -1 && piece != null)
        {
            NetworkPiece networkPiece = piece.GetComponent<NetworkPiece>();
            if (networkPiece != null)
            {
                sourcePieceId = networkPiece.pieceId;
            }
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
        Color newColor = new Color(originalColor.r, originalColor.g, originalColor.b, 1f);
        spriteRenderer.color = newColor;
    }

    private void OnMouseExit()
    {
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
            Debug.Log("不是你的回合，不能移动棋子");
            return;
        }

        // 修改点3：获取要移动的棋子
        if (piece == null)
        {
            Debug.LogError("找不到父物体（棋子）");
            return;
        }

        // 修改点4：获取棋子的网络组件
        NetworkPiece networkPiece = piece.GetComponent<NetworkPiece>();
        if (networkPiece == null)
        {
            Debug.LogError("棋子缺少NetworkPiece组件");
            return;
        }

        // 修改点5：检查是否是自己的棋子
        ChessPiece chessPiece = piece.GetComponent<ChessPiece>();
        if (chessPiece != null && chessPiece.MyCamp != localPlayer.playerCamp)
        {
            Debug.Log("不能移动对方的棋子");
            return;
        }

        // 修改点6：发送移动命令（使用sourcePieceId或networkPiece.pieceId）
        int movePieceId = sourcePieceId != -1 ? sourcePieceId : networkPiece.pieceId;
        localPlayer.CmdMovePiece(movePieceId, gridPosition);

        // 修改点7：清除所有路标（由NetworkPlayerManager的DeselectPiece处理）
        // 这里不需要手动清除，因为点击后NetworkPlayerManager会处理
    }
}