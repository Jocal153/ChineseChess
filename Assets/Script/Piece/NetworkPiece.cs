using Mirror;
using UnityEngine;

/// <summary>
/// 网络棋子组件 - 附加到每个棋子预制体上
/// 用于存储网络相关的ID和信息
/// </summary>
public class NetworkPiece : NetworkBehaviour
{
    [Header("网络ID")]
    [SyncVar]
    public int pieceId = -1;           // 棋子的唯一网络ID

    [SyncVar]
    public int pieceType;               // 棋子类型（对应 PieceType 枚举）

    [SyncVar]
    public int camp;                    // 阵营（0=红，1=黑）

    [SyncVar]
    public bool isOnBoard;               // 是否已在棋盘上

    [SyncVar]
    public Vector2Int gridPosition;      // 当前位置

    // 本地引用
    private ChessPiece chessPiece;

    private void Awake()
    {
        chessPiece = GetComponent<ChessPiece>();
    }

    /// <summary>
    /// 初始化网络棋子（由服务器调用）
    /// </summary>
    [Server]
    public void Initialize(int id, ChessPieceData data, Vector2Int pos, bool onBoard)
    {
        pieceId = id;
        pieceType = (int)data.pieceType;
        camp = (int)data.pieceCamp;
        gridPosition = pos;
        isOnBoard = onBoard;
    }

    /// <summary>
    /// 更新棋子位置（由服务器调用）
    /// </summary>
    [Server]
    public void UpdatePosition(Vector2Int newPos)
    {
        gridPosition = newPos;
    }

    /// <summary>
    /// 设置是否在棋盘上（由服务器调用）
    /// </summary>
    [Server]
    public void SetOnBoard(bool onBoard)
    {
        isOnBoard = onBoard;
    }

    // 当SyncVar变化时，更新本地棋子
    private void OnPieceIdChanged(int oldId, int newId)
    {
        // 可以用于调试
    }

    private void OnDestroy()
    {
        // 从NetworkGameManager的字典中移除
        if (isServer && NetworkGameManager.Instance != null)
        {
            // 服务器端清理逻辑
        }
    }
}