using UnityEngine;

/// <summary>
/// Нож: при касании продукта помечает его нарезанным.
/// </summary>
public class Knife : Grabbable
{
    private void OnCollisionEnter(Collision collision)
    {
        var ing = collision.collider.GetComponentInParent<Ingredient>();
        if (ing != null) ing.MarkCut();
    }
}
