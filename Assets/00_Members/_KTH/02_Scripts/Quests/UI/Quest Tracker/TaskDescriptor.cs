using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class TaskDescriptor : MonoBehaviour
{
    [SerializeField]
    private TextMeshProUGUI text;

    [SerializeField]
    private Color normalColor;
    [SerializeField]
    private Color taskCompletionColor;
    [SerializeField]
    private Color taskSuccessCountColor;
    [SerializeField]
    private Color strikeThroughColor;

    public void UpdateText(string text)
    {
        this.text.fontStyle = FontStyles.Normal;
        this.text.text = text;
    }

    public void UpdateText(Task_KTH taskKth)
    {
        text.fontStyle = FontStyles.Normal;

        if (taskKth.IsComplete)
        {
            var colorCode = ColorUtility.ToHtmlStringRGB(taskCompletionColor);
            text.text = BuildText(taskKth, colorCode, colorCode);
        }
        else
            text.text = BuildText(taskKth, ColorUtility.ToHtmlStringRGB(normalColor), ColorUtility.ToHtmlStringRGB(taskSuccessCountColor));
    }

    public void UpdateTextUsingStrikeThrough(Task_KTH taskKth)
    {
        var colorCode = ColorUtility.ToHtmlStringRGB(strikeThroughColor);
        text.fontStyle = FontStyles.Strikethrough;
        text.text = BuildText(taskKth, colorCode, colorCode);
    }

    private string BuildText(Task_KTH taskKth, string textColorCode, string successCountColorCode)
    {
        return $"<color=#{textColorCode}>�� {taskKth.Description} <color=#{successCountColorCode}>{taskKth.CurrentSuccess}</color>/{taskKth.NeedSuccessToComplete}</color>";
    }
}
