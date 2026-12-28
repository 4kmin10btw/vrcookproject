using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Тарелка: фиксирует, что готовое блюдо на неё положили.
/// </summary>
public class PlateZone : MonoBehaviour
{
    public List<Ingredient> contents = new List<Ingredient>();

    public bool HasCookedDish => contents.Exists(i => i.state == IngredientState.Cooked || i.state == IngredientState.Overcooked);

    public string DishResult
    {
        get
        {
            foreach (var i in contents)
            {
                if (i.state == IngredientState.Cooked) return "готово";
                if (i.state == IngredientState.Overcooked) return "переварено";
            }
            return "";
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        var ing = other.GetComponentInParent<Ingredient>();
        if (ing != null && !contents.Contains(ing)) contents.Add(ing);
    }
}
