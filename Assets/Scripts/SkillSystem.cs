using System.Collections.Generic;
using UnityEngine;

// Butun becerileri tutar ve oyunun geri kalanina "su anki degerleri" verir
// (ates hizi carpani, mermi sayisi gibi). Normal bir C# sinifi.
public class SkillSystem
{
    private readonly List<SkillData> skills = new List<SkillData>();
    private int version; // her secimde artar, HUD ne zaman guncelleyecegini buradan anlar

    public SkillSystem()
    {
        skills.Add(new SkillData(SkillType.RapidFire, "RAPID FIRE", "+20% fire rate", 4));
        skills.Add(new SkillData(SkillType.MultiShot, "MULTI SHOT", "+1 bullet per shot", 3));
        skills.Add(new SkillData(SkillType.Piercing, "PIERCING", "Bullets go through +1 ghost", 3));
        skills.Add(new SkillData(SkillType.BigBullets, "BIG BULLETS", "+30% bullet size, easier hits", 3));
        skills.Add(new SkillData(SkillType.SlowGhosts, "SLOW SPECTRES", "Ghosts move 10% slower", 3));
        skills.Add(new SkillData(SkillType.Purge, "PURGE", "Instantly clear 4 ghosts", 0));
    }

    public int Version => version;
    public float FireRateMultiplier => 1f + 0.2f * LevelOf(SkillType.RapidFire);
    public int ShotCount => 1 + LevelOf(SkillType.MultiShot);
    public int Pierce => LevelOf(SkillType.Piercing);
    public float BulletScale => 1f + 0.3f * LevelOf(SkillType.BigBullets);
    public float GhostSpeedMultiplier => 1f - 0.1f * LevelOf(SkillType.SlowGhosts);

    public int LevelOf(SkillType type)
    {
        foreach (SkillData skill in skills)
        {
            if (skill.Type == type) return skill.Level;
        }
        return 0;
    }

    public void Choose(SkillData skill)
    {
        skill.LevelUp();
        version++;
    }

    // Seviyesi dolmamis beceriler arasindan rastgele 'count' tane secer
    public List<SkillData> GetRandomChoices(int count)
    {
        List<SkillData> available = new List<SkillData>();
        foreach (SkillData skill in skills)
        {
            if (!skill.IsMaxed) available.Add(skill);
        }

        for (int i = available.Count - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            SkillData temp = available[i];
            available[i] = available[j];
            available[j] = temp;
        }

        if (available.Count > count) available.RemoveRange(count, available.Count - count);
        return available;
    }

    // HUD'da gosterilecek kisa ozet, ornegin "RAPID FIRE 2 · PIERCING 1"
    public string Summary()
    {
        List<string> parts = new List<string>();
        foreach (SkillData skill in skills)
        {
            if (skill.MaxLevel > 0 && skill.Level > 0) parts.Add(skill.DisplayName + " " + skill.Level);
        }
        return string.Join("  ·  ", parts);
    }
}
