using System.Collections.Generic;
using UnityEngine;

public enum StepCondition { TurnOnStove, PutEggInPan, WaitCook, PlateDish }

[System.Serializable]
public class RecipeStep
{
    public string description;
    public StepCondition condition;
}

/// <summary>
/// Пошаговый рецепт «Яичница»: подсказки, прогресс, итоговая оценка.
/// </summary>
public class RecipeManager : MonoBehaviour
{
    public string recipeName = "Яичница";
    public List<RecipeStep> steps = new List<RecipeStep>
    {
        new RecipeStep { description = "Возьми ручку плиты и включи конфорку", condition = StepCondition.TurnOnStove },
        new RecipeStep { description = "Положи яйцо на сковороду", condition = StepCondition.PutEggInPan },
        new RecipeStep { description = "Жди: прогресс готовки должен дойти до ~100% (не передержи!)", condition = StepCondition.WaitCook },
        new RecipeStep { description = "Переложи готовое яйцо на тарелку", condition = StepCondition.PlateDish },
    };

    public int currentStep;
    public bool finished;

    private GUIStyle style;

    private void Update()
    {
        if (finished || currentStep >= steps.Count) return;
        if (IsDone(steps[currentStep].condition))
        {
            currentStep++;
            if (currentStep >= steps.Count) finished = true;
        }
    }

    private bool IsDone(StepCondition c)
    {
        switch (c)
        {
            case StepCondition.TurnOnStove: return CookVRState.StoveOn;
            case StepCondition.PutEggInPan: return CookVRState.Pan != null && CookVRState.Pan.HasRawEgg;
            case StepCondition.WaitCook: return CookVRState.Pan != null && CookVRState.Pan.EggReady;
            case StepCondition.PlateDish: return CookVRState.Plate != null && CookVRState.Plate.HasCookedDish;
        }
        return false;
    }

    private void OnGUI()
    {
        if (style == null)
            style = new GUIStyle(GUI.skin.label) { fontSize = 18, richText = true };

        GUILayout.BeginArea(new Rect(20, 20, 520, 400), GUI.skin.box);
        GUILayout.Label($"<b>Рецепт: {recipeName}</b>", style);

        for (int i = 0; i < steps.Count; i++)
        {
            string mark = i < currentStep ? "✓" : (i == currentStep ? "▶" : "·");
            GUILayout.Label($"{mark} {steps[i].description}", style);
        }

        if (!finished)
        {
            if (CookVRState.Pan != null && CookVRState.Pan.contents.Count > 0)
                GUILayout.Label($"Готовка: {Mathf.RoundToInt(CookVRState.Pan.CurrentProgress * 100)}%", style);
        }
        else
        {
            string result = CookVRState.Plate != null ? CookVRState.Plate.DishResult : "";
            GUILayout.Label($"<b>Рецепт завершён! Блюдо: {result}.</b>", style);
        }
        GUILayout.EndArea();
    }
}
