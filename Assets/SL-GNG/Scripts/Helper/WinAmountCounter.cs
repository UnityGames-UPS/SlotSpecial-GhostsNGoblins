using System.Globalization;
using System.Text;
using DG.Tweening;
using TMPro;
using UnityEngine;

internal sealed class WinAmountCounter
{
    private readonly TMP_Text text;
    private readonly double total;
    private readonly string finalDigits;
    private readonly string countFormat;
    private readonly bool useSprites;
    private readonly string digitSpacing;
    private readonly string decimalSpacing;
    private string displayedDigits;

    internal WinAmountCounter(TMP_Text text, double total, string finalFormat,
        float digitWidthEm = 0f, float decimalWidthEm = 0f)
    {
        this.text = text;
        this.total = total;
        finalDigits = total.ToString(finalFormat, CultureInfo.InvariantCulture);
        int decimalPoint = finalDigits.IndexOf('.');
        int decimals = decimalPoint < 0 ? 0 : finalDigits.Length - decimalPoint - 1;
        countFormat = decimals == 0 ? "0" : "0." + new string('0', decimals);
        useSprites = text.spriteAsset != null;

        if (!text.richText || !(total >= 0) || double.IsInfinity(total)) return;

        if (digitWidthEm > 0f && decimalWidthEm > 0f)
        {
            digitSpacing = CreateSpacingTag(digitWidthEm, "em");
            decimalSpacing = CreateSpacingTag(decimalWidthEm, "em");
            return;
        }

        float digitWidth = 0f;
        for (int index = 0; index < 10; index++)
        {
            string sample = useSprites ? $"<sprite index={index}>" : index.ToString(CultureInfo.InvariantCulture);
            digitWidth = Mathf.Max(digitWidth, text.GetPreferredValues(sample).x);
        }

        digitSpacing = CreateSpacingTag(digitWidth, "px");
        decimalSpacing = CreateSpacingTag(text.GetPreferredValues(useSprites ? "<sprite index=10>" : ".").x, "px");
    }

    internal void ShowFinal() => SetDigits(finalDigits);

    internal Tween CreateTween(float duration)
    {
        SetProgress(0f);
        return DOVirtual.Float(0f, 1f, duration, SetProgress).SetEase(Ease.Linear);
    }

    private void SetProgress(float progress)
    {
        SetDigits(progress >= 1f ? finalDigits : (total * progress).ToString(countFormat, CultureInfo.InvariantCulture));
    }

    private void SetDigits(string digits)
    {
        if (digits == displayedDigits) return;

        displayedDigits = digits;
        if (digitSpacing == null)
        {
            text.text = digits;
            return;
        }

        var label = new StringBuilder(digitSpacing);
        int leadingSlots = finalDigits.Length - digits.Length;
        if (leadingSlots > 0)
        {
            if (useSprites)
            {
                for (int i = 0; i < leadingSlots; i++)
                    label.Append("<sprite index=0 color=#FFFFFF00>");
            }
            else
            {
                label.Append("<color=#FFFFFF00>").Append('0', leadingSlots).Append("</color>");
            }
        }

        foreach (char digit in digits)
        {
            if (digit == '.')
            {
                label.Append("</mspace>").Append(decimalSpacing);
                label.Append(useSprites ? "<sprite index=10>" : ".");
                label.Append("</mspace>").Append(digitSpacing);
            }
            else if (useSprites)
            {
                label.Append("<sprite index=").Append(digit).Append('>');
            }
            else
            {
                label.Append(digit);
            }
        }

        text.text = label.Append("</mspace>").ToString();
    }

    private static string CreateSpacingTag(float width, string unit) =>
        $"<mspace={width.ToString("0.###", CultureInfo.InvariantCulture)}{unit}>";
}
