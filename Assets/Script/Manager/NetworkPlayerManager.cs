using Mirror;
using UnityEngine;
using System.Collections.Generic;

public class NetworkPlayerManager : NetworkBehaviour
{
    [SyncVar(hook = nameof(OnPlayerIDChanged))]
    public int playerID = -1;

    [SyncVar(hook = nameof(OnPlayerCampChanged))]
    public PieceCamp playerCamp;

    // 房间阶段用的变量
    [SyncVar]
    public bool isReady = false;

    [SyncVar]
    public bool isHost = false;

    [SyncVar]
    public string selectedSquadId = "";

    [SyncVar]
    public string playerName = "玩家";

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
            Debug.Log($"本地玩家加入房间 - ID: {playerID}");

            // 替换原有的ClickManager
            SetupLocalInput();

            // 注册到本地事件系统
            RegisterLocalEvents();

            // **修改这里：延迟调用 CmdJoinRoom**
            Invoke(nameof(DelayedJoinRoom), 0.3f);  // 延迟0.3秒执行
        }
    }

    // 新增这个方法
    private void DelayedJoinRoom()
    {
        Debug.Log("执行延迟加入房间");

        // 检查 RoomManager 是否已初始化
        if (RoomManager.Instance == null)
        {
            Debug.LogWarning("RoomManager 还未初始化，再次延迟...");
            Invoke(nameof(DelayedJoinRoom), 0.3f);  // 如果还没初始化，再等0.3秒
            return;
        }

        // RoomManager 已就绪，执行加入房间
        CmdJoinRoom();
    }

    // **新增：房间相关命令**
    [Command]
    public void CmdJoinRoom()
    {
        RoomManager.Instance.AddPlayer(this);
    }

    [Command]
    public void CmdSetReady(string squadId)
    {
        isReady = true;
        selectedSquadId = squadId;
        RoomManager.Instance.SetPlayerReady(playerID, true, squadId);
    }

    [Command]
    public void CmdSetNotReady()
    {
        isReady = false;
        selectedSquadId = "";
        RoomManager.Instance.SetPlayerReady(playerID, false, "");
    }

    [Command]
    public void CmdLeaveRoom()
    {
        RoomManager.Instance.RemovePlayer(this);
    }

    public void CancelSelection()
    {
        if (isPlacingMode)
        {
            // 退出放置模式
            isPlacingMode = false;
            placingPieceId = -1;
        }

        if (selectedPiece != null)
        {
            // 取消选中棋子
            DeselectPiece();
        }
    }

    private void SetupLocalInput()
    {
        // 原有的输入设置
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

    [ClientRpc]
    public void RpcStartGame()
    {
        if (!isLocalPlayer) return;

        Debug.Log("游戏开始！轮到你的回合");
        // 可以隐藏准备界面，显示手牌等
    }

    [ClientRpc]
    public void RpcSetTurn(int currentPlayerId)
    {
        isMyTurn = (playerID == currentPlayerId);

        if (TurnManager.Instance != null)
        {
            TurnManager.Instance.SetTurnFromNetwork(currentPlayerId);
        }

        if (isLocalPlayer)
        {
            Debug.Log(isMyTurn ? "轮到你的回合" : "等待对方...");

            if (!isMyTurn)
            {
                DeselectPiece();
            }
        }
    }

    [ClientRpc]
    public void RpcPieceCaptured(int pieceId, int captorId)
    {
        if (!isLocalPlayer) return;

        Debug.Log($"棋子 {pieceId} 被 {captorId} 吃掉");
    }

    [ClientRpc]
    public void RpcGameOver(int winnerCamp)
    {
        if (!isLocalPlayer) return;

        string winner = winnerCamp == 0 ? "红方" : "黑方";
        Debug.Log($"游戏结束！{winner}获胜");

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
        }
    }

    #endregion

    #region 输入处理

    private void Update()
    {
        if (!isLocalPlayer) return;
        if (!isMyTurn) return;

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
            GamePieceUI handPiece = hit.collider.GetComponent<GamePieceUI>();
            if (handPiece != null)
            {
                HandleHandPieceClick(handPiece);
                return;
            }

            ChessPiece piece = hit.collider.GetComponent<ChessPiece>();
            if (piece != null)
            {
                HandleChessPieceClick(piece);
                return;
            }

            DirectPoints directPoint = hit.collider.GetComponent<DirectPoints>();
            if (directPoint != null)
            {
                HandleDirectPointClick(directPoint);
                return;
            }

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
        if (isPlacingMode)
        {
            isPlacingMode = false;
            placingPieceId = -1;
            ClearAllPoints();
            Debug.Log("取消放置");
        }
        else if (selectedPiece != null)
        {
            DeselectPiece();
        }
    }

    private void HandleHandPieceClick(GamePieceUI handPiece)
    {
        if (handPiece.pieceData.pieceCamp != playerCamp)
        {
            Debug.Log("不能选择对方的棋子");
            return;
        }

        isPlacingMode = true;
        placingPieceId = GetPieceIdFromHandPiece(handPiece);

        ClearAllPoints();
        ShowPlacementPositions(handPiece.pieceData);

        Debug.Log($"进入放置模式：{handPiece.pieceData.pieceType}");
    }

    private void HandleChessPieceClick(ChessPiece piece)
    {
        if (piece.MyCamp != playerCamp)
        {
            Debug.Log("不能选择对方的棋子");
            return;
        }

        isPlacingMode = false;
        placingPieceId = -1;

        SelectPiece(piece);
    }

    private void HandleDirectPointClick(DirectPoints directPoint)
    {
        if (selectedPiece == null) return;

        NetworkPiece networkPiece = selectedPiece.GetComponent<NetworkPiece>();
        if (networkPiece == null)
        {
            Debug.LogError("棋子没有NetworkPiece组件");
            return;
        }

        CmdMovePiece(networkPiece.pieceId, directPoint.gridPosition);
        DeselectPiece();
    }

    private void HandleLocatedPointClick(LocatedPoint locatedPoint)
    {
        if (!isPlacingMode || placingPieceId == -1) return;

        CmdPlacePiece(placingPieceId, locatedPoint.gridPosition);

        isPlacingMode = false;
        placingPieceId = -1;
        ClearAllPoints();
    }

    #endregion

    #region UI显示逻辑

    private void SelectPiece(ChessPiece piece)
    {
        selectedPiece = piece;
        ClearAllPoints();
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

        IMovementRule rule = pieceManager.pieceMovementRules[piece.MyData.pieceType];
        List<Vector2Int> possibleMoves = rule.GetPossibleMoves(piece, piece.MyGridPosition, boardGrid, pieceManager);

        foreach (Vector2Int move in possibleMoves)
        {
            Vector2 worldPos = boardGrid.GridToWorldPosition(move.x, move.y);
            GameObject point = Instantiate(
                directPointPrefab,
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

        Vector2Int pos;
        int maxY = (playerCamp == PieceCamp.Red) ? 4 : 9;
        int minY = (playerCamp == PieceCamp.Red) ? 0 : 5;

        for (int x = 0; x < 9; x++)
        {
            for (int y = minY; y <= maxY; y++)
            {
                pos = new Vector2Int(x, y);

                if (pieceManager.IsPositionOccupied(pos))
                    continue;

                if (!IsValidPlacement(pieceData.pieceType, playerCamp, pos))
                    continue;

                Vector2 worldPos = boardGrid.GridToWorldPosition(x, y);
                GameObject point = Instantiate(
                    locatedPointPrefab,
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
        }
    }

    #endregion

    [Header("预制体引用")]
    [SerializeField] private GameObject directPointPrefab;
    [SerializeField] private GameObject locatedPointPrefab;
}