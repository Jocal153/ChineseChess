using Mirror;
using UnityEngine;
using System.Collections.Generic;

public class NetworkPlayerManager : NetworkBehaviour
{
    [SyncVar(hook = nameof(OnPlayerIDChanged))]
    public int playerID = -1;

    [SyncVar(hook = nameof(OnPlayerCampChanged))]
    public PieceCamp playerCamp;

    [SyncVar]
    public bool isReady = false;

    // 不需要 isMyTurn SyncVar，因为回合信息从 NetworkGameManager 获取
    // 本地缓存当前是否是我的回合
    public bool isMyTurn = false;

    // 本地引用
    private ChessPiece selectedPiece;
    private BoardGrid boardGrid;
    private PieceManager pieceManager;

    // 当前操作模式（放置或移动）
    private bool isPlacingMode = false;
    private int placingPieceId = -1;

    public override void OnStartServer()
    {
        base.OnStartServer();
        playerID = connectionToClient.connectionId;
        Debug.Log($"服务器：玩家 {playerID} 已连接");
    }

    public override void OnStartClient()
    {
        base.OnStartClient();

        // 查找必要的组件
        if (boardGrid == null)
            boardGrid = FindObjectOfType<BoardGrid>();
        if (pieceManager == null)
            pieceManager = FindObjectOfType<PieceManager>();

        if (isLocalPlayer)
        {
            Debug.Log($"本地玩家：ID {playerID}，阵营 {playerCamp}");

            // 替换原有的ClickManager
            SetupLocalInput();

            // 注册到本地事件系统
            RegisterLocalEvents();
        }
    }

    private void SetupLocalInput()
    {
        // 禁用原有的ClickManager
        if (ClickManager.Instance != null)
            ClickManager.Instance.enabled = false;
    }

    private void RegisterLocalEvents()
    {
        // 监听回合变化
        if (NetworkGameManager.Instance != null)
        {
            // 可以通过事件系统，或者每帧检查
        }
    }

    #region 玩家注册和准备

    [Command]
    public void CmdRegisterPlayer()
    {
        NetworkGameManager gameManager = NetworkGameManager.Instance;
        if (gameManager != null)
        {
            // 服务器分配阵营
            if (gameManager.RedPlayerID == -1)
            {
                gameManager.RedPlayerID = playerID;
                playerCamp = PieceCamp.Red;
                Debug.Log($"服务器：玩家 {playerID} 分配为红方");
            }
            else if (gameManager.BlackPlayerID == -1)
            {
                gameManager.BlackPlayerID = playerID;
                playerCamp = PieceCamp.Black;
                Debug.Log($"服务器：玩家 {playerID} 分配为黑方");
            }
        }
    }

    [Command]
    public void CmdReady()
    {
        isReady = true;
        Debug.Log($"玩家 {playerID} 已准备");

        // 通知NetworkGameManager检查是否可以开始游戏
        NetworkGameManager gameManager = NetworkGameManager.Instance;
        if (gameManager != null)
        {
            gameManager.CheckAllPlayersReady();
        }
    }

    #endregion

    #region 游戏操作命令

    /// <summary>
    /// 请求放置棋子
    /// </summary>
    [Command]
    public void CmdPlacePiece(int pieceId, Vector2Int targetPos)
    {
        NetworkGameManager gameManager = NetworkGameManager.Instance;
        if (gameManager != null)
        {
            bool success = gameManager.RequestPlacePiece(playerID, pieceId, targetPos);
            if (success)
            {
                Debug.Log($"服务器：玩家 {playerID} 放置棋子 {pieceId} 到 {targetPos}");
            }
        }
    }

    /// <summary>
    /// 请求移动棋子
    /// </summary>
    [Command]
    public void CmdMovePiece(int pieceId, Vector2Int targetPos)
    {
        NetworkGameManager gameManager = NetworkGameManager.Instance;
        if (gameManager != null)
        {
            bool success = gameManager.RequestMovePiece(playerID, pieceId, targetPos);
            if (success)
            {
                Debug.Log($"服务器：玩家 {playerID} 移动棋子 {pieceId} 到 {targetPos}");
            }
        }
    }

    #endregion

    #region 客户端接收的RPC

    /// <summary>
    /// 服务器通知游戏开始
    /// </summary>
    [ClientRpc]
    public void RpcStartGame()
    {
        if (!isLocalPlayer) return;

        Debug.Log("游戏开始！轮到你的回合");
        // 可以隐藏准备界面，显示手牌等
    }

    /// <summary>
    /// 服务器通知回合变化
    /// </summary>
    [ClientRpc]
    public void RpcSetTurn(int currentPlayerId)
    {
        bool wasMyTurn = isMyTurn;
        isMyTurn = (playerID == currentPlayerId);

        if (isLocalPlayer)
        {
            if (isMyTurn)
            {
                Debug.Log("轮到你的回合");
                // 可以高亮手牌区域，提示玩家操作
            }
            else
            {
                Debug.Log("等待对方...");
                // 取消选中，清除路标
                DeselectPiece();
            }
        }
    }

    /// <summary>
    /// 服务器通知有棋子被吃
    /// </summary>
    [ClientRpc]
    public void RpcPieceCaptured(int pieceId, int captorId)
    {
        if (!isLocalPlayer) return;

        // 可以播放被吃的动画或音效
        Debug.Log($"棋子 {pieceId} 被 {captorId} 吃掉");
    }

    /// <summary>
    /// 服务器通知游戏结束
    /// </summary>
    [ClientRpc]
    public void RpcGameOver(int winnerCamp)
    {
        if (!isLocalPlayer) return;

        string winner = winnerCamp == 0 ? "红方" : "黑方";
        Debug.Log($"游戏结束！{winner}获胜");

        // 调用你原有的胜利界面
        VictoryOrDefeatManager.Instance?.OnGameOver((PieceCamp)winnerCamp);
    }

    #endregion

    #region SyncVar回调

    private void OnPlayerIDChanged(int oldID, int newID)
    {
        if (isLocalPlayer)
        {
            Debug.Log($"你的玩家ID已更新: {oldID} -> {newID}");
        }
    }

    private void OnPlayerCampChanged(PieceCamp oldCamp, PieceCamp newCamp)
    {
        if (isLocalPlayer)
        {
            Debug.Log($"你的阵营已更新: {oldCamp} -> {newCamp}");

            // 可以更新UI显示
            // UIManager.Instance?.SetPlayerCamp(newCamp);
        }
    }

    #endregion

    #region 输入处理

    private void Update()
    {
        if (!isLocalPlayer) return;
        if (!isMyTurn) return;  // 不是自己的回合不能操作

        if (Input.GetMouseButtonDown(0))
        {
            HandleLeftClick();
        }
        else if (Input.GetMouseButtonDown(1))
        {
            HandleRightClick();
        }
    }

    private void HandleLeftClick()
    {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        RaycastHit2D hit = Physics2D.Raycast(ray.origin, ray.direction, 100f);

        if (hit.collider != null)
        {
            // 1. 点击手牌中的棋子（GamePieceUI）
            GamePieceUI handPiece = hit.collider.GetComponent<GamePieceUI>();
            if (handPiece != null)
            {
                HandleHandPieceClick(handPiece);
                return;
            }

            // 2. 点击棋盘上的棋子（ChessPiece）
            ChessPiece piece = hit.collider.GetComponent<ChessPiece>();
            if (piece != null)
            {
                HandleChessPieceClick(piece);
                return;
            }

            // 3. 点击路标（移动目标）
            DirectPoints directPoint = hit.collider.GetComponent<DirectPoints>();
            if (directPoint != null)
            {
                HandleDirectPointClick(directPoint);
                return;
            }

            // 4. 点击定位点（放置目标）
            LocatedPoint locatedPoint = hit.collider.GetComponent<LocatedPoint>();
            if (locatedPoint != null)
            {
                HandleLocatedPointClick(locatedPoint);
                return;
            }
        }
    }

    private void HandleRightClick()
    {
        // 右键取消当前操作
        if (isPlacingMode)
        {
            // 退出放置模式
            isPlacingMode = false;
            placingPieceId = -1;
            ClearAllPoints();
            Debug.Log("取消放置");
        }
        else if (selectedPiece != null)
        {
            // 取消选中棋子
            DeselectPiece();
        }
    }

    private void HandleHandPieceClick(GamePieceUI handPiece)
    {
        // 检查是否是自己的棋子（通过阵营判断）
        if (handPiece.pieceData.pieceCamp != playerCamp)
        {
            Debug.Log("不能选择对方的棋子");
            return;
        }

        // 进入放置模式
        isPlacingMode = true;
        placingPieceId = GetPieceIdFromHandPiece(handPiece); // 需要获取网络ID

        // 清除之前的路标
        ClearAllPoints();

        // 显示可放置位置（复用你原有的LocatedPoint系统）
        ShowPlacementPositions(handPiece.pieceData);

        Debug.Log($"进入放置模式：{handPiece.pieceData.pieceType}");
    }

    private void HandleChessPieceClick(ChessPiece piece)
    {
        // 检查是否是自己的棋子
        if (piece.MyCamp != playerCamp)
        {
            Debug.Log("不能选择对方的棋子");
            return;
        }

        // 退出放置模式（如果有）
        isPlacingMode = false;
        placingPieceId = -1;

        // 选中棋子
        SelectPiece(piece);
    }

    private void HandleDirectPointClick(DirectPoints directPoint)
    {
        if (selectedPiece == null) return;

        // 获取选中棋子的网络ID
        NetworkPiece networkPiece = selectedPiece.GetComponent<NetworkPiece>();
        if (networkPiece == null)
        {
            Debug.LogError("棋子没有NetworkPiece组件");
            return;
        }

        // 发送移动命令
        CmdMovePiece(networkPiece.pieceId, directPoint.gridPosition);

        // 取消选中
        DeselectPiece();
    }

    private void HandleLocatedPointClick(LocatedPoint locatedPoint)
    {
        if (!isPlacingMode || placingPieceId == -1) return;

        // 发送放置命令
        CmdPlacePiece(placingPieceId, locatedPoint.gridPosition);

        // 退出放置模式
        isPlacingMode = false;
        placingPieceId = -1;
        ClearAllPoints();
    }

    #endregion

    #region UI显示逻辑

    private void SelectPiece(ChessPiece piece)
    {
        selectedPiece = piece;

        // 清除之前的路标
        ClearAllPoints();

        // 显示可移动位置（使用你原有的DirectPoints系统）
        ShowPossibleMoves(piece);
    }

    private void DeselectPiece()
    {
        selectedPiece = null;
        ClearAllPoints();
    }

    private void ShowPossibleMoves(ChessPiece piece)
    {
        if (pieceManager == null || boardGrid == null) return;

        // 复用你原有的移动规则
        IMovementRule rule = pieceManager.pieceMovementRules[piece.MyData.pieceType];
        List<Vector2Int> possibleMoves = rule.GetPossibleMoves(piece, piece.MyGridPosition, boardGrid, pieceManager);

        // 创建DirectPoints（复用你原有的逻辑）
        foreach (Vector2Int move in possibleMoves)
        {
            Vector2 worldPos = boardGrid.GridToWorldPosition(move.x, move.y);
            GameObject point = Instantiate(
                directPointPrefab,  // 你需要引用这个预制体
                new Vector3(worldPos.x, worldPos.y, -0.7f),
                Quaternion.identity,
                boardGrid.transform
            );

            DirectPoints dp = point.GetComponent<DirectPoints>();
            dp.gridPosition = move;

            DirectPointManager.Instance.directPoints.Add(point);
        }
    }

    private void ShowPlacementPositions(ChessPieceData pieceData)
    {
        if (boardGrid == null) return;

        // 根据棋子类型和阵营显示可放置位置
        // 这部分逻辑可以复用你原有的 GamePieceUI.ShowAllPosition()

        Vector2Int pos;
        int maxY = (playerCamp == PieceCamp.Red) ? 4 : 9;
        int minY = (playerCamp == PieceCamp.Red) ? 0 : 5;

        for (int x = 0; x < 9; x++)
        {
            for (int y = minY; y <= maxY; y++)
            {
                pos = new Vector2Int(x, y);

                // 检查位置是否已被占用
                if (pieceManager.IsPositionOccupied(pos))
                    continue;

                // 检查放置规则
                if (!IsValidPlacement(pieceData.pieceType, playerCamp, pos))
                    continue;

                // 创建LocatedPoint
                Vector2 worldPos = boardGrid.GridToWorldPosition(x, y);
                GameObject point = Instantiate(
                    locatedPointPrefab,  // 你需要引用这个预制体
                    new Vector3(worldPos.x, worldPos.y, -0.7f),
                    Quaternion.identity,
                    boardGrid.transform
                );

                LocatedPoint lp = point.GetComponent<LocatedPoint>();
                lp.gridPosition = pos;

                Location.Instance.locatedPoints.Add(point);
            }
        }
    }

    private bool IsValidPlacement(PieceType type, PieceCamp camp, Vector2Int pos)
    {
        // 可以调用 NetworkGameManager 的验证逻辑，或者本地复制一份
        // 这里简单实现，实际应该与服务器规则一致

        if (camp == PieceCamp.Red)
        {
            switch (type)
            {
                case PieceType.General:
                case PieceType.Mandarin:
                case PieceType.Elephant:
                    return pos.x >= 3 && pos.x <= 5 && pos.y >= 0 && pos.y <= 2;
                case PieceType.Soldier:
                    return pos.y <= 4;
                default:
                    return pos.y <= 4;
            }
        }
        else
        {
            switch (type)
            {
                case PieceType.General:
                case PieceType.Mandarin:
                case PieceType.Elephant:
                    return pos.x >= 3 && pos.x <= 5 && pos.y >= 7 && pos.y <= 9;
                case PieceType.Soldier:
                    return pos.y >= 5;
                default:
                    return pos.y >= 5;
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

    private int GetPieceIdFromHandPiece(GamePieceUI handPiece)
    {
        // 需要从手牌UI获取网络ID
        // 可以在生成手牌UI时设置
        NetworkPiece networkPiece = handPiece.GetComponent<NetworkPiece>();
        return networkPiece != null ? networkPiece.pieceId : -1;
    }

    #endregion

    #region 辅助方法

    [TargetRpc]
    public void TargetShowMessage(string message)
    {
        if (isLocalPlayer)
        {
            Debug.Log(message);
            // 可以显示在UI上
        }
    }

    #endregion

    // 需要在Inspector中设置的预制体引用
    [Header("预制体引用")]
    [SerializeField] private GameObject directPointPrefab;
    [SerializeField] private GameObject locatedPointPrefab;
}