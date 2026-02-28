// ChessBoardSetup.cs
using UnityEngine;

public class ChessBoardSetup : MonoBehaviour
{
    [Header("边框配置")]
    [Tooltip("棋盘边框宽度")]
    public float borderWidth = 0.5f;
    [Header("预制体引用")]
    public GameObject boardVisualPrefab;
    public GameObject boardGridPrefab;

    [Header("棋盘配置")]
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
        if (autoSetupOnStart)
        {
            SetupCompleteBoard();
        }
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
        // 创建或获取棋盘视觉
        boardVisual = FindObjectOfType<ChessBoardVisual>();
        if (boardVisual == null)
        {
            GameObject visualObj = boardVisualPrefab != null ?
                Instantiate(boardVisualPrefab) :
                new GameObject("ChessBoardVisual");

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
        boardVisual.borderWidth = borderWidth; // 设置边框宽度
        boardVisual.InitializeVisual(logicalWidth, logicalHeight);
    }

    private void CreateBoardGrid()
    {
        // 创建或获取逻辑网格
        boardGrid = FindObjectOfType<BoardGrid>();
        if (boardGrid == null)
        {
            GameObject gridObj = boardGridPrefab != null ?
                Instantiate(boardGridPrefab) :
                new GameObject("BoardGrid");

            boardGrid = gridObj.GetComponent<BoardGrid>();
            if (boardGrid == null)
                boardGrid = gridObj.AddComponent<BoardGrid>();
        }

        // 设置配置和引用
        boardGrid.config = gridConfig;
        boardGrid.config.borderOffset = borderWidth; // 同步边框偏移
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
                Debug.LogWarning("未找到主相机，无法创建相机控制器");
                return;
            }
        }

        cameraController.AutoAdjustCamera();
    }

    // 获取组件引用（用于其他脚本）
    public ChessBoardVisual GetBoardVisual() => boardVisual;
    public BoardGrid GetBoardGrid() => boardGrid;
}