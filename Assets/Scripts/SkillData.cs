// Tek bir becerinin bilgisi ve seviyesi. Normal bir C# sinifi (MonoBehaviour degil).
public class SkillData
{
    private readonly SkillType type;
    private readonly string displayName;
    private readonly string description;
    private readonly int maxLevel; // 0 = sinirsiz (her secildiginde aninda etki eder)
    private int level;

    public SkillData(SkillType type, string displayName, string description, int maxLevel)
    {
        this.type = type;
        this.displayName = displayName;
        this.description = description;
        this.maxLevel = maxLevel;
        level = 0;
    }

    public SkillType Type => type;
    public string DisplayName => displayName;
    public string Description => description;
    public int MaxLevel => maxLevel;
    public int Level => level;
    public bool IsMaxed => maxLevel > 0 && level >= maxLevel;

    public void LevelUp()
    {
        if (!IsMaxed) level++;
    }
}
