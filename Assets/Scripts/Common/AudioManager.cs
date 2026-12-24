using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

/// <summary>
/// 音效走 Resources/SFX，點擊當下就能播。
/// BGM 仍用 Addressables，只載入當前曲子。
/// </summary>
public class AudioManager : MonoBehaviour
{
    const string SfxResourceFolder = "SFX/";

    static AudioManager _instance;
    public static AudioManager Instance
    {
        get
        {
            if (_instance == null)
            {
                GameObject audioManagerObj = new GameObject("AudioManager");
                _instance = audioManagerObj.AddComponent<AudioManager>();
                DontDestroyOnLoad(audioManagerObj);
            }
            return _instance;
        }
    }

    AudioSource _bgmSource;
    readonly List<AudioSource> _sfxSources = new List<AudioSource>();
    const int SfxPoolSize = 3;

    float _masterVolume = 1f;
    float _bgmVolume = 1f;
    float _sfxVolume = 1f;
    bool _isBGMMuted;
    bool _isSFXMuted;
    bool _isMasterMuted;

    readonly Dictionary<string, AudioClip> _sfxCache = new Dictionary<string, AudioClip>();

    public float MasterVolume => _masterVolume;
    public float BGMVolume => _bgmVolume;
    public float SFXVolume => _sfxVolume;

    void Awake()
    {
        if (_instance == null)
        {
            _instance = this;
            DontDestroyOnLoad(gameObject);
            Initialize();
        }
        else if (_instance != this)
        {
            Destroy(gameObject);
        }
    }

    void OnDestroy()
    {
        if (_instance == this)
            _instance = null;
    }

    void Initialize()
    {
        if (_bgmSource == null)
        {
            _bgmSource = gameObject.AddComponent<AudioSource>();
            _bgmSource.loop = true;
            _bgmSource.playOnAwake = false;
            _bgmSource.priority = 0;
        }

        if (_sfxSources.Count == 0)
        {
            for (int i = 0; i < SfxPoolSize; i++)
            {
                AudioSource sfxSource = gameObject.AddComponent<AudioSource>();
                sfxSource.loop = false;
                sfxSource.playOnAwake = false;
                sfxSource.priority = 128;
                _sfxSources.Add(sfxSource);
            }
        }

        LoadVolumeSettings();
    }

    public async void PlayBGM(string address, bool fadeIn = false, float fadeDuration = 1f)
    {
        if (string.IsNullOrEmpty(address))
        {
            Debug.LogWarning("[AudioManager] BGM 名稱為空");
            return;
        }

        AudioClip clip = await AddressableManager.LoadAssetAsync<AudioClip>(ABconfig.MUSIC_BGM + address + ".mp3");
        if (clip == null)
        {
            Debug.LogError($"[AudioManager] 無法載入 BGM: {address}");
            return;
        }

        _bgmSource.clip = clip;
        _bgmSource.volume = GetActualBGMVolume();

        if (fadeIn)
        {
            _bgmSource.volume = 0;
            _bgmSource.Play();
            await FadeVolume(_bgmSource, 0, GetActualBGMVolume(), fadeDuration);
        }
        else
        {
            _bgmSource.Play();
        }
    }

    public void StopBGM()
    {
        if (_bgmSource != null)
            _bgmSource.Stop();
    }

    public void PlaySFX(string clipName, float volumeScale = 1f)
    {
        if (string.IsNullOrEmpty(clipName))
            return;

        AudioClip clip = LoadSFX(clipName);
        if (clip == null)
            return;

        AudioSource source = GetAvailableSFXSource();
        if (source == null)
            return;

        source.clip = clip;
        source.volume = GetActualSFXVolume() * Mathf.Clamp01(volumeScale);
        source.Play();
    }

    AudioClip LoadSFX(string clipName)
    {
        if (_sfxCache.TryGetValue(clipName, out AudioClip cachedClip))
            return cachedClip;

        AudioClip clip = Resources.Load<AudioClip>(SfxResourceFolder + clipName);
        if (clip == null)
        {
            Debug.LogWarning($"[AudioManager] 找不到音效 Resources/{SfxResourceFolder}{clipName}");
            return null;
        }

        _sfxCache[clipName] = clip;
        return clip;
    }

    AudioSource GetAvailableSFXSource()
    {
        for (int i = 0; i < _sfxSources.Count; i++)
        {
            if (!_sfxSources[i].isPlaying)
                return _sfxSources[i];
        }

        return _sfxSources.Count > 0 ? _sfxSources[0] : null;
    }

    public void SetMasterVolume(float volume)
    {
        _masterVolume = Mathf.Clamp01(volume);
        _bgmSource.volume = GetActualBGMVolume();
        SaveVolumeSettings();
    }

    public void SetBGMVolume(float volume)
    {
        _bgmVolume = Mathf.Clamp01(volume);
        _bgmSource.volume = GetActualBGMVolume();
        SaveVolumeSettings();
    }

    public void SetSFXVolume(float volume)
    {
        _sfxVolume = Mathf.Clamp01(volume);
        SaveVolumeSettings();
    }

    public void MuteBGM(bool mute)
    {
        _isBGMMuted = mute;
        _bgmSource.mute = mute || _isMasterMuted;
        SaveVolumeSettings();
    }

    public void MuteSFX(bool mute)
    {
        _isSFXMuted = mute;
        for (int i = 0; i < _sfxSources.Count; i++)
            _sfxSources[i].mute = mute || _isMasterMuted;
        SaveVolumeSettings();
    }

    public void MuteAll(bool mute)
    {
        _isMasterMuted = mute;
        _bgmSource.mute = mute || _isBGMMuted;
        for (int i = 0; i < _sfxSources.Count; i++)
            _sfxSources[i].mute = mute || _isSFXMuted;
        SaveVolumeSettings();
    }

    float GetActualBGMVolume()
    {
        return _masterVolume * _bgmVolume;
    }

    float GetActualSFXVolume()
    {
        return _masterVolume * _sfxVolume;
    }

    const string PrefMasterVolume = "AudioManager_MasterVolume";
    const string PrefBgmVolume = "AudioManager_BGMVolume";
    const string PrefSfxVolume = "AudioManager_SFXVolume";
    const string PrefMasterMuted = "AudioManager_MasterMuted";
    const string PrefBgmMuted = "AudioManager_BGMMuted";
    const string PrefSfxMuted = "AudioManager_SFXMuted";

    void SaveVolumeSettings()
    {
        PlayerPrefs.SetFloat(PrefMasterVolume, _masterVolume);
        PlayerPrefs.SetFloat(PrefBgmVolume, _bgmVolume);
        PlayerPrefs.SetFloat(PrefSfxVolume, _sfxVolume);
        PlayerPrefs.SetInt(PrefMasterMuted, _isMasterMuted ? 1 : 0);
        PlayerPrefs.SetInt(PrefBgmMuted, _isBGMMuted ? 1 : 0);
        PlayerPrefs.SetInt(PrefSfxMuted, _isSFXMuted ? 1 : 0);
        PlayerPrefs.Save();
    }

    void LoadVolumeSettings()
    {
        _masterVolume = PlayerPrefs.GetFloat(PrefMasterVolume, 0.5f);
        _bgmVolume = PlayerPrefs.GetFloat(PrefBgmVolume, 0.5f);
        _sfxVolume = PlayerPrefs.GetFloat(PrefSfxVolume, 0.5f);
        _isMasterMuted = PlayerPrefs.GetInt(PrefMasterMuted, 0) == 1;
        _isBGMMuted = PlayerPrefs.GetInt(PrefBgmMuted, 0) == 1;
        _isSFXMuted = PlayerPrefs.GetInt(PrefSfxMuted, 0) == 1;

        _bgmSource.volume = GetActualBGMVolume();
        _bgmSource.mute = _isMasterMuted || _isBGMMuted;
        for (int i = 0; i < _sfxSources.Count; i++)
            _sfxSources[i].mute = _isMasterMuted || _isSFXMuted;
    }

    async Task FadeVolume(AudioSource source, float from, float to, float duration)
    {
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            source.volume = Mathf.Lerp(from, to, elapsed / duration);
            await Task.Yield();
        }
        source.volume = to;
    }
}
