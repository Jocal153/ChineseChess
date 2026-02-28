using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DirectPoints : MonoBehaviour
{
    [SerializeField] Sprite blackPoint;
    [SerializeField] Sprite redPoint;
    private SpriteRenderer spriteRenderer;
    private Color originalColor;
    private Transform piece;

    public Vector2Int gridPosition;
    //private BoardGrid boardGrid;
    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        spriteRenderer.sprite = PlayerRegister.Instance.Players[TurnManager.Instance.currentPlayerID].playerCamp == PieceCamp.Red ? redPoint : blackPoint;
        originalColor = spriteRenderer.color;
        //boardGrid = FindObjectOfType<BoardGrid>();
    }
    private void Start()
    {
        piece = transform.parent;
    }
    private void OnMouseEnter()
    {
        
        Color newColor = new Color(originalColor.r,originalColor.g,originalColor.b,1f);
        spriteRenderer.color = newColor;
    }

    private void OnMouseExit()
    {
        spriteRenderer.color = originalColor;
    }

    private void OnMouseDown()
    {

        //Transform piece = GetComponentInParent<Transform>();
        //piece.position = transform.position;
        PieceManager.Instance.MovePiece(piece.GetComponent<ChessPiece>(), gridPosition);
        TurnManager.Instance.NextTurn();
        foreach (var point in DirectPointManager.Instance.directPoints)
        {
            Destroy(point);
        }
    }
}
