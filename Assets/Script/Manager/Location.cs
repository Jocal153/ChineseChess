using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Location : MonoBehaviour
{
    public static Location Instance { get; private set; }

    // 定位点列表
    public List<GameObject> locatedPoints = new List<GameObject>();

    // 选中的棋子
    public GameObject currentPiece;

    // 新增：网络组件引用
    private NetworkPlayerManager localPlayer;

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
        // 查找本地玩家
        FindLocalPlayer();

        // 确保有 LocatedPointManager 组件
        if (GetComponent<LocatedPointManager>() == null)
        {
            gameObject.AddComponent<LocatedPointManager>();
        }
    }

    private void FindLocalPlayer()
    {
        foreach (var player in FindObjectsOfType<NetworkPlayerManager>())
        {
            if (player.isLocalPlayer)
            {
                localPlayer = player;
                break;
            }
        }
    }

    private void Update()
    {
        // 修改点1：右键清除定位点
        if (Input.GetMouseButton(1))
        {
            ClearAllPoints();

            // 同时通知NetworkPlayerManager取消选中状态
            if (localPlayer == null)
                FindLocalPlayer();

            if (localPlayer != null)
            {
                localPlayer.CancelSelection();                 
            }
        }
    }

    // 修改点2：添加清除所有定位点的方法
    public void ClearAllPoints()
    {
        foreach (var point in locatedPoints)
        {
            if (point != null)
                Destroy(point);
        }
        locatedPoints.Clear();
    }

    // 修改点3：添加移除指定定位点的方法
    public void RemovePoint(GameObject point)
    {
        if (locatedPoints.Contains(point))
        {
            locatedPoints.Remove(point);
            if (point != null)
                Destroy(point);
        }
    }

    // 修改点4：添加获取所有定位点的方法
    public List<GameObject> GetAllPoints()
    {
        return new List<GameObject>(locatedPoints);
    }

    // 修改点5：添加检查是否有定位点的方法
    public bool HasPoints()
    {
        return locatedPoints.Count > 0;
    }

    // 修改点6：添加根据网格位置查找定位点的方法
    public GameObject FindPointAtGridPosition(Vector2Int gridPos)
    {
        foreach (var point in locatedPoints)
        {
            if (point == null) continue;

            LocatedPoint lp = point.GetComponent<LocatedPoint>();
            if (lp != null && lp.gridPosition == gridPos)
            {
                return point;
            }
        }
        return null;
    }

    private void OnDestroy()
    {
        ClearAllPoints();
    }
}