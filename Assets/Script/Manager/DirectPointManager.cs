using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DirectPointManager : MonoBehaviour
{
    public static DirectPointManager Instance { get; private set; }

    // 路标列表
    public List<GameObject> directPoints = new List<GameObject>();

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
        // 修改点1：右键清除路标，但需要检查是否是自己的回合
        if (Input.GetMouseButton(1))
        {
            // 只有在自己的回合才能清除（可选）
            if (localPlayer == null)
            {
                FindLocalPlayer();
            }

            // 不管是不是自己的回合，都允许清除路标（只是UI操作）
            ClearAllPoints();
        }
    }

    // 修改点2：添加清除所有路标的方法
    public void ClearAllPoints()
    {
        foreach (var point in directPoints)
        {
            if (point != null)
                Destroy(point);
        }
        directPoints.Clear();
    }

    // 修改点3：添加移除指定路标的方法
    public void RemovePoint(GameObject point)
    {
        if (directPoints.Contains(point))
        {
            directPoints.Remove(point);
            if (point != null)
                Destroy(point);
        }
    }

    // 修改点4：添加获取所有路标的方法
    public List<GameObject> GetAllPoints()
    {
        return new List<GameObject>(directPoints);
    }

    // 修改点5：添加检查是否有路标的方法
    public bool HasPoints()
    {
        return directPoints.Count > 0;
    }

    // 修改点6：添加根据网格位置查找路标的方法（可选）
    public GameObject FindPointAtGridPosition(Vector2Int gridPos)
    {
        foreach (var point in directPoints)
        {
            if (point == null) continue;

            DirectPoints dp = point.GetComponent<DirectPoints>();
            if (dp != null && dp.gridPosition == gridPos)
            {
                return point;
            }
        }
        return null;
    }

    private void OnDestroy()
    {
        // 清理时确保销毁所有路标
        ClearAllPoints();
    }
}