using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

/// <summary>
/// Egy figurát reprezentáló UI elem a vásárlás tábláján.
/// Drag-and-drop mozgatást támogat (UR-B-APT-4).
/// </summary>
[RequireComponent(typeof(CanvasGroup))]
public class BoardPiece : MonoBehaviour,
    IBeginDragHandler, IDragHandler, IEndDragHandler
{
    public ChessPieceData pieceData;

    private PurchaseBoardUI _boardUI;
    private RectTransform _rt;
    private Canvas _canvas;
    private Transform _originalParent;
    private int _originalSiblingIndex;
    private Vector2 _originalAnchoredPos;

    public void Init(PurchaseBoardUI boardUI, ChessPieceData data)
    {
        _boardUI  = boardUI;
        _rt       = GetComponent<RectTransform>();
        _canvas   = GetComponentInParent<Canvas>();
        pieceData = data;
    }

    public void OnBeginDrag(PointerEventData e)
    {
        _originalParent       = transform.parent;
        _originalSiblingIndex = transform.GetSiblingIndex();
        _originalAnchoredPos  = _rt.anchoredPosition;
        transform.SetParent(_canvas.transform, true);
        GetComponent<CanvasGroup>().blocksRaycasts = false;
    }

    public void OnDrag(PointerEventData e)
    {
        _rt.anchoredPosition += e.delta / _canvas.scaleFactor;
    }

    public void OnEndDrag(PointerEventData e)
    {
        GetComponent<CanvasGroup>().blocksRaycasts = true;
        transform.SetParent(_originalParent, true);
        transform.SetSiblingIndex(_originalSiblingIndex);
        _rt.anchoredPosition = _originalAnchoredPos;
        _boardUI?.OnPieceDragEnd(pieceData.col, pieceData.row, e);
    }
}
