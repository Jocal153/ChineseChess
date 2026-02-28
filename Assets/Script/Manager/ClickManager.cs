using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ClickManager : MonoBehaviour
{
    public static ClickManager Instance { get; private set; }
    private ChessPiece selectedPiece;
    private Camera mainCamera;

    [Header("射线检测相关设置")]
    [SerializeField] private LayerMask clickableLayerMask;
    [SerializeField] private float maxRayDistance = 100f;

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


    
    private void SelectPiece(ChessPiece piece)
    {
        selectedPiece = piece;
        //Highlight possible moves
        //BoardManager.Instance.ShowPossibleMoves(piece);
    }

    private void DeselectPiece()
    {
        selectedPiece = null;
        //Clear highlights
        //BoardManager.Instance.ClearHighlights();
    }
}
