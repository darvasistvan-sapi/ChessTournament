using UnityEngine;

/// <summary>
/// Figura sprite-ok betöltése a Resources/Figurak mappából.
/// Minden típushoz világos és sötét verzió is elérhető.
/// </summary>
public static class PieceSprites
{
    public enum Variant { Vilagos, Sotet }

    /// <summary>Visszaadja a figura sprite-ját. Alapértelmezés: világos verzió.</summary>
    public static Sprite Get(PieceType type, Variant variant = Variant.Vilagos)
    {
        string prefix = variant == Variant.Sotet ? "Sotet" : "Vilagos";
        string name = prefix + PieceName(type);
        var tex = Resources.Load<Texture2D>("Figurak/" + name);
        if (tex == null)
        {
            Debug.LogWarning($"[PieceSprites] Nem talalhato: Resources/Figurak/{name}.png");
            return null;
        }
        return Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height),
            new Vector2(0.5f, 0.5f), Mathf.Max(tex.width, tex.height));
    }

    private static string PieceName(PieceType type)
    {
        switch (type)
        {
            case PieceType.Kiraly:  return "Kiraly";
            case PieceType.Gyalog:  return "Gyalog";
            case PieceType.Gyaraly: return "Gyaraly";
            case PieceType.Futo:    return "Futo";
            case PieceType.Furaly:  return "Furaly";
            case PieceType.Huszar:  return "Huszar";
            case PieceType.Fuszar:  return "Fuszar";
            case PieceType.Bastya:  return "Bastya";
            case PieceType.Hustya:  return "Hustya";
            case PieceType.Vezer:   return "Vezer";
            case PieceType.Huzer:   return "Huzer";
            default:                return "Gyalog";
        }
    }
}
