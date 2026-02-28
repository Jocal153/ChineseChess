using Mirror.BouncyCastle.Asn1.Cmp;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class SquadManager : MonoBehaviour
{
    public static SquadManager Instance { get; private set; }

    // 所有保存的队伍
    public Dictionary<string, Squad> squads = new Dictionary<string, Squad>();

    
    // 当前使用的队伍ID
    public string currentSquadId{get;private set; }

    [Header("调试")]
    [SerializeField] private List<Squad> debugSquads = new List<Squad>();

    [Header("队伍设置")]
    [SerializeField] private int maxSquads = 4;
    [SerializeField] private string[] defaultSquadNames = new string[] { "队伍一", "队伍二", "队伍三", "队伍四" };
    
    public event System.Action<Squad> OnCurrentSquadChanged;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            InitializeDefaultSquads();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void InitializeDefaultSquads()
    {
        //LoadSquads();

        for(int i = squads.Count; i < maxSquads; i++)
        {
            string squadName = (i < defaultSquadNames.Length) ? defaultSquadNames[i] : $"队伍 {i + 1}";
            CreateEmptySquad(squadName);
        }

        if(squads.Count > 0)
        {
            var firstSquad = squads.Values.First();
            currentSquadId = firstSquad.squadId;
        }

        UpdateDebugList();
        //SaveSquads();
    }

    private void CreateEmptySquad(string squadName)
    {
        Squad emptySquad = new Squad
        {
            squadName = squadName,
            pieces = new List<PieceStack>(),
            totalCost = 0f
        };

        squads[emptySquad.squadId] = emptySquad;
        Debug.Log($"创建默认队伍: {squadName}");
    }

    public List<Squad> GetAllSquadOrdered()
    {
        return squads.Values.OrderBy(s =>
        {
            int index = System.Array.IndexOf(defaultSquadNames, s.squadName);
            return index >= 0 ? index : int.MaxValue;
        }).ThenBy(s => s.squadName).ToList();
    }
    // 添加队伍
    public bool UpdateSquad(Squad squad)
    {
        if (squad == null || string.IsNullOrEmpty(squad.squadId))
        {
            Debug.LogWarning("无效的队伍数据");
            return false;
        }

        if(!squads.ContainsKey(squad.squadId))
        {
            Debug.LogWarning("队伍不存在");
            return false;
        }

        squads[squad.squadId] = squad;
        UpdateDebugList();
        //SaveSquads();
        return true;
    }

    // 获取队伍
    public Squad GetSquad(string id) => squads.GetValueOrDefault(id);

    public Squad GetCurrentSquad()
    {

        if(string.IsNullOrEmpty(currentSquadId))
            return null;
        Debug.Log($"获取当前队伍: {currentSquadId}");
        return GetSquad(currentSquadId);
    }
    // 设置当前使用
    public void SetCurrentSquad(string id)
    {
        if (squads.ContainsKey(id))
        {
            currentSquadId = id;
            Debug.Log($"当前队伍: {squads[id].squadName}");
            OnCurrentSquadChanged?.Invoke(squads[id]);
        }
    }

   
    // 获取所有队伍（UI列表用）
    public List<Squad> GetAllSquads() => squads.Values.ToList();

    public int GetSquadCount() => squads.Count;

    public int GetMaxSquadCount() => maxSquads;

    public bool NextSquad()
    {
        var orderedSquads = GetAllSquadOrdered();
        if(orderedSquads.Count == 0)
        {
            return false;
        }

        int currentIndex = GetCurrentSquadIndex();
        if(currentIndex == -1)
        {
            return false;
        }

        SetCurrentSquad(orderedSquads[currentIndex + 1].squadId);
        return true;
    }

    public bool LastSquad()
    {
        var orderedSquads = GetAllSquadOrdered();
        if(orderedSquads.Count == 0)
        {
            return false;
        }

        int currentIndex = GetCurrentSquadIndex();
        if(currentIndex == -1)
        {
            return false;
        }

        if(currentIndex <= 0)
        {
            return false;
        }

        SetCurrentSquad(orderedSquads[currentIndex - 1].squadId);
        return true;
    }

    public int GetCurrentSquadIndex()
    {
        if (string.IsNullOrEmpty(currentSquadId))
        {
            return -1;
        }
        var orderedSquads = GetAllSquadOrdered();
        for(int i = 0; i < orderedSquads.Count; i++)
        {
            if(orderedSquads[i].squadId == currentSquadId)
            {
                return i;
            }
        }
        return -1;
    }

    public bool CanLastSquad()
    {
        var orderedSquads = GetAllSquadOrdered();
        if(orderedSquads.Count == 0)
        {
            return false;
        }

        int currentIndex = GetCurrentSquadIndex();
        return currentIndex > 0 && currentIndex != -1;
    }

    public bool CanNextSquad()
    {
        var orderedSquads = GetAllSquadOrdered();
        if(orderedSquads.Count == 0)
        {
            return false;
        }
        int currentIndex = GetCurrentSquadIndex();
        return currentIndex < orderedSquads.Count - 1 && currentIndex != -1;
    }
    //清空指定队伍
    public void ClearSquad(string squadId)
    {
        if(squads.ContainsKey(squadId))
        {
            squads[squadId].pieces.Clear();
            squads[squadId].totalCost = 0f;
            UpdateDebugList();
            //SaveSquads();
        }
    }

    public int GetTotalSquadCount()
    {
        return squads.Count;
    }

    // 保存到本地
    [ContextMenu("保存队伍")]
    public void SaveSquads()
    {
        SquadList wrapper = new SquadList(squads.Values);
        string json = JsonUtility.ToJson(wrapper);
        PlayerPrefs.SetString("SavedSquads", json);
        PlayerPrefs.Save();
        Debug.Log($"保存了 {squads.Count} 支队伍");
    }

    // 从本地加载
    [ContextMenu("加载队伍")]
    public void LoadSquads()
    {
        string json = PlayerPrefs.GetString("SavedSquads", "");
        if (string.IsNullOrEmpty(json)) return;

        SquadList wrapper = JsonUtility.FromJson<SquadList>(json);
        if (wrapper?.squads != null)
        {
            squads = wrapper.squads.ToDictionary(s => s.squadId, s => s);
            UpdateDebugList();
            Debug.Log($"加载了 {squads.Count} 支队伍");
        }
    }

    private void UpdateDebugList()
    {
        debugSquads = squads.Values.ToList();
    }
}

// 序列化包装类
[System.Serializable]
public class SquadList
{
    public List<Squad> squads;
    public SquadList(IEnumerable<Squad> items) => squads = new List<Squad>(items);
}