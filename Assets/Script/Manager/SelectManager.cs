using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SelectManager : MonoBehaviour
{
    public static SelectManager Instance { get; private set; }

    [Header("UI引用")]
    public TextMeshProUGUI currentScoreText;
    [SerializeField] private TextMeshProUGUI squadName;
    //[SerializeField] private TMP_InputField squadNameInput;// 如果用了InputField

    [Header("编队设置")]
    public float maxScore = 8;

    [Header("棋子预制体")]
    public GameObject piecePrefab;

    [Header("棋子生成区域")]
    public Transform selectArea;

    // 当前选择中的棋子
    public Dictionary<ChessPieceData, int> selectPieces = new Dictionary<ChessPieceData, int>();

    private float currentScore = 0;

    [Header("棋子限制配置")]
    [SerializeField]
    private List<ChessPieceData> pieceConfigs = new List<ChessPieceData>();

    // 花费变化时更新UI
    public float MyCurrentScore
    {
        get => currentScore;
        set
        {
            if (currentScore != value)
            {
                currentScore = value;
                UpdateScoreText();
            }
        }
    }

    //事件：棋子添加/移除时触发
    public event System.Action<PieceType, int,bool> OnPieceCountChanged;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            //InitializePieceLimits();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    

    public ChessPieceData GetPieceLimitConfig(PieceType type)
    {
        return pieceConfigs.Find(config => config.pieceType == type);
    }

    public float GetPieceCost(PieceType type)
    {
        var config = GetPieceLimitConfig(type);
        return config != null ? config.positionCost : 1.0f; // 默认花费
    }   

    public int GetPieceMaxCount(PieceType type)
    {
        var config = GetPieceLimitConfig(type);
        return config != null ? config.maxCount : 1; // 默认无限制
    }

    public int GetPieceCount(ChessPieceData pieceData)
    {
        return selectPieces.ContainsKey(pieceData) ? selectPieces[pieceData] : 0;
    }


    //添加棋子
    public void TryAddPiece(ChessPieceData pieceData)
    {
        bool success = AddPiece(pieceData);
        if(success)
        {
            if(pieceData.pieceCamp == PieceCamp.Red)
            {
                GameObject pieceObj = Instantiate(piecePrefab, selectArea);
                TeamPieceManager.Instance.ChoosePieces.Add(pieceObj);
                pieceObj.GetComponent<ChoosePieceUI>().pieceData = pieceData;
                Image pieceImage = pieceObj.GetComponent<Image>();
                if (pieceImage != null)
                {
                    pieceImage.sprite = pieceData.icon;
                }
            }
            else
            {
                //TeamPieceManager.Instance.ChoosePieces.Add(pieceObj);
            }
            
        }
    }


    public bool AddPiece(ChessPieceData pieceData, int amount = 1)
    {
        float cost = GetPieceCost(pieceData.pieceType);
        int maxCount = GetPieceMaxCount(pieceData.pieceType);
        int currentCount = GetPieceCount(pieceData);

        if(currentScore + cost * amount > maxScore)
        {
            Debug.LogWarning("超过最大花费限制");
            OnPieceCountChanged?.Invoke(pieceData.pieceType, currentCount, false);//通知UI添加失败
            return false;
        }

        if(currentCount + amount > maxCount)
        {
            Debug.LogWarning($"超过{pieceData.pieceType}的最大数量限制");
            OnPieceCountChanged?.Invoke(pieceData.pieceType, currentCount, false);//通知UI添加失败
            return false;
        }

        

        if (!selectPieces.ContainsKey(pieceData))
            selectPieces[pieceData] = 0;
        selectPieces[pieceData] += amount;
        if (pieceData.pieceCamp == PieceCamp.Red)
        {
            
            MyCurrentScore += cost * amount;
            //return true;
        }
        

        OnPieceCountChanged?.Invoke(pieceData.pieceType, selectPieces[pieceData], true);//通知UI添加成功
        return true;
    }

    // 移除棋子
    public void TryRemovePiece(ChessPieceData pieceData)
    {
        bool success = RemovePiece(pieceData);
        if(success)
        {
            // 从UI中移除一个棋子对象
            var pieceObj = TeamPieceManager.Instance.ChoosePieces
                .FirstOrDefault(obj => obj.GetComponent<Image>().sprite == pieceData.icon);
            if (pieceObj != null)
            {
                TeamPieceManager.Instance.ChoosePieces.Remove(pieceObj);
                Destroy(pieceObj);
            }
        }
    }


    public bool RemovePiece(ChessPieceData pieceData, int amount = 1)
    {
        if (!selectPieces.ContainsKey(pieceData) || selectPieces[pieceData] < amount)
        {
            return false;
        }

        float cost = GetPieceCost(pieceData.pieceType);
        selectPieces[pieceData] -= amount;
        if (selectPieces[pieceData] <= 0)
        {
            selectPieces.Remove(pieceData);
        }
            

        MyCurrentScore -= cost * amount;
        OnPieceCountChanged?.Invoke(pieceData.pieceType, GetPieceCount(pieceData), true);//通知UI移除成功
        return true;
    }

    private void UpdateScoreText()
    {
        if (currentScoreText != null)
            currentScoreText.text = $"{currentScore}/{maxScore}";
    }

    // ========= 队伍管理相关 ==========

    /// <summary>
    /// 保存或更新队伍
    /// </summary>
    /// <param name="squadName">队伍名称</param>
    /// <param name="existingSquadId">要更新的队伍ID（如果为null则创建新队伍）</param>
    /// <returns>保存的队伍</returns>
    public bool SaveCurrentSquad(string newName = null)
    {
        if (selectPieces.Count == 0)
        {
            ClearCurrentSquad();
        }

        Squad currentSquad = SquadManager.Instance.GetCurrentSquad();
        if (currentSquad == null)
        {
            return false;
        }

        // 转换为 List<PieceStack>
        List<PieceStack> stacks = selectPieces
            .Where(kvp => kvp.Value > 0)
            .Select(kvp => new PieceStack(kvp.Key, kvp.Value))
            .ToList();

        // 更新已有队伍
        currentSquad.pieces = stacks;
        currentSquad.totalCost = currentScore;

        /*if(!string.IsNullOrEmpty(squadNameInput.text))
        {
            currentSquad.squadName = squadNameInput.text;
        }*/

        bool success = SquadManager.Instance.UpdateSquad(currentSquad);

        if (success)
        {
            Debug.Log($"更新队伍: {currentSquad.squadName} (ID: {currentSquad.squadId}), 费用: {currentSquad.totalCost}, 棋子数: {stacks.Count}种");
            return true;
        }

        return success;
    }

    public bool SwitchToNextSquad()
    {
        //先保存当前队伍
        SaveCurrentSquad();

        bool switched = SquadManager.Instance.NextSquad();

        if(switched)
        {
            LoadCurrentSquadToSelection();
        }
        return switched;
    }

    public bool SwitchToLastSquad()
    {
        //先保存当前队伍
        SaveCurrentSquad();
        bool switched = SquadManager.Instance.LastSquad();
        if (switched)
        {
            LoadCurrentSquadToSelection();
        }
        return switched;
    }

    public void LoadCurrentSquadToSelection()
    {
        Squad currentSquad = SquadManager.Instance.GetCurrentSquad();
        if (currentSquad != null)
        {
            ClearSelection();
            LoadSquadToSelection(currentSquad);
        }
    }

    public void ClearCurrentSquad()
    {
        Squad currentSquad = SquadManager.Instance.GetCurrentSquad();
        if (currentSquad != null)
        {
            SquadManager.Instance.ClearSquad(currentSquad.squadId);
            ClearSelection();
        }
    }

    /// <summary>
    /// 清空当前选择
    /// </summary>
    public void ClearSelection()
    {
        foreach (var pieceObj in TeamPieceManager.Instance.ChoosePieces)
        {
            Destroy(pieceObj);
        }
        TeamPieceManager.Instance.ChoosePieces.Clear();
        selectPieces.Clear();
        MyCurrentScore = 0;
    }

    /// <summary>
    /// 加载队伍到当前选择（编辑已有队伍）
    /// </summary>
    public void LoadSquadToSelection(Squad squad)
    {
        Debug.Log($"加载队伍: {squad.squadName}");
        ClearSelection();

        foreach (var stack in squad.pieces)
        {
            for (int i = 0; i < stack.count; i++)
            {
                TryAddPiece(stack.pieceData);
                //AddPiece(stack.type);
            }
        }  
    }

    public bool CanAddPiece(ChessPieceData pieceData)
    {
        float cost = GetPieceCost(pieceData.pieceType);
        int maxCount = GetPieceMaxCount(pieceData.pieceType);
        int currentCount = GetPieceCount(pieceData);
        
        return currentScore + cost <= maxScore && currentCount <= maxCount;
    }

    

    public float GetRemainingScore()
    {
        return maxScore - currentScore;
    }
}