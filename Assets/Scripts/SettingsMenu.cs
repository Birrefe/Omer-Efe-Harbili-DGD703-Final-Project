using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Ayarlar: ses seviyesi, müzik aç/kapa ve grafik kalitesi.
// Seçimler PlayerPrefs ile kaydedilir, oyun tekrar açılınca aynı kalır.
public class SettingsMenu : MonoBehaviour
{
    private const string VolumeKey = "MasterVolume";
    private const string MusicKey = "MusicOn";
    private const string QualityKey = "QualityLevel";

    [SerializeField] private Slider volumeSlider;
    [SerializeField] private Toggle musicToggle;
    [SerializeField] private TMP_Dropdown qualityDropdown;
    [SerializeField] private AudioSource musicSource;

    private void Start()
    {
        // Kalite seçeneklerini projedeki Quality ayarlarından al
        qualityDropdown.ClearOptions();
        qualityDropdown.AddOptions(new List<string>(QualitySettings.names));

        // Kayıtlı ayarları oku (kayıt yoksa varsayılanları kullan)
        float volume = PlayerPrefs.GetFloat(VolumeKey, 0.8f);
        bool musicOn = PlayerPrefs.GetInt(MusicKey, 1) == 1;
        int quality = PlayerPrefs.GetInt(QualityKey, QualitySettings.GetQualityLevel());
        quality = Mathf.Clamp(quality, 0, QualitySettings.names.Length - 1);

        // Kontrolleri kayıtlı değerlere getir ve ayarları uygula
        volumeSlider.SetValueWithoutNotify(volume);
        musicToggle.SetIsOnWithoutNotify(musicOn);
        qualityDropdown.SetValueWithoutNotify(quality);
        SetVolume(volume);
        SetMusic(musicOn);
        SetQuality(quality);

        // Oyuncu bir kontrolü değiştirince ilgili metot çalışsın
        volumeSlider.onValueChanged.AddListener(SetVolume);
        musicToggle.onValueChanged.AddListener(SetMusic);
        qualityDropdown.onValueChanged.AddListener(SetQuality);
    }

    private void SetVolume(float value)
    {
        AudioListener.volume = value; // oyundaki bütün sesleri etkiler
        PlayerPrefs.SetFloat(VolumeKey, value);
    }

    private void SetMusic(bool isOn)
    {
        musicSource.mute = !isOn;
        PlayerPrefs.SetInt(MusicKey, isOn ? 1 : 0);
    }

    private void SetQuality(int level)
    {
        QualitySettings.SetQualityLevel(level);
        PlayerPrefs.SetInt(QualityKey, level);
    }
}
