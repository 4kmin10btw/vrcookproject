using UnityEngine;

public enum IngredientState { Raw, Cut, Cooked, Overcooked }

/// <summary>
/// Продукт: состояние (сырой/нарезанный/готовый/передержанный) и визуальная смена цвета.
/// </summary>
public class Ingredient : MonoBehaviour
{
    public string ingredientName = "Продукт";
    public IngredientState state = IngredientState.Raw;
    public bool isCut;

    [Header("Цвета (меняются при готовке)")]
    public Color rawColor = new Color(0.95f, 0.85f, 0.6f);
    public Color cookedColor = new Color(0.9f, 0.6f, 0.2f);
    public Color overcookedColor = new Color(0.25f, 0.15f, 0.1f);

    private Renderer rend;
    private float cookProgress; // 0..1+

    private void Awake()
    {
        rend = GetComponentInChildren<Renderer>();
        ApplyColor(rawColor);
    }

    public void MarkCut()
    {
        if (isCut) return;
        isCut = true;
        if (state == IngredientState.Raw) state = IngredientState.Cut;
        transform.localScale = new Vector3(transform.localScale.x, transform.localScale.y * 0.5f, transform.localScale.z);
    }

    public void SetCookProgress(float p)
    {
        cookProgress = p;
        if (p < 0.7f) { state = isCut ? IngredientState.Cut : IngredientState.Raw; ApplyColor(Color.Lerp(rawColor, cookedColor, p / 0.7f)); }
        else if (p <= 1.05f) { state = IngredientState.Cooked; ApplyColor(cookedColor); }
        else { state = IngredientState.Overcooked; ApplyColor(Color.Lerp(cookedColor, overcookedColor, Mathf.Min(1f, (p - 1.05f) / 0.5f))); }
    }

    public float GetCookProgress() => cookProgress;

    private void ApplyColor(Color c)
    {
        if (rend == null) return;
        var mpb = new MaterialPropertyBlock();
        mpb.SetColor("_Color", c);
        rend.SetPropertyBlock(mpb);
    }
}
