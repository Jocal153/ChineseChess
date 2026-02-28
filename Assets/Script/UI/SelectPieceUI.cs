using Mirror.BouncyCastle.Asn1.Cmp;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Jobs;
using UnityEngine.UI;

public class SelectPieceUI : MonoBehaviour, IPointerClickHandler, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField]
    private GameObject piecePrefab;

    [SerializeField]
    private ChessPieceData redPieceData;

    [SerializeField]
    private ChessPieceData blackPieceData;

    [SerializeField]
    private GameObject tooltipPrefab;

    //public RectTransform selectArea;


    private Image image;
    private GameObject currentTooltip;
    private TextMeshProUGUI countText;

    //public float maxScore = 8;
    private void Start()
    {
        image = GetComponent<Image>();
        Transform countTextTramsform = transform.Find("Count");
        if (countTextTramsform != null)
        {
            countText = countTextTramsform.GetComponent<TextMeshProUGUI>();
        }
        //UpdateUIState();

        //SelectManager.Instance.OnPieceCountChanged += OnPieceCountChanged;
    }

    private void OnDestroy()
    {
        if (SelectManager.Instance != null)
        {
            //SelectManager.Instance.OnPieceCountChanged -= OnPieceCountChanged;
        }
        if (currentTooltip != null)
        {
            Destroy(currentTooltip);
        }
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.button == PointerEventData.InputButton.Left)
        {

            TryAddPiece();
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        //throw new System.NotImplementedException();
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        //throw new System.NotImplementedException();
    }

    private void TryAddPiece()
    {
        if (!SelectManager.Instance.CanAddPiece(redPieceData))
        {

            return;
        }

        
        SelectManager.Instance.TryAddPiece(redPieceData);
        SelectManager.Instance.TryAddPiece(blackPieceData);

    }

}
