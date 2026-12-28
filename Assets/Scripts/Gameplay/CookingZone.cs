using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Сковорода/кастрюля: готовит продукты внутри, пока включена плита.
/// Прогресс визуально меняет продукт (цвет/состояние).
/// </summary>
public class CookingZone : MonoBehaviour
{
    public float cookTime = 12f;
    public List<Ingredient> contents = new List<Ingredient>();

    public float CurrentProgress
    {
        get
        {
            float max = 0;
            foreach (var i in contents) max = Mathf.Max(max, i.GetCookProgress());
            return max;
        }
    }

    public bool HasRawEgg => contents.Exists(i => i.ingredientName == "Яйцо" && i.state != IngredientState.Cooked && i.state != IngredientState.Overcooked);
    public bool EggReady => contents.Exists(i => i.ingredientName == "Яйцо" && (i.state == IngredientState.Cooked || i.state == IngredientState.Overcooked));

    private void OnTriggerEnter(Collider other)
    {
        var ing = other.GetComponentInParent<Ingredient>();
        if (ing != null && !contents.Contains(ing)) contents.Add(ing);
    }

    private void OnTriggerExit(Collider other)
    {
        var ing = other.GetComponentInParent<Ingredient>();
        if (ing != null) contents.Remove(ing);
    }

    private void Update()
    {
        if (!CookVRState.StoveOn) return;
        foreach (var ing in contents)
            ing.SetCookProgress(ing.GetCookProgress() + Time.deltaTime / cookTime);
    }
}
