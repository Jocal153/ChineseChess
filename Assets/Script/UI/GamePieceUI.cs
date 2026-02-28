using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class GamePieceUI : MonoBehaviour, IPointerClickHandler,IPointerEnterHandler, IPointerExitHandler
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
    //[SerializeField]
    //private List<GameObject> arrows;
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
    private void Start()
    {
        image = GetComponent<Image>();
        originalColor = image.color;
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

    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.button == PointerEventData.InputButton.Left)
        {
            PieceManager.Instance.currentPiece = pieceData;
            //SpawnPieceAtGridPosition();
            Location.Instance.currentPiece = this.gameObject;
            ShowAllPosition();
            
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
        //清除之前的路标
        foreach (GameObject point in DirectPointManager.Instance.directPoints)
        {
            Destroy(point);
        }
        foreach (GameObject point in Location.Instance.locatedPoints)
        {
            Destroy(point);
        }
        
            //Destroy(arrows);
        if (PlayerRegister.Instance.Players[TurnManager.Instance.currentPlayerID].playerCamp == PieceCamp.Red)
        {
            Vector2Int pos;
            int i = 4;
            if (pieceData.pieceType == PieceType.Soldier)
            {
                i = i + 2;
            }
            else if (pieceData.pieceType == PieceType.Horse)
            {
                i++;
            }
            
            for (int x = 0; x < 9; x++)
            {
                for (int y = 0; y < i; y++)
                {
                    pos = new Vector2Int(x, y);
                    
                    if (PieceManager.Instance.IsPositionOccupied(pos))
                    {
                        continue;
                    }
                    // 将网格坐标转换为世界坐标
                    Vector2 worldPos1 = boardGrid.GridToWorldPosition(x, y);

                    // 创建到正确的位置
                    GameObject directPoint = Instantiate(
                        locatedPointPrefab,
                        new Vector3(worldPos1.x, worldPos1.y, -0.7f),
                        Quaternion.identity,
                        boardGrid.transform);
                    //Debug.Log($"显示路标在位置: {pos}");
                    directPoint.GetComponent<LocatedPoint>().gridPosition = pos;
                    Location.Instance.locatedPoints.Add(directPoint);
                }
            }
            Vector2 worldPos2 = boardGrid.GridToWorldPosition(0, i - 1);
            Location.Instance.locatedPoints.Add(Instantiate(upArrowPrefab, new Vector3(worldPos2.x - 0.7f,worldPos2.y,-0.7f),Quaternion.identity,boardGrid.transform));
            worldPos2 = boardGrid.GridToWorldPosition(0, 0);
            Location.Instance.locatedPoints.Add(Instantiate(downArrowPrefab, new Vector3(worldPos2.x - 0.7f,worldPos2.y,-0.7f),Quaternion.identity,boardGrid.transform));
        }
        else
        {
            Vector2Int pos;
            int i = 6;
            if (pieceData.pieceType == PieceType.Soldier)
            {
                i = i - 2;
            }
            else if (pieceData.pieceType == PieceType.Horse)
            {
                i--;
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
                    // 将网格坐标转换为世界坐标
                    Vector2 worldPos = boardGrid.GridToWorldPosition(x, y);

                    // 创建到正确的位置
                    GameObject directPoint = Instantiate(
                        locatedPointPrefab,
                        new Vector3(worldPos.x, worldPos.y, -0.7f),
                        Quaternion.identity,
                        boardGrid.transform);
                    Debug.Log($"显示路标在位置: {pos}");
                    directPoint.GetComponent<LocatedPoint>().gridPosition = pos;
                    Location.Instance.locatedPoints.Add(directPoint);
                }
            }
        }
    }
}