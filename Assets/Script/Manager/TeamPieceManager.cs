using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TeamPieceManager : MonoBehaviour
{
    public static TeamPieceManager Instance { get; private set; }

    public List<GameObject> ChoosePieces = new List<GameObject>();

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
}
