using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

// Yeterli skora ulasinca acilan "LEVEL UP" ekrani: 3 beceri karti gosterir, oyuncu birini secer.
public class SkillPanel : MonoBehaviour
{
    [SerializeField] private float cardSpacing = 420f;

    private readonly List<GameObject> cards = new List<GameObject>();
    private GameManager gameManager;
    private GameObject overlay;
    private RectTransform cardRow;

    public bool IsOpen { get; private set; }

    public void Init(GameManager manager)
    {
        gameManager = manager;

        Image dim = UIFactory.CreateImage("SkillOverlay", transform, UIFactory.Center, Vector2.zero, Vector2.zero,
            UIFactory.Hex("#120A24", 0.75f));
        UIFactory.Stretch(dim.rectTransform);
        dim.raycastTarget = true;
        overlay = dim.gameObject;

        UIFactory.CreateText("LevelUpTitleText", dim.transform, UIFactory.Center, new Vector2(0f, 300f),
            new Vector2(900f, 100f), "LEVEL UP!", 84f, UIFactory.Hex("#BBFF50"));
        UIFactory.CreateText("ChooseSkillText", dim.transform, UIFactory.Center, new Vector2(0f, 215f),
            new Vector2(900f, 60f), "CHOOSE A SKILL", 40f, Color.white);

        cardRow = UIFactory.CreateRect("SkillCards", dim.transform, UIFactory.Center, new Vector2(0f, -40f), new Vector2(1300f, 340f));

        overlay.SetActive(false);
    }

    public void Show(List<SkillData> choices)
    {
        IsOpen = true;
        overlay.SetActive(true);

        foreach (GameObject oldCard in cards) Destroy(oldCard);
        cards.Clear();

        Sprite sprite = gameManager.RoundedSprite;
        float startX = -(choices.Count - 1) * cardSpacing / 2f;

        for (int i = 0; i < choices.Count; i++)
        {
            SkillData skill = choices[i];
            Button card = UIFactory.CreateButton("SkillCard" + (i + 1), cardRow, UIFactory.Center,
                new Vector2(startX + i * cardSpacing, 0f), new Vector2(380f, 320f), "",
                UIFactory.Hex("#8800B6"), UIFactory.Hex("#4A0063"), Color.white, sprite);
            Transform cardTransform = card.transform;

            UIFactory.CreateText("SkillNameText", cardTransform, UIFactory.Center, new Vector2(0f, 95f),
                new Vector2(350f, 60f), skill.DisplayName, 38f, UIFactory.Hex("#BBFF50"));
            UIFactory.CreateText("SkillDescriptionText", cardTransform, UIFactory.Center, new Vector2(0f, 5f),
                new Vector2(330f, 110f), skill.Description, 28f, Color.white);
            string levelText = skill.MaxLevel > 0 ? "LV " + skill.Level + "  >  " + (skill.Level + 1) : "INSTANT";
            UIFactory.CreateText("SkillLevelText", cardTransform, UIFactory.Center, new Vector2(0f, -100f),
                new Vector2(350f, 50f), levelText, 26f, UIFactory.Hex("#F2F4FF", 0.8f));

            card.onClick.AddListener(() => Choose(skill));
            cards.Add(card.gameObject);

            // Kartlar sirayla buyuyerek gelsin
            cardTransform.localScale = Vector3.zero;
            cardTransform.DOScale(1f, 0.35f).SetEase(Ease.OutBack).SetDelay(0.08f * i).SetUpdate(true).SetLink(card.gameObject);
        }
    }

    private void Choose(SkillData skill)
    {
        if (!IsOpen) return;

        IsOpen = false;
        overlay.SetActive(false);
        gameManager.ApplySkill(skill);
    }
}
