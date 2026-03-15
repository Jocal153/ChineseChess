using UnityEngine;
using Mirror;

public class ChessBoardSetup : MonoBehaviour
{
    [Header("边框设置")]
    [Tooltip("棋盘边框宽度")]
    public float borderWidth = 0.5f;

    [Header("预制体引用")]
    public GameObject boardVisualPrefab;
    public GameObject boardGridPrefab;

    [Header("棋盘设置")]
    public Sprite boardSprite;
    public Material boardMaterial;

    [Header("网格配置")]
    public GridConfig gridConfig = new GridConfig();

    [Header("自动设置选项")]
    public bool autoSetupOnStart = true;
    public bool autoAdjustCamera = true;

    private ChessBoardVisual boardVisual;
    private BoardGrid boardGrid;

    private void Start()
    {
        // 如果是网络模式，不自动生成（由 NetworkGameManager 控制）
        if (NetworkServer.active || NetworkClient.active)
        {
            Debug.Log("网络模式下，等待服务器生成棋盘");
            return;
        }

        if (autoSetupOnStart)
        {
            SetupCompleteBoard();
        }
    }

    // 供 NetworkGameManager 调用的方法
    public void SetupBoardForNetwork()
    {
        Debug.Log("NetworkGameManager 调用：生成棋盘");
        SetupCompleteBoard();
    }

    [ContextMenu("设置完整棋盘")]
    public void SetupCompleteBoard()
    {
        CreateBoardVisual();
        CreateBoardGrid();

        if (autoAdjustCamera)
        {
            AdjustCamera();
        }

        Debug.Log("棋盘设置完成");
    }

    private void CreateBoardVisual()
    {
        // 查找或创建棋盘视觉
        boardVisual = GetComponentInChildren<ChessBoardVisual>();
        if (boardVisual == null)
        {
            GameObject visualObj = boardVisualPrefab != null ?
                Instantiate(boardVisualPrefab, transform) :
                new GameObject("ChessBoardVisual");

            visualObj.transform.SetParent(transform);

            boardVisual = visualObj.GetComponent<ChessBoardVisual>();
            if (boardVisual == null)
                boardVisual = visualObj.AddComponent<ChessBoardVisual>();
        }

        // 计算逻辑尺寸
        float logicalWidth = (gridConfig.columns - 1) * gridConfig.spacing;
        float logicalHeight = (gridConfig.rows - 1) * gridConfig.spacing;

        // 初始化视觉
        boardVisual.boardSprite = boardSprite;
        boardVisual.boardMaterial = boardMaterial;
        boardVisual.borderWidth = borderWidth;
        boardVisual.InitializeVisual(logicalWidth, logicalHeight);
    }

    private void CreateBoardGrid()
    {
        // 查找或创建棋盘网格
        boardGrid = GetComponentInChildren<BoardGrid>();
        if (boardGrid == null)
        {
            GameObject gridObj = boardGridPrefab != null ?
                Instantiate(boardGridPrefab, transform) :
                new GameObject("BoardGrid");

            gridObj.transform.SetParent(transform);

            boardGrid = gridObj.GetComponent<BoardGrid>();
            if (boardGrid == null)
                boardGrid = gridObj.AddComponent<BoardGrid>();
        }

        // 设置配置
        boardGrid.config = gridConfig;
        boardGrid.config.borderOffset = borderWidth;
        boardGrid.boardVisual = boardVisual;
        boardGrid.InitializeGrid();
    }

    private void AdjustCamera()
    {
        BoardCameraController cameraController = FindObjectOfType<BoardCameraController>();
        if (cameraController == null)
        {
            Camera mainCamera = Camera.main;
            if (mainCamera != null)
            {
                cameraController = mainCamera.gameObject.AddComponent<BoardCameraController>();
            }
            else
            {
                Debug.LogWarning("找不到主相机，无法添加相机控制器");
                return;
            }
        }

        cameraController.AutoAdjustCamera();
    }

    // 获取组件
    public ChessBoardVisual GetBoardVisual() => boardVisual;
    public BoardGrid GetBoardGrid() => boardGrid;
}