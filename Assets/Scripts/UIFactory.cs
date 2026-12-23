using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Oyun ekranindaki UI parcalarini koddan olusturmak icin yardimci metotlar.
// MonoBehaviour degil, sadece static metotlari olan bir siniftir.
public static class UIFactory
{
    public static readonly Vector2 Center = new Vector2(0.5f, 0.5f);

    // Koddan olusturulan butonlarin tiklama sesi (GameManager ayarlar)
    public static AudioClip ClickSound { get; set; }

    public static Color Hex(string hex, float alpha = 1f)
    {
        Color color;
        if (!ColorUtility.TryParseHtmlString(hex, out color))
        {
            color = Color.magenta;
        }
        color.a = alpha;
        return color;
    }

    public static RectTransform CreateRect(string name, Transform parent, Vector2 anchor, Vector2 position, Vector2 size)
    {
        GameObject go = new GameObject(name, typeof(RectTransform));
        go.layer = 5; // UI layer
        RectTransform rect = go.GetComponent<RectTransform>();
        rect.SetParent(parent, false);
        rect.anchorMin = anchor;
        rect.anchorMax = anchor;
        rect.pivot = Center;
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
        return rect;
    }

    // Objeyi ebeveyninin tamamini kaplayacak sekilde genisletir
    public static void Stretch(RectTransform rect)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.pivot = Center;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
    }

    public static Image CreateImage(string name, Transform parent, Vector2 anchor, Vector2 position, Vector2 size,
        Color color, Sprite sprite = null, bool sliced = false)
    {
        RectTransform rect = CreateRect(name, parent, anchor, position, size);
        Image image = rect.gameObject.AddComponent<Image>();
        image.sprite = sprite;
        image.color = color;
        image.raycastTarget = false;
        if (sprite != null && sliced)
        {
            image.type = Image.Type.Sliced;
        }
        return image;
    }

    public static TextMeshProUGUI CreateText(string name, Transform parent, Vector2 anchor, Vector2 position, Vector2 size,
        string text, float fontSize, Color color, TextAlignmentOptions alignment = TextAlignmentOptions.Center)
    {
        RectTransform rect = CreateRect(name, parent, anchor, position, size);
        TextMeshProUGUI label = rect.gameObject.AddComponent<TextMeshProUGUI>();
        label.text = text;
        label.fontSize = fontSize;
        label.color = color;
        label.alignment = alignment;
        label.fontStyle = FontStyles.Bold;
        label.raycastTarget = false;
        return label;
    }

    // Ana menudeki gibi Balatro tarzi buton: dolgu rengi, koyu alt kenar, punch ve hover efekti
    public static Button CreateButton(string name, Transform parent, Vector2 anchor, Vector2 position, Vector2 size,
        string label, Color fill, Color lip, Color textColor, Sprite sprite, float fontSize = 40f)
    {
        Image image = CreateImage(name, parent, anchor, position, size, fill, sprite, true);
        image.raycastTarget = true;

        Shadow shadow = image.gameObject.AddComponent<Shadow>();
        shadow.effectColor = lip;
        shadow.effectDistance = new Vector2(0f, -10f);

        Button button = image.gameObject.AddComponent<Button>();
        button.targetGraphic = image;

        CreateText(name + "Text", image.transform, Center, Vector2.zero, size, label, fontSize, textColor);

        image.gameObject.AddComponent<ButtonPunch>().SetClickSound(ClickSound);
        image.gameObject.AddComponent<ButtonHover>();
        return button;
    }

    // Lime renkli ana buton (Play, Resume, Restart gibi)
    public static Button CreatePrimaryButton(string name, Transform parent, Vector2 position, Vector2 size, string label, Sprite sprite)
    {
        return CreateButton(name, parent, Center, position, size, label,
            Hex("#B5D02B"), Hex("#6E7E14"), Hex("#291A44"), sprite);
    }

    // Mor renkli ikinci derece buton (Main Menu, Quit gibi)
    public static Button CreateSecondaryButton(string name, Transform parent, Vector2 position, Vector2 size, string label, Sprite sprite)
    {
        return CreateButton(name, parent, Center, position, size, label,
            Hex("#8800B6"), Hex("#4A0063"), Color.white, sprite);
    }
}
