using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class GamePieceUI : MonoBehaviour, IPointerClickHandler, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField]
    private GameObject locatedPointPrefab;

    public ChessPieceData pieceData;

    [SerializeField]
    private GameObject piecePrefab;

    [SerializeField]
    private GameObject upArrowPrefab;

    [SerializeField]
    private GameObject downArrowPrefab;

    [Header("棋盘引用")]
    [SerializeField]
    private BoardGrid boardGrid;

    [Header("生成位置")]
    [Tooltip("在棋盘网格上的X坐标（0-8）")]
    [SerializeField]
    private int spawnGridX = 0;

    [Tooltip("在棋盘网格上的Y坐标（0-9）")]
    [SerializeField]
    private int spawnGridY = 0;

    [Tooltip("简单的Z轴偏移，防止棋子与棋盘重叠")]
    [SerializeField]
    private float zOffset = -0.5f;

    private Image image;
    private Color originalColor;

    // 网络组件引用
    private NetworkHandPiece networkHandPiece;
    private NetworkPlayerManager localPlayer;

    private void Start()
    {
        image = GetComponent<Image>();
        originalColor = image.color;

        // 获取网络组件
        networkHandPiece = GetComponent<NetworkHandPiece>();

        // 查找本地玩家
        FindLocalPlayer();

        // 如果未指定boardGrid，尝试自动查找
        if (boardGrid == null)
        {
            boardGrid = FindObjectOfType<BoardGrid>();
            if (boardGrid == null)
            {
                Debug.LogError("未找到BoardGrid组件！");
            }
        }
        InitPieceUI();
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

    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.button == PointerEventData.InputButton.Left)
        {
            // 检查是否是自己的回合
            if (localPlayer == null)
            {
                FindLocalPlayer();
                if (localPlayer == null) return;
            }

            if (!localPlayer.isMyTurn)
            {
                Debug.Log("不是你的回合，不能放置棋子");
                return;
            }

            // 检查棋子是否属于当前玩家
            if (pieceData.pieceCamp != localPlayer.playerCamp)
            {
                Debug.Log("不能选择对方的棋子");
                return;
            }

            // 获取网络ID
            int pieceId = -1;
            if (networkHandPiece != null)
            {
                pieceId = networkHandPiece.pieceId;
            }
            else
            {
                Debug.LogError("GamePieceUI缺少NetworkHandPiece组件");
                return;
            }

            // 清除之前的路标和定位点
            ClearAllPoints();

            // 显示可放置位置
            ShowAllPosition();

            // 设置当前选中的棋子（用于定位点）
            Location.Instance.currentPiece = this.gameObject;

            // 存储pieceId以便定位点使用
            if (Location.Instance != null)
            {
                var locatedPointManager = Location.Instance.GetComponent<LocatedPointManager>();
                if (locatedPointManager == null)
                    locatedPointManager = Location.Instance.gameObject.AddComponent<LocatedPointManager>();

                locatedPointManager.currentPieceId = pieceId;
                locatedPointManager.currentPieceData = pieceData;
            }
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        image.color = Color.white;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        image.color = originalColor;
    }

    public void InitPieceUI()
    {
        if (image != null && pieceData != null && pieceData.icon != null)
        {
            image.sprite = pieceData.icon;
        }
    }

    public void ShowAllPosition()
    {
        // 清除之前的路标
        foreach (GameObject point in DirectPointManager.Instance.directPoints)
        {
            Destroy(point);
        }
        foreach (GameObject point in Location.Instance.locatedPoints)
        {
            Destroy(point);
        }

        // 使用localPlayer判断阵营
        if (localPlayer == null)
            FindLocalPlayer();

        if (localPlayer != null && localPlayer.playerCamp == PieceCamp.Red)
        {
            ShowRedPlacementPositions();
        }
        else if (localPlayer != null && localPlayer.playerCamp == PieceCamp.Black)
        {
            ShowBlackPlacementPositions();
        }
    }

    private void ShowRedPlacementPositions()
    {
        Vector2Int pos;
        int i = 4; // 红方默认放置行数

        // 根据棋子类型调整可放置范围
        if (pieceData.pieceType == PieceType.Soldier)
        {
            i = i + 2; // 兵可以放到更远
        }
        else if (pieceData.pieceType == PieceType.Horse)
        {
            i++; // 马的范围稍大
        }

        for (int x = 0; x < 9; x++)
        {
            for (int y = 0; y < i; y++)
            {
                pos = new Vector2Int(x, y);

                // 检查位置是否已有棋子
                if (PieceManager.Instance.IsPositionOccupied(pos))
                {
                    continue;
                }

                // 将网格坐标转换为世界坐标
                Vector2 worldPos = boardGrid.GridToWorldPosition(x, y);

                // 创建定位点
                GameObject locatedPoint = Instantiate(
                    locatedPointPrefab,
                    new Vector3(worldPos.x, worldPos.y, -0.7f),
                    Quaternion.identity,
                    boardGrid.transform);

                LocatedPoint lp = locatedPoint.GetComponent<LocatedPoint>();
                lp.gridPosition = pos;

                // 存储当前选中的pieceId到定位点
                if (networkHandPiece != null)
                {
                    lp.sourcePieceId = networkHandPiece.pieceId;
                }

                Location.Instance.locatedPoints.Add(locatedPoint);
            }
        }

        // 添加上下箭头指示（UI辅助）
        Vector2 worldPos2 = boardGrid.GridToWorldPosition(0, i - 1);
        Location.Instance.locatedPoints.Add(Instantiate(upArrowPrefab,
            new Vector3(worldPos2.x - 0.7f, worldPos2.y, -0.7f),
            Quaternion.identity,
            boardGrid.transform));

        worldPos2 = boardGrid.GridToWorldPosition(0, 0);
        Location.Instance.locatedPoints.Add(Instantiate(downArrowPrefab,
            new Vector3(worldPos2.x - 0.7f, worldPos2.y, -0.7f),
            Quaternion.identity,
            boardGrid.transform));
    }

    private void ShowBlackPlacementPositions()
    {
        Vector2Int pos;
        int i = 6; // 黑方默认放置起始行

        if (pieceData.pieceType == PieceType.Soldier)
        {
            i = i - 2; // 兵的范围
        }
        else if (pieceData.pieceType == PieceType.Horse)
        {
            i--; // 马的范围
        }

        for (int x = 0; x < 9; x++)
        {
            for (int y = 9; y >= i; y--)
            {
                pos = new Vector2Int(x, y);

                if (PieceManager.Instance.IsPositionOccupied(pos))
                {
                    continue;
                }

                Vector2 worldPos = boardGrid.GridToWorldPosition(x, y);

                GameObject locatedPoint = Instantiate(
                    locatedPointPrefab,
                    new Vector3(worldPos.x, worldPos.y, -0.7f),
                    Quaternion.identity,
                    boardGrid.transform);

                LocatedPoint lp = locatedPoint.GetComponent<LocatedPoint>();
                lp.gridPosition = pos;

                if (networkHandPiece != null)
                {
                    lp.sourcePieceId = networkHandPiece.pieceId;
                }

                Location.Instance.locatedPoints.Add(locatedPoint);
            }
        }
    }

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
}

// 新增：辅助类，用于在Location中存储当前选中的棋子信息
public class LocatedPointManager : MonoBehaviour
{
    public int currentPieceId = -1;
    public ChessPieceData currentPieceData;
}