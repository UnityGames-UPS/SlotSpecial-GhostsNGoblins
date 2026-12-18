using System.Text;
using TMPro;

internal static class SpriteNumberText
{
    internal static void Set(TMP_Text text, string digits)
    {
        if (text.spriteAsset == null || !text.richText || string.IsNullOrEmpty(digits))
        {
            text.text = digits;
            return;
        }

        var markup = new StringBuilder(digits.Length * 18);
        foreach (char digit in digits)
        {
            int spriteIndex = digit == '.' ? 10 : digit - '0';
            if (digit != '.' && (spriteIndex < 0 || spriteIndex > 9))
            {
                text.text = digits;
                return;
            }

            markup.Append("<sprite index=").Append(spriteIndex).Append('>');
        }

        text.text = markup.ToString();
    }
}
