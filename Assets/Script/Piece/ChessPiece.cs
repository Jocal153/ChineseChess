using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ChessPiece : MonoBehaviour
{
    [Header("棋子数据")]
    [SerializeField] private ChessPieceData _data;

    [Header("所属阵营")]
    public PieceCamp MyCamp;

    [Header("当前位置")]
    [SerializeField] private Vector2Int _gridPosition;

    [Header("路标预制体")]
    [SerializeField] private GameObject directPointPrefab;

    private BoardGrid boardGrid;
    private PieceManager pieceManager;

    public ChessPieceData MyData => _data;
    public Vector2Int MyGridPosition => _gridPosition;

    PieceType myType => _data.pieceType;
    private IMovementRule movementRule;

    private SpriteRenderer spriteRenderer;
    private Animator animator;
    private Color originalColor;

    // 新增：引用网络组件
    private NetworkPiece networkPiece;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        originalColor = spriteRenderer.color;
        animator = GetComponent<Animator>();

        // 获取网络组件
        networkPiece = GetComponent<NetworkPiece>();
    }

    private void Start()
    {
        boardGrid = FindObjectOfType<BoardGrid>();
        pieceManager = PieceManager.Instance;
    }

    public void Initialize(ChessPieceData data)
    {
        _data = data;

        if (spriteRenderer != null && data.icon != null)
        {
            spriteRenderer.sprite = data.icon;
        }
    }

    public void SetGridPosition(Vector2Int gridPosition)
    {
        _gridPosition = gridPosition;
    }

    private void OnMouseEnter()
    {
        Color color = Color.white;
        spriteRenderer.color = color;
    }

    private void OnMouseExit()
    {
        spriteRenderer.color = originalColor;
    }

    private void OnMouseDown()
    {
        // 修改点1：不再使用 PlayerRegister 和 TurnManager，而是通过网络组件判断
        if (Input.GetMouseButton(0))
        {
            // 获取本地玩家
            NetworkPlayerManager localPlayer = GetLocalPlayer();
            if (localPlayer == null) return;

            // 修改点2：判断是否是自己的回合，以及是否是自己的棋子
            if (!localPlayer.isMyTurn)
            {
                Debug.Log("不是你的回合");
                return;
            }

            if (MyCamp != localPlayer.playerCamp)
            {
                Debug.Log("不能移动对方的棋子");
                return;
            }

            // 修改点3：清除路标（这部分可以保留）
            ClearAllPoints();

            // 修改点4：获取移动规则并显示可移动位置（这部分保留，只是显示）
            movementRule = pieceManager.pieceMovementRules[myType];
            List<Vector2Int> possibleMoves = movementRule.GetPossibleMoves(this, _gridPosition, boardGrid, pieceManager);

            foreach (Vector2Int move in possibleMoves)
            {
                Vector2 worldPos = boardGrid.GridToWorldPosition(move.x, move.y);
                GameObject directPoint = Instantiate(directPointPrefab,
                    new Vector3(worldPos.x, worldPos.y, -0.7f),
                    Quaternion.identity);

                // 修改点5：设置父对象为棋盘，而不是棋子
                directPoint.transform.SetParent(boardGrid.transform);

                DirectPoints dp = directPoint.GetComponent<DirectPoints>();
                dp.gridPosition = move;

                // 修改点6：存储选中棋子的信息到路标，方便点击时使用
                dp.sourcePieceId = networkPiece != null ? networkPiece.pieceId : -1;

                DirectPointManager.Instance.directPoints.Add(directPoint);
            }
        }
    }

    // 修改点7：新增方法 - 获取本地玩家
    private NetworkPlayerManager GetLocalPlayer()
    {
        foreach (var player in FindObjectsOfType<NetworkPlayerManager>())
        {
            if (player.isLocalPlayer)
                return player;
        }
        return null;
    }

    // 修改点8：新增方法 - 清除所有路标
    private void ClearAllPoints()
    {
        if (DirectPointManager.Instance != null)
        {
            foreach (var point in DirectPointManager.Instance.directPoints)
            {
                if (point != null) Destroy(point);
            }
            DirectPointManager.Instance.directPoints.Clear();
        }

        if (Location.Instance != null)
        {
            foreach (var point in Location.Instance.locatedPoints)
            {
                if (point != null) Destroy(point);
            }
            Location.Instance.locatedPoints.Clear();
        }
    }

    // 修改点9：OnDestroy 中不直接处理胜负，由服务器判断
    private void OnDestroy()
    {
        // 移除胜负判断，由服务器处理
        // 如果需要在客户端播放动画等，可以保留视觉效果
    }

    // 移动棋子（只由服务器或RPC调用）
    public void MoveToPosition(Vector2Int targetPosition)
    {
        _gridPosition = targetPosition;
        // 这里可以添加移动动画
    }

    // 被吃时调用（只由服务器或RPC调用）
    public void OnCaptured()
    {
        if (animator != null)
        {
            animator.SetTrigger("Captured");
        }
    }

    // 升变时调用（只由服务器或RPC调用）
    public void OnPromoted(ChessPieceData newData)
    {
        _data = newData;

        if (spriteRenderer != null && newData.icon != null)
        {
            spriteRenderer.sprite = newData.icon;
        }
    }
}