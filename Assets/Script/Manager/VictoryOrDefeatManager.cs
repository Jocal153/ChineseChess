using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class VictoryOrDefeatManager : MonoBehaviour
{
    public static VictoryOrDefeatManager Instance { get; private set; }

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

    public void OnGameOver(PieceCamp pieceCamp)
    {
        if(pieceCamp == PieceCamp.Red)
        {
            Debug.Log("Red wins!");
        }
        else if(pieceCamp == PieceCamp.Black)
        {
            Debug.Log("Black wins!");
        }
    }
}
