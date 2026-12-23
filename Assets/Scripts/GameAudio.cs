using UnityEngine;

// Oyun sahnesindeki butun sesleri calar: arka plan muzigi ve efektler.
// Ses seviyesi Settings'teki ayardan gelir (AudioListener.volume), muzik ac/kapa da Settings'e uyar.
public class GameAudio : MonoBehaviour
{
    private const string MusicKey = "MusicOn"; // SettingsMenu ile ayni anahtar

    [SerializeField] private float musicVolume = 0.45f;
    [SerializeField] private float effectsVolume = 0.8f;

    private AudioSource musicSource;
    private AudioSource effectsSource;
    private AudioSource shootSource; // ates sesi ayri kaynaktan, her seferinde biraz farkli perdede

    private AudioClip shootClip;
    private AudioClip ghostHitClip;
    private AudioClip ghostPopClip;
    private AudioClip levelUpClip;
    private AudioClip waveClip;
    private AudioClip winClip;
    private AudioClip loseClip;

    public void Init(AudioClip music, AudioClip shoot, AudioClip ghostHit, AudioClip ghostPop,
        AudioClip levelUp, AudioClip wave, AudioClip win, AudioClip lose)
    {
        shootClip = shoot;
        ghostHitClip = ghostHit;
        ghostPopClip = ghostPop;
        levelUpClip = levelUp;
        waveClip = wave;
        winClip = win;
        loseClip = lose;

        musicSource = CreateSource("MusicSource", musicVolume);
        musicSource.loop = true;
        musicSource.clip = music;
        musicSource.mute = PlayerPrefs.GetInt(MusicKey, 1) == 0;
        if (music != null) musicSource.Play();

        effectsSource = CreateSource("EffectsSource", effectsVolume);
        shootSource = CreateSource("ShootSource", effectsVolume * 0.6f);
    }

    private AudioSource CreateSource(string sourceName, float volume)
    {
        GameObject child = new GameObject(sourceName);
        child.transform.SetParent(transform, false);
        AudioSource source = child.AddComponent<AudioSource>();
        source.playOnAwake = false;
        source.spatialBlend = 0f; // 2D ses
        source.volume = volume;
        return source;
    }

    public void PlayShoot()
    {
        if (shootClip == null) return;
        shootSource.pitch = Random.Range(0.92f, 1.08f);
        shootSource.PlayOneShot(shootClip);
    }

    public void PlayGhostHit() => PlayEffect(ghostHitClip);
    public void PlayGhostPop() => PlayEffect(ghostPopClip);
    public void PlayLevelUp() => PlayEffect(levelUpClip);
    public void PlayWave() => PlayEffect(waveClip);

    public void PlayGameOver(bool won)
    {
        musicSource.Stop();
        PlayEffect(won ? winClip : loseClip);
    }

    private void PlayEffect(AudioClip clip)
    {
        if (clip != null) effectsSource.PlayOneShot(clip);
    }
}
