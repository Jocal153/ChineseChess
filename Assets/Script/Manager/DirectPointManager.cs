using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DirectPointManager : MonoBehaviour
{
    public static DirectPointManager Instance { get; private set; }

    //路标列表
    public List<GameObject> directPoints = new List<GameObject>();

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
            foreach (var point in directPoints)
            {
                Destroy(point);
            }
        }
    }
}
