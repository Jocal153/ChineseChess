using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class PieceManager : MonoBehaviour
{
    public static PieceManager Instance { get; private set; }

    // 位置到棋子的映射
    private Dictionary<Vector2Int, ChessPiece> positionToPieceMap = new Dictionary<Vector2Int, ChessPiece>();

    // 活跃棋子列表
    private List<ChessPiece> activePieces = new List<ChessPiece>();

    public ChessPieceData currentPiece;

    // 棋子移动规则字典
    public Dictionary<PieceType, IMovementRule> pieceMovementRules = new Dictionary<PieceType, IMovementRule>()
    {
        {PieceType.General, new GeneralMovementRule() },
        {PieceType.Mandarin, new MandarinMovementRule() },
        {PieceType.Elephant, new ElephantMovementRule() },
        {PieceType.Horse, new HorseMovementRule() },
        {PieceType.Chariot, new ChariotMovementRule() },
        {PieceType.Cannon, new CannonMovementRule() },
        {PieceType.Soldier, new SoldierMovementRule() },
    };

    [SerializeField]
    private BoardGrid boardGrid;

    // 将帅的数据
    [SerializeField]
    ChessPieceData redGeneralData;
    [SerializeField]
    ChessPieceData blackGeneralData;

    Vector2Int redGeneralPos = new Vector2Int(5, 0);
    Vector2Int blackGeneralPos = new Vector2Int(3, 9);

    private void Awake()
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

    private void Start()
    {
        // 修改点1：不在本地自动生成将帅，由服务器控制
        // Invoke("GeneralInit", 0.1f);
    }

    // 修改点2：将这个方法改为 public，但只在服务器或RPC调用时使用
    public void GeneralInit()
    {
        CreateAndPlacePiece(redGeneralData, redGeneralPos);
        ChessPiece blackGeneral = CreateAndPlacePiece(blackGeneralData, blackGeneralPos);
        blackGeneral.MyCamp = PieceCamp.Black;
    }

    // 创建并放置新棋子（只应由服务器调用）
    public ChessPiece CreateAndPlacePiece(ChessPieceData pieceData, Vector2Int gridPosition)
    {
        // 检查该位置是否已有棋子
        if (positionToPieceMap.ContainsKey(gridPosition))
        {
            Debug.LogWarning($"位置 {gridPosition} 已有棋子！");
            return null;
        }

        // 创建新棋子
        ChessPiece piece = CreateNewPiece(pieceData, gridPosition);

        // 放置到指定位置
        PlacePieceAtPosition(piece, gridPosition);

        // 添加到活跃棋子列表
        activePieces.Add(piece);

        return piece;
    }

    // 在指定位置放置棋子
    public void PlacePieceAtPosition(ChessPiece piece, Vector2Int gridPosition)
    {
        // 更新棋子位置
        Vector2 worldPos = boardGrid.GridToWorldPosition(gridPosition.x, gridPosition.y);
        piece.transform.position = new Vector3(worldPos.x, worldPos.y, -0.5f);
        piece.SetGridPosition(gridPosition);

        // 更新位置映射
        positionToPieceMap[gridPosition] = piece;

        Debug.Log($"放置 {piece.MyData.pieceType} 到位置 {gridPosition}");
    }

    // 移动棋子到新位置（只应由服务器或RPC调用）
    public bool MovePiece(ChessPiece piece, Vector2Int newPosition)
    {
        // 获取棋子当前位置
        Vector2Int oldPosition = piece.MyGridPosition;

        // 如果目标位置有棋子
        if (positionToPieceMap.ContainsKey(newPosition))
        {
            ChessPiece targetPiece = positionToPieceMap[newPosition];

            // 检查是否是敌方棋子（可以吃掉）
            if (targetPiece.MyCamp != piece.MyCamp)
            {
                // 吃掉敌方棋子
                RemovePiece(targetPiece);
            }
        }

        // 移除旧位置的映射
        positionToPieceMap.Remove(oldPosition);

        // 放置到新位置
        PlacePieceAtPosition(piece, newPosition);

        Debug.Log($"移动棋子 {piece.MyData.pieceType} 从 {oldPosition} 到 {newPosition}");
        return true;
    }

    // 获取指定位置的棋子
    public ChessPiece GetPieceAtPosition(Vector2Int gridPosition)
    {
        positionToPieceMap.TryGetValue(gridPosition, out ChessPiece piece);
        return piece;
    }

    // 移除指定位置的棋子
    public ChessPiece RemovePieceAtPosition(Vector2Int gridPosition)
    {
        if (positionToPieceMap.TryGetValue(gridPosition, out ChessPiece piece))
        {
            RemovePiece(piece);
            return piece;
        }
        return null;
    }

    // 移除棋子（从游戏中移除）
    public void RemovePiece(ChessPiece piece)
    {
        Vector2Int position = piece.MyGridPosition;

        // 从位置映射中移除
        positionToPieceMap.Remove(position);

        // 从活跃列表移除
        activePieces.Remove(piece);

        // 销毁游戏对象
        Destroy(piece.gameObject);

        Debug.Log($"移除棋子 {piece.MyData.pieceType} 从位置 {position}");
    }

    // 清除所有棋子
    public void ClearAllPieces()
    {
        foreach (var piece in activePieces)
        {
            if (piece != null)
            {
                Destroy(piece.gameObject);
            }
        }

        positionToPieceMap.Clear();
        activePieces.Clear();

        Debug.Log("已清除所有棋子");
    }

    // 检查位置是否被占用
    public bool IsPositionOccupied(Vector2Int gridPosition)
    {
        return positionToPieceMap.ContainsKey(gridPosition);
    }

    // 获取所有棋子
    public List<ChessPiece> GetAllPieces()
    {
        return new List<ChessPiece>(activePieces);
    }

    // 获取指定阵营的所有棋子
    public List<ChessPiece> GetPiecesByCamp(PieceCamp camp)
    {
        List<ChessPiece> result = new List<ChessPiece>();
        foreach (var piece in activePieces)
        {
            if (piece.MyCamp == camp)
            {
                result.Add(piece);
            }
        }
        return result;
    }

    // 创建新棋子（私有方法）
    private ChessPiece CreateNewPiece(ChessPieceData pieceData, Vector2Int gridPosition)
    {
        if (pieceData.visualPrefab == null)
        {
            Debug.LogError($"棋子数据 {pieceData.name} 的视觉预制体为空！");
            return null;
        }

        Vector2 worldPos = boardGrid.GridToWorldPosition(gridPosition.x, gridPosition.y);

        GameObject pieceObj = Instantiate(pieceData.visualPrefab, Vector2.zero, Quaternion.identity, boardGrid.transform);
        ChessPiece piece = pieceObj.GetComponent<ChessPiece>();

        if (piece != null)
        {
            piece.Initialize(pieceData);
        }
        else
        {
            Debug.LogWarning($"棋子预制体 {pieceData.visualPrefab.name} 没有ChessPiece组件，正在添加...");
            piece = pieceObj.AddComponent<ChessPiece>();
        }

        // 修改点3：不在这里设置阵营，由服务器通过NetworkPiece设置
        // SetPieceCamp(piece);

        piece.Initialize(pieceData);
        return piece;
    }

    // 修改点4：移除这个方法，阵营由NetworkPiece的SyncVar同步
    /*
    private void SetPieceCamp(ChessPiece pieceData, PieceCamp pieceCamp = 0)
    {
        pieceData.MyCamp = PlayerRegister.Instance.Players[TurnManager.Instance.currentPlayerID].playerCamp;
    }
    */

    // 修改点5：添加一个由网络调用的批量更新方法
    public void SyncBoardFromNetwork(List<NetworkPieceData> networkPieces)
    {
        // 清除所有现有棋子
        ClearAllPieces();

        // 重新生成所有棋子
        foreach (var netPiece in networkPieces)
        {
            if (netPiece.isOnBoard)
            {
                ChessPieceData data = GetPieceDataByType((PieceType)netPiece.pieceType, (PieceCamp)netPiece.camp);
                if (data != null)
                {
                    ChessPiece piece = CreateAndPlacePiece(data, new Vector2Int(netPiece.gridX, netPiece.gridY));
                    if (piece != null)
                    {
                        piece.MyCamp = (PieceCamp)netPiece.camp;

                        // 确保NetworkPiece组件存在并设置ID
                        NetworkPiece networkPiece = piece.GetComponent<NetworkPiece>();
                        if (networkPiece == null)
                            networkPiece = piece.gameObject.AddComponent<NetworkPiece>();

                        networkPiece.pieceId = netPiece.pieceInstanceId;
                    }
                }
            }
        }
    }

    // 辅助方法：根据类型和阵营获取棋子数据
    private ChessPieceData GetPieceDataByType(PieceType type, PieceCamp camp)
    {
        // 这里需要根据你的资源系统来实现
        // 例如从全局配置中查找
        if (camp == PieceCamp.Red && type == PieceType.General)
            return redGeneralData;
        if (camp == PieceCamp.Black && type == PieceType.General)
            return blackGeneralData;

        // 其他类型需要从你的配置中获取
        return null;
    }

    // 调试可视化
    private void OnDrawGizmosSelected()
    {
        if (boardGrid == null) return;

        Gizmos.color = Color.red;

        foreach (var kvp in positionToPieceMap)
        {
            if (kvp.Value != null)
            {
                Vector2 worldPos = boardGrid.GridToWorldPosition(kvp.Key.x, kvp.Key.y);
                Gizmos.DrawWireSphere(new Vector3(worldPos.x, worldPos.y, 0), 0.3f);

#if UNITY_EDITOR
                UnityEditor.Handles.Label(
                    new Vector3(worldPos.x, worldPos.y + 0.5f, 0),
                    $"{kvp.Value.MyData.pieceType}\n{kvp.Key}"
                );
#endif
            }
        }
    }
}