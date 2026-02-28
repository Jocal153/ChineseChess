using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Location : MonoBehaviour
{
    public static Location Instance { get; private set; }

    //路标列表
    public List<GameObject> locatedPoints = new List<GameObject>();

    //选中的棋子
    public GameObject currentPiece;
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

    private void Update()
    {
        if (Input.GetMouseButton(1))
        {
            foreach (var point in locatedPoints)
            {
                Destroy(point);
            }
        }
    }
}
