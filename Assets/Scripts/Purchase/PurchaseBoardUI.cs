using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;

/// <summary>
/// Aktuális figurák tábla (8x8 sakktábla).
/// UR-B-APT-1..6: figurák megjelenítése, drag-drop pozíció csere,
/// érvénytelen pozíció visszaállítása (3. sortól előrébb nem mehet).
/// </summary>
public class PurchaseBoardUI : MonoBehaviour
{
    // 8x8 grid of cell GameObjects
    private GameObject[,] cells = new GameObject[8, 8];
    // Which piece is on each cell (null = empty)
    private ChessPieceData[,] board = new ChessPieceData[8, 8];
    // The UI token on each cell
    private GameObject[,] pieceTokens = new GameObject[8, 8];

    private RectTransform boardRT;

    // Sell zone: ha a figura ide kerül drag-gel, eladás történik
    private RectTransform _sellZoneRT;
    private System.Action<int, int> _onSellPiece;

    // Colors
    private static readonly Color LightCell = new Color(0.93f, 0.85f, 0.70f);
    private static readonly Color DarkCell  = new Color(0.46f, 0.29f, 0.16f);
    private static readonly Color HighlightColor = new Color(0.2f, 0.8f, 0.3f, 0.6f);

    public void Init(RectTransform parent)
    {
        boardRT = GetComponent<RectTransform>();
        if (boardRT == null) boardRT = gameObject.AddComponent<RectTransform>();

        boardRT.SetParent(parent, false);
        boardRT.anchorMin = new Vector2(0, 0);
        boardRT.anchorMax = new Vector2(1, 1);
        boardRT.offsetMin = Vector2.zero;
        boardRT.offsetMax = Vector2.zero;

        BuildGrid();
    }

    private void BuildGrid()
    {
        for (int row = 0; row < 8; row++)
        {
            for (int col = 0; col < 8; col++)
            {
                int r = row, c = col;

                // Outer black container (border)
                var cell = new GameObject($"Cell_{col}_{row}", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
                cell.transform.SetParent(transform, false);

                var rt = cell.GetComponent<RectTransform>();
                rt.anchorMin = new Vector2(col / 8f, row / 8f);
                rt.anchorMax = new Vector2((col + 1) / 8f, (row + 1) / 8f);
                rt.offsetMin = Vector2.zero;
                rt.offsetMax = Vector2.zero;
                cell.GetComponent<Image>().color = Color.black;

                // Inner colored square (2px border inset)
                var innerGO = new GameObject("Inner", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
                innerGO.transform.SetParent(cell.transform, false);
                var innerRT = innerGO.GetComponent<RectTransform>();
                innerRT.anchorMin = Vector2.zero;
                innerRT.anchorMax = Vector2.one;
                innerRT.offsetMin = new Vector2(2f, 2f);
                innerRT.offsetMax = new Vector2(-2f, -2f);
                innerGO.GetComponent<Image>().color = ((col + row) % 2 == 0) ? DarkCell : LightCell;

                // Drop target
                var drop = cell.AddComponent<CellDropTarget>();
                drop.Init(c, r, this);

                cells[col, row] = cell;
            }
        }
    }

    // ── Public API ─────────────────────────────────────────────────────────

    /// <summary>Beállítja az eladási zónát (piac panel) és a callback-et.</summary>
    public void SetSellZone(RectTransform sellZone, System.Action<int, int> onSell)
    {
        _sellZoneRT = sellZone;
        _onSellPiece = onSell;
    }

    /// <summary>Visszaadja a figurát a megadott pozícióról (null ha üres).</summary>
    public ChessPieceData GetPieceAt(int col, int row)
    {
        if (col < 0 || col >= 8 || row < 0 || row >= 8) return null;
        return board[col, row];
    }

    /// <summary>Lerak egy figurát a táblán a legelső szabad helyre (belülről jobbra és lenntről felfele). UR-B-PL-7</summary>
    public bool PlacePieceAtFirstEmpty(ChessPieceData piece)
    {
        for (int row = 0; row <= 1; row++)
        {
            for (int col = 0; col < 8; col++)
            {
                if (board[col, row] == null)
                {
                    PlacePiece(piece, col, row);
                    return true;
                }
            }
        }
        return false;
    }

    public void PlacePiece(ChessPieceData piece, int col, int row)
    {
        piece.col = col;
        piece.row = row;
        board[col, row] = piece;
        RefreshToken(col, row);
    }

    public void RemovePiece(int col, int row)
    {
        if (board[col, row] != null)
        {
            board[col, row].col = -1;
            board[col, row].row = -1;
            board[col, row] = null;
        }
        if (pieceTokens[col, row] != null)
        {
            Destroy(pieceTokens[col, row]);
            pieceTokens[col, row] = null;
        }
    }

    /// <summary>
    /// Cserél két cellát. UR-B-APT-5.
    /// Ha az célpozíció sor >= 2, visszaállít. UR-B-APT-6.
    /// </summary>
    public void TryMovePiece(int fromCol, int fromRow, int toCol, int toRow)
    {
        // UR-B-APT-6: nem mehet a 3. sortól (index 2) előrébb
        if (toRow >= 2)
        {
            RefreshToken(fromCol, fromRow);
            return;
        }

        var movingPiece = board[fromCol, fromRow];
        if (movingPiece == null) return;

        var targetPiece = board[toCol, toRow];

        if (targetPiece != null)
        {
            // UR-B-APT-5: csere
            board[fromCol, fromRow] = targetPiece;
            targetPiece.col = fromCol;
            targetPiece.row = fromRow;

            board[toCol, toRow] = movingPiece;
            movingPiece.col = toCol;
            movingPiece.row = toRow;

            RefreshToken(fromCol, fromRow);
            RefreshToken(toCol, toRow);
        }
        else
        {
            board[fromCol, fromRow] = null;
            board[toCol, toRow] = movingPiece;
            movingPiece.col = toCol;
            movingPiece.row = toRow;

            if (pieceTokens[fromCol, fromRow] != null)
            {
                Destroy(pieceTokens[fromCol, fromRow]);
                pieceTokens[fromCol, fromRow] = null;
            }
            RefreshToken(toCol, toRow);
        }
    }

    /// <summary>Első két sor teli? UR-B-PL-6</summary>
    public bool IsFirstTwoRowsFull()
    {
        for (int row = 0; row <= 1; row++)
            for (int col = 0; col < 8; col++)
                if (board[col, row] == null) return false;
        return true;
    }

    /// <summary>BoardPiece drag végén hívódik meg – átadja a drop pozíciót.</summary>
public void OnPieceDragEnd(int fromCol, int fromRow, PointerEventData e)
    {
        // Eladási zóna ellenőrzése (piac panelre húzás)
        if (_sellZoneRT != null && _onSellPiece != null)
        {
            if (RectTransformUtility.RectangleContainsScreenPoint(_sellZoneRT, e.position, e.pressEventCamera))
            {
                var piece = board[fromCol, fromRow];
                if (piece != null && piece.type != PieceType.Kiraly)
                {
                    _onSellPiece(fromCol, fromRow);
                    return;
                }
                // Király: visszaállítás
                RefreshToken(fromCol, fromRow);
                return;
            }
        }

        for (int row = 0; row < 8; row++)
        {
            for (int col = 0; col < 8; col++)
            {
                var cell = cells[col, row];
                if (cell == null) continue;
                var cellRT = cell.GetComponent<RectTransform>();
                if (RectTransformUtility.RectangleContainsScreenPoint(cellRT, e.position, e.pressEventCamera))
                {
                    TryMovePiece(fromCol, fromRow, col, row);
                    return;
                }
            }
        }
        // Nem talalt celat: RefreshToken visszaallitja az eredeti poziciot
        RefreshToken(fromCol, fromRow);
    }

    public List<ChessPieceData> GetAllPieces()
    {
        var list = new List<ChessPieceData>();
        for (int row = 0; row < 8; row++)
            for (int col = 0; col < 8; col++)
                if (board[col, row] != null) list.Add(board[col, row]);
        return list;
    }

    // ── Token render ───────────────────────────────────────────────────────

private void RefreshToken(int col, int row)
    {
        if (pieceTokens[col, row] != null)
            Destroy(pieceTokens[col, row]);

        var piece = board[col, row];
        if (piece == null) return;

        var cell = cells[col, row];
        var token = new GameObject("PieceToken", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        token.transform.SetParent(cell.transform, false);

        var rt = token.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.05f, 0.05f);
        rt.anchorMax = new Vector2(0.95f, 0.95f);
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;

        var img = token.GetComponent<Image>();
        img.sprite = PieceSprites.Get(piece.type);
        img.preserveAspect = true;
        img.color = Color.white;

        // Drag handler
        var drag = token.AddComponent<PieceDragHandler>();
        drag.Init(col, row, this);

        pieceTokens[col, row] = token;
    }
}

// ── Drag & Drop ────────────────────────────────────────────────────────────

/// <summary>Drag handler a tábla figuráin.</summary>
public class PieceDragHandler : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    private int fromCol, fromRow;
    private PurchaseBoardUI boardUI;
    private RectTransform rt;
    private Canvas canvas;
    private Vector3 originalPos;
    private Transform originalParent;
    private int originalSiblingIndex;

    public void Init(int col, int row, PurchaseBoardUI board)
    {
        fromCol = col;
        fromRow = row;
        boardUI = board;
    }

    private void Awake()
    {
        rt = GetComponent<RectTransform>();
        canvas = GetComponentInParent<Canvas>();
    }

public void OnBeginDrag(PointerEventData eventData)
    {
        originalPos = rt.position;
        originalParent = rt.parent;
        originalSiblingIndex = rt.GetSiblingIndex();

        // Canvas gyokerebe emeljuk, hogy minden UI elem felett legyen
        var rootCanvas = GetComponentInParent<Canvas>();
        while (rootCanvas != null && rootCanvas.transform.parent?.GetComponent<Canvas>() != null)
            rootCanvas = rootCanvas.transform.parent.GetComponent<Canvas>();
        if (rootCanvas != null)
            rt.SetParent(rootCanvas.transform, true);

        rt.SetAsLastSibling();
    }

    public void OnDrag(PointerEventData eventData)
    {
        rt.position += new Vector3(eventData.delta.x, eventData.delta.y, 0);
    }

public void OnEndDrag(PointerEventData eventData)
    {
        // Visszarakjuk az eredeti szulobe mielott a boardUI hit-tesztel
        if (rt.parent != originalParent)
            rt.SetParent(originalParent, true);
        rt.SetSiblingIndex(originalSiblingIndex);
        rt.position = originalPos;

        // boardUI maga vegzi a hit-tesztet es a mozgatast
        boardUI.OnPieceDragEnd(fromCol, fromRow, eventData);
    }
}

/// <summary>Drop target egy cella felett.</summary>
public class CellDropTarget : MonoBehaviour, IDropHandler
{
    private int toCol, toRow;
    private PurchaseBoardUI boardUI;

    public void Init(int col, int row, PurchaseBoardUI board)
    {
        toCol = col;
        toRow = row;
        boardUI = board;
    }

    public void OnDrop(PointerEventData eventData)
    {
        var drag = eventData.pointerDrag?.GetComponent<PieceDragHandler>();
        if (drag == null) return;

        // Use reflection to access private fields
        var type = typeof(PieceDragHandler);
        int fromCol = (int)type.GetField("fromCol", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).GetValue(drag);
        int fromRow = (int)type.GetField("fromRow", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).GetValue(drag);

        boardUI.TryMovePiece(fromCol, fromRow, toCol, toRow);
    }
}
