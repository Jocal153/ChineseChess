using Mirror;
using UnityEngine;

/// <summary>
/// 手牌棋子的网络组件 - 附加到手牌UI预制体上
/// </summary>
public class NetworkHandPiece : NetworkBehaviour
{
    [Header("网络ID")]
    [SyncVar]
    public int pieceId = -1;           // 棋子的唯一网络ID

    [SyncVar]
    public int pieceType;               // 棋子类型（对应 PieceType 枚举）

    [SyncVar]
    public int camp;                    // 阵营（0=红，1=黑）

    // 本地引用
    private GamePieceUI gamePieceUI;
    private UnityEngine.UI.Image image;

    private void Awake()
    {
        gamePieceUI = GetComponent<GamePieceUI>();
        image = GetComponent<UnityEngine.UI.Image>();
    }

    /// <summary>
    /// 初始化网络手牌棋子（由服务器调用）
    /// </summary>
    [Server]
    public void Initialize(ChessPieceData data, int id)
    {
        pieceId = id;
        pieceType = (int)data.pieceType;
        camp = (int)data.pieceCamp;
    }

    /// <summary>
    /// 当SyncVar变化时更新UI（可选）
    /// </summary>
    private void OnPieceIdChanged(int oldId, int newId)
    {
        // 可以用于调试
        Debug.Log($"手牌棋子ID更新: {oldId} -> {newId}");
    }

    /// <summary>
    /// 获取棋子数据（从GamePieceUI获取）
    /// </summary>
    public ChessPieceData GetPieceData()
    {
        return gamePieceUI != null ? gamePieceUI.pieceData : null;
    }

    /// <summary>
    /// 设置图标透明度（用于表示是否可用）
    /// </summary>
    public void SetAlpha(float alpha)
    {
        if (image != null)
        {
            Color color = image.color;
            color.a = alpha;
            image.color = color;
        }
    }
}