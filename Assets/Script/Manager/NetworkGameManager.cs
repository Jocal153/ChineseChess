using Mirror;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;

// 可网络序列化的棋子数据
[System.Serializable]
public struct NetworkPieceData
{
    public int pieceType;      // 棋子类型
    public int camp;           // 阵营
    public int gridX;          // 当前位置（-1表示还在手牌中，未放置）
    public int gridY;
    public int pieceInstanceId; // 实例ID
    public bool isOnBoard;      // 是否已在棋盘上

    public NetworkPieceData(int type, int camp, int x, int y, int id, bool onBoard)
    {
        this.pieceType = type;
        this.camp = camp;
        this.gridX = x;
        this.gridY = y;
        this.pieceInstanceId = id;
        this.isOnBoard = onBoard;
    }
}

// 完整的游戏状态
[System.Serializable]
public class NetworkGameState
{
    public List<NetworkPieceData> allPieces = new List<NetworkPieceData>(); // 所有棋子（包括手牌和棋盘）
    public int currentPlayerID = -1;
    public int redPlayerID = -1;
    public int blackPlayerID = -1;
    public bool gameStarted = false;

    // 为了方便，可以拆分为手牌和棋盘
    public List<NetworkPieceData> GetBoardPieces()
        => allPieces.Where(p => p.isOnBoard).ToList();

    public List<NetworkPieceData> GetHandPieces(int playerId)
        => allPieces.Where(p => !p.isOnBoard && p.camp == GetPlayerCamp(playerId)).ToList();

    private int GetPlayerCamp(int playerId)
    {
        if (playerId == redPlayerID) return 0;
        if (playerId == blackPlayerID) return 1;
        return -1;
    }
}

public class NetworkGameManager : NetworkBehaviour
{
    public static NetworkGameManager Instance { get; private set; }

    [Header("组件引用")]
    [SerializeField] private BoardGrid boardGrid;
    [SerializeField] private PieceManager pieceManager;
    [SerializeField] private GameObject piecePrefab;

    [Header("棋盘设置")]
    [SerializeField] private ChessBoardSetup boardSetup;

    [Header("UI引用")]
    [SerializeField] private GameObject handPanel; // 手牌面板（显示未放置的棋子）

    [Header("网络同步")]
    [SyncVar(hook = nameof(OnGameStateChanged))]
    private string gameStateJson;

    // 本地状态
    private NetworkGameState currentState = new NetworkGameState();
    private Dictionary<int, ChessPiece> boardPieces = new Dictionary<int, ChessPiece>(); // 棋盘上的棋子
    private Dictionary<int, GameObject> handUIPieces = new Dictionary<int, GameObject>(); // 手牌UI上的棋子
    private int nextPieceId = 0;

    // 移动规则
    private Dictionary<PieceType, IMovementRule> movementRules;

    // 添加公共属性以便其他脚本访问
    public int RedPlayerID
    {
        get => currentState.redPlayerID;
        set => currentState.redPlayerID = value;
    }

    public int BlackPlayerID
    {
        get => currentState.blackPlayerID;
        set => currentState.blackPlayerID = value;
    }

    public int CurrentPlayerID
    {
        get => currentState.currentPlayerID;
        set => currentState.currentPlayerID = value;
    }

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
        if (boardGrid == null)
            boardGrid = FindObjectOfType<BoardGrid>();
        if (pieceManager == null)
            pieceManager = FindObjectOfType<PieceManager>();
        if (boardSetup == null)
            boardSetup = GetComponent<ChessBoardSetup>();
        if (pieceManager != null)
            movementRules = pieceManager.pieceMovementRules;
    }

    public override void OnStartServer()
    {
        base.OnStartServer();
        Debug.Log("NetworkGameManager: 服务器启动");

        // 在服务器上生成棋盘
        if (boardSetup != null)
        {
            boardSetup.SetupBoardForNetwork();
        }
    }

    public override void OnStartClient()
    {
        base.OnStartClient();
        if (!isServer)
        {
            // 客户端清除所有本地生成的棋子
            ClearAllPieces();
        }
    }

    #region 游戏初始化

    /// <summary>
    /// 检查所有玩家是否准备就绪（由NetworkPlayerManager调用）
    /// </summary>
    [Server]
    public void CheckAllPlayersReady()
    {
        // 查找所有玩家
        var players = FindObjectsOfType<NetworkPlayerManager>();

        // 检查是否两个玩家都准备好了
        if (players.Length >= 2 && players.All(p => p.isReady))
        {
            Debug.Log("所有玩家准备就绪，开始游戏！");

            // 获取两个玩家的队伍ID（需要你在NetworkPlayerManager中添加SquadId字段）
            string redSquadId = GetPlayerSquadId(PieceCamp.Red);
            string blackSquadId = GetPlayerSquadId(PieceCamp.Black);

            // 开始游戏
            StartGameWithSquad(redSquadId, blackSquadId);
        }
    }

    [Server]
    private string GetPlayerSquadId(PieceCamp camp)
    {
        // 查找对应阵营的玩家，获取他们的队伍ID
        var players = FindObjectsOfType<NetworkPlayerManager>();
        var player = players.FirstOrDefault(p => p.playerCamp == camp);

        if (player != null)
        {
            // 这里需要你在NetworkPlayerManager中添加一个SyncVar存储队伍ID
            // 例如：player.selectedSquadId
            return SquadManager.Instance.currentSquadId; // 临时方案
        }

        return null;
    }

    [Server]
    public void StartGameWithSquad(string redSquadId, string blackSquadId)
    {
        if (!isServer) return;

        Debug.Log("服务器开始初始化游戏...");

        currentState.allPieces.Clear();

        // 这里需要从NetworkPlayerManager获取玩家ID
        // 临时方案：通过Find查找
        var players = FindObjectsOfType<NetworkPlayerManager>();
        foreach (var player in players)
        {
            if (player.playerCamp == PieceCamp.Red)
                currentState.redPlayerID = player.playerID;
            else if (player.playerCamp == PieceCamp.Black)
                currentState.blackPlayerID = player.playerID;
        }

        // 将红方的队伍加入手牌
        if (SquadManager.Instance.squads.ContainsKey(redSquadId))
        {
            AddSquadToHand(SquadManager.Instance.squads[redSquadId], PieceCamp.Red);
        }

        // 将黑方的队伍加入手牌
        if (SquadManager.Instance.squads.ContainsKey(blackSquadId))
        {
            AddSquadToHand(SquadManager.Instance.squads[blackSquadId], PieceCamp.Black);
        }

        // 设置先手（红方先走）
        currentState.currentPlayerID = currentState.redPlayerID;
        currentState.gameStarted = true;

        // 同步状态
        SyncGameState();

        // 通知所有客户端游戏开始
        RpcGameStarted();

        Debug.Log($"游戏初始化完成，当前回合：玩家 {currentState.currentPlayerID}");
    }

    [ClientRpc]
    private void RpcGameStarted()
    {
        // 通知所有客户端的PlayerManager游戏已开始
        var players = FindObjectsOfType<NetworkPlayerManager>();
        foreach (var player in players)
        {
            if (player.isLocalPlayer)
            {
                player.RpcStartGame();
            }
        }
    }

    [Server]
    private void AddSquadToHand(Squad squad, PieceCamp camp)
    {
        int playerId = camp == PieceCamp.Red ? currentState.redPlayerID : currentState.blackPlayerID;

        foreach (var pieceStack in squad.pieces)
        {
            for (int i = 0; i < pieceStack.count; i++)
            {
                int pieceId = nextPieceId++;

                currentState.allPieces.Add(new NetworkPieceData(
                    (int)pieceStack.pieceData.pieceType,
                    (int)camp,
                    -1, -1,  // 未放置，坐标无效
                    pieceId,
                    false    // 不在棋盘上
                ));
            }
        }

        Debug.Log($"为玩家 {playerId} 添加了 {squad.pieces.Sum(p => p.count)} 个手牌棋子");
    }

    #endregion

    #region 玩家操作处理

    [Server]
    public bool RequestPlacePiece(int playerId, int pieceId, Vector2Int targetPos)
    {
        // 验证放置操作
        if (!ValidatePlace(playerId, pieceId, targetPos))
            return false;

        // 执行放置
        ExecutePlace(pieceId, targetPos);

        // 切换到下个玩家
        currentState.currentPlayerID = GetNextPlayer(currentState.currentPlayerID);

        // 同步状态
        SyncGameState();

        return true;
    }

    [Server]
    public bool RequestMovePiece(int playerId, int pieceId, Vector2Int targetPos)
    {
        // 验证移动操作
        if (!ValidateMove(playerId, pieceId, targetPos))
            return false;

        // 执行移动
        ExecuteMove(pieceId, targetPos);

        // 切换到下个玩家
        currentState.currentPlayerID = GetNextPlayer(currentState.currentPlayerID);

        // 同步状态
        SyncGameState();

        return true;
    }

    [Server]
    private bool ValidatePlace(int playerId, int pieceId, Vector2Int targetPos)
    {
        // 1. 回合验证
        if (playerId != currentState.currentPlayerID)
        {
            Debug.Log("验证失败：不是该玩家的回合");
            return false;
        }

        // 2. 找到棋子
        var pieceData = currentState.allPieces.FirstOrDefault(p => p.pieceInstanceId == pieceId);
        if (pieceData.pieceInstanceId == 0)
        {
            Debug.Log($"验证失败：找不到棋子 ID {pieceId}");
            return false;
        }

        // 3. 检查棋子是否属于该玩家
        int pieceOwnerId = pieceData.camp == 0 ? currentState.redPlayerID : currentState.blackPlayerID;
        if (pieceOwnerId != playerId)
        {
            Debug.Log("验证失败：棋子不属于该玩家");
            return false;
        }

        // 4. 检查棋子是否已在棋盘上（不能重复放置）
        if (pieceData.isOnBoard)
        {
            Debug.Log("验证失败：棋子已在棋盘上");
            return false;
        }

        // 5. 检查目标位置是否在棋盘内
        if (!boardGrid.IsValidGridPosition(targetPos.x, targetPos.y))
        {
            Debug.Log($"验证失败：目标位置 {targetPos} 超出棋盘");
            return false;
        }

        // 6. 检查目标位置是否已有棋子（不能重叠放置）
        if (currentState.allPieces.Any(p => p.isOnBoard && p.gridX == targetPos.x && p.gridY == targetPos.y))
        {
            Debug.Log("验证失败：目标位置已有棋子");
            return false;
        }

        // 7. 检查放置规则
        if (!ValidatePlacementRules((PieceType)pieceData.pieceType, (PieceCamp)pieceData.camp, targetPos))
        {
            Debug.Log("验证失败：不符合放置规则");
            return false;
        }

        return true;
    }

    [Server]
    private bool ValidateMove(int playerId, int pieceId, Vector2Int targetPos)
    {
        // 1. 回合验证
        if (playerId != currentState.currentPlayerID)
        {
            Debug.Log("验证失败：不是该玩家的回合");
            return false;
        }

        // 2. 找到棋子
        var pieceData = currentState.allPieces.FirstOrDefault(p => p.pieceInstanceId == pieceId);
        if (pieceData.pieceInstanceId == 0)
        {
            Debug.Log($"验证失败：找不到棋子 ID {pieceId}");
            return false;
        }

        // 3. 检查棋子是否属于该玩家
        int pieceOwnerId = pieceData.camp == 0 ? currentState.redPlayerID : currentState.blackPlayerID;
        if (pieceOwnerId != playerId)
        {
            Debug.Log("验证失败：棋子不属于该玩家");
            return false;
        }

        // 4. 检查棋子是否已在棋盘上
        if (!pieceData.isOnBoard)
        {
            Debug.Log("验证失败：棋子不在棋盘上");
            return false;
        }

        // 5. 检查目标位置是否在棋盘内
        if (!boardGrid.IsValidGridPosition(targetPos.x, targetPos.y))
        {
            Debug.Log($"验证失败：目标位置 {targetPos} 超出棋盘");
            return false;
        }

        // 6. 使用移动规则验证
        ChessPiece tempPiece = new ChessPiece();
        tempPiece.MyCamp = (PieceCamp)pieceData.camp;

        IMovementRule rule = movementRules[(PieceType)pieceData.pieceType];
        Vector2Int fromPos = new Vector2Int(pieceData.gridX, pieceData.gridY);

        bool isValid = rule.IsValidMove(tempPiece, fromPos, targetPos, boardGrid, pieceManager);

        if (!isValid)
        {
            Debug.Log("验证失败：移动规则不允许");
            return false;
        }

        // 7. 检查目标位置是否有对方的棋子（吃子）
        var targetPiece = currentState.allPieces.FirstOrDefault(p =>
            p.isOnBoard && p.gridX == targetPos.x && p.gridY == targetPos.y);

        if (targetPiece.pieceInstanceId != 0)
        {
            if (targetPiece.camp == pieceData.camp)
            {
                Debug.Log("验证失败：不能移动到己方棋子的位置");
                return false;
            }
            // 如果是对方棋子，允许吃子
        }

        return true;
    }

    [Server]
    private bool ValidatePlacementRules(PieceType type, PieceCamp camp, Vector2Int pos)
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

    [Server]
    private void ExecutePlace(int pieceId, Vector2Int targetPos)
    {
        int index = currentState.allPieces.FindIndex(p => p.pieceInstanceId == pieceId);
        if (index == -1) return;

        var piece = currentState.allPieces[index];
        piece.gridX = targetPos.x;
        piece.gridY = targetPos.y;
        piece.isOnBoard = true;
        currentState.allPieces[index] = piece;

        RpcPlacePiece(pieceId, targetPos);
    }

    [Server]
    private void ExecuteMove(int pieceId, Vector2Int targetPos)
    {
        int index = currentState.allPieces.FindIndex(p => p.pieceInstanceId == pieceId);
        if (index == -1) return;

        var piece = currentState.allPieces[index];
        Vector2Int fromPos = new Vector2Int(piece.gridX, piece.gridY);

        var targetIndex = currentState.allPieces.FindIndex(p =>
            p.isOnBoard && p.gridX == targetPos.x && p.gridY == targetPos.y);

        if (targetIndex != -1)
        {
            var targetPiece = currentState.allPieces[targetIndex];
            if (targetPiece.camp != piece.camp)
            {
                var removedPiece = currentState.allPieces[targetIndex];
                removedPiece.isOnBoard = false;
                removedPiece.gridX = -1;
                removedPiece.gridY = -1;
                currentState.allPieces[targetIndex] = removedPiece;

                RpcRemoveFromBoard(targetPiece.pieceInstanceId);
                RecordCapturedPiece((PieceType)targetPiece.pieceType, (PieceCamp)targetPiece.camp);
            }
        }

        var updatedPiece = currentState.allPieces[index];
        updatedPiece.gridX = targetPos.x;
        updatedPiece.gridY = targetPos.y;
        currentState.allPieces[index] = updatedPiece;

        RpcMovePiece(pieceId, fromPos, targetPos);
        CheckGameOver();
    }

    #endregion

    #region 客户端同步

    [ClientRpc]
    private void RpcPlacePiece(int pieceId, Vector2Int targetPos)
    {
        var pieceData = currentState.allPieces.FirstOrDefault(p => p.pieceInstanceId == pieceId);
        if (pieceData.pieceInstanceId == 0) return;

        if (handUIPieces.ContainsKey(pieceId))
        {
            Destroy(handUIPieces[pieceId]);
            handUIPieces.Remove(pieceId);
        }

        SpawnPieceOnBoard(pieceData);
    }

    [ClientRpc]
    private void RpcMovePiece(int pieceId, Vector2Int fromPos, Vector2Int toPos)
    {
        if (boardPieces.ContainsKey(pieceId))
        {
            ChessPiece piece = boardPieces[pieceId];
            pieceManager.MovePiece(piece, toPos);
        }
    }

    [ClientRpc]
    private void RpcRemoveFromBoard(int pieceId)
    {
        if (boardPieces.ContainsKey(pieceId))
        {
            ChessPiece piece = boardPieces[pieceId];
            pieceManager.RemovePiece(piece);
            boardPieces.Remove(pieceId);
        }
    }

    private void SpawnPieceOnBoard(NetworkPieceData pieceData)
    {
        ChessPieceData data = GetPieceDataByType((PieceType)pieceData.pieceType, (PieceCamp)pieceData.camp);
        if (data != null && data.visualPrefab != null)
        {
            Vector2 worldPos = boardGrid.GridToWorldPosition(pieceData.gridX, pieceData.gridY);
            GameObject pieceObj = Instantiate(data.visualPrefab,
                new Vector3(worldPos.x, worldPos.y, -0.5f),
                Quaternion.identity,
                boardGrid.transform);

            ChessPiece piece = pieceObj.GetComponent<ChessPiece>();
            piece.Initialize(data);
            piece.SetGridPosition(new Vector2Int(pieceData.gridX, pieceData.gridY));
            piece.MyCamp = (PieceCamp)pieceData.camp;

            NetworkPiece networkPiece = pieceObj.GetComponent<NetworkPiece>();
            if (networkPiece == null)
                networkPiece = pieceObj.AddComponent<NetworkPiece>();

            networkPiece.pieceId = pieceData.pieceInstanceId;

            boardPieces[pieceData.pieceInstanceId] = piece;
        }
    }

    private void UpdateClientHand(NetworkGameState newState)
    {
        if (NetworkClient.localPlayer != null)
        {
            var localPlayer = NetworkClient.localPlayer.GetComponent<NetworkPlayerManager>();
            if (localPlayer == null) return;

            var handPieces = newState.GetHandPieces(localPlayer.playerID);

            foreach (var ui in handUIPieces.Values)
            {
                if (ui != null) Destroy(ui);
            }
            handUIPieces.Clear();

            foreach (var pieceData in handPieces)
            {
                CreateHandUI(pieceData);
            }
        }
    }

    private void CreateHandUI(NetworkPieceData pieceData)
    {
        if (handPanel == null) return;

        ChessPieceData data = GetPieceDataByType((PieceType)pieceData.pieceType, (PieceCamp)pieceData.camp);
        if (data != null && piecePrefab != null)
        {
            GameObject uiObj = Instantiate(piecePrefab, handPanel.transform);

            // 设置GamePieceUI
            var gamePieceUI = uiObj.GetComponent<GamePieceUI>();
            if (gamePieceUI != null)
            {
                gamePieceUI.pieceData = data;
                gamePieceUI.InitPieceUI();
            }

            // 添加或获取NetworkHandPiece组件
            var handPiece = uiObj.GetComponent<NetworkHandPiece>();
            if (handPiece == null)
                handPiece = uiObj.AddComponent<NetworkHandPiece>();

            // 初始化（服务器端）
            if (isServer)
            {
                handPiece.Initialize(data, pieceData.pieceInstanceId);
            }

            handUIPieces[pieceData.pieceInstanceId] = uiObj;
        }
    }

    #endregion

    #region 状态同步

    [Server]
    private void SyncGameState()
    {
        gameStateJson = JsonUtility.ToJson(currentState);
    }

    private void OnGameStateChanged(string oldState, string newState)
    {
        if (isServer) return;

        NetworkGameState newGameState = JsonUtility.FromJson<NetworkGameState>(newState);
        currentState = newGameState;

        UpdateClientBoard(newGameState);
        UpdateClientHand(newGameState);

        // 更新所有玩家的回合状态
        var players = FindObjectsOfType<NetworkPlayerManager>();
        foreach (var player in players)
        {
            if (player.isLocalPlayer)
            {
                player.RpcSetTurn(newGameState.currentPlayerID);
            }
        }
    }

    private void UpdateClientBoard(NetworkGameState newState)
    {
        ClearBoardPieces();

        foreach (var pieceData in newState.GetBoardPieces())
        {
            SpawnPieceOnBoard(pieceData);
        }
    }

    private void ClearBoardPieces()
    {
        foreach (var piece in boardPieces.Values)
        {
            if (piece != null)
                Destroy(piece.gameObject);
        }
        boardPieces.Clear();
    }

    private void ClearAllPieces()
    {
        ClearBoardPieces();

        foreach (var ui in handUIPieces.Values)
        {
            if (ui != null) Destroy(ui);
        }
        handUIPieces.Clear();
    }

    #endregion

    #region 辅助方法

    private ChessPieceData GetPieceDataByType(PieceType type, PieceCamp camp)
    {
        // 这里需要你根据实际情况实现
        // 可以从全局配置或资源管理中查找
        return null;
    }

    private int GetNextPlayer(int currentPlayer)
    {
        if (currentPlayer == currentState.redPlayerID)
            return currentState.blackPlayerID;
        else
            return currentState.redPlayerID;
    }

    [Server]
    private void RecordCapturedPiece(PieceType type, PieceCamp camp)
    {
        // 调用你原有的升变系统
        // PromoteManager.Instance?.RecordLostPiece(...)
    }

    [Server]
    private void CheckGameOver()
    {
        bool redHasGeneral = currentState.allPieces.Any(p =>
            p.isOnBoard && p.camp == 0 && p.pieceType == (int)PieceType.General);
        bool blackHasGeneral = currentState.allPieces.Any(p =>
            p.isOnBoard && p.camp == 1 && p.pieceType == (int)PieceType.General);

        if (!redHasGeneral)
        {
            RpcGameOver((int)PieceCamp.Black);
        }
        else if (!blackHasGeneral)
        {
            RpcGameOver((int)PieceCamp.Red);
        }
    }

    [ClientRpc]
    private void RpcGameOver(int winnerCamp)
    {
        VictoryOrDefeatManager.Instance?.OnGameOver((PieceCamp)winnerCamp);
    }

    #endregion

    #region 公共API

    public bool IsMyTurn(int playerId)
    {
        return playerId == currentState.currentPlayerID;
    }

    public int GetCurrentPlayer() => currentState.currentPlayerID;

    public List<NetworkPieceData> GetMyHandPieces(int playerId)
    {
        return currentState.GetHandPieces(playerId);
    }

    #endregion
}