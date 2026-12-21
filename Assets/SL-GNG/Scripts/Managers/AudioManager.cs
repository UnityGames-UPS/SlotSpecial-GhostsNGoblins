using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    internal static AudioManager Instance { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        _musicEnabled = PlayerPrefs.GetInt(PrefKeyMusic, 1) == 1;
        _sfxEnabled   = PlayerPrefs.GetInt(PrefKeysfx,   1) == 1;
        _musicVolume  = PlayerPrefs.GetFloat(PrefKeyMusicVol, 0.5f);
        _sfxVolume    = PlayerPrefs.GetFloat(PrefKeySfxVol,   1.0f);

        ApplyMusicVolume();
        ApplySfxVolume();
    }

    private const string PrefKeyMusic    = "audio_music_enabled";
    private const string PrefKeysfx      = "audio_sfx_enabled";
    private const string PrefKeyMusicVol = "audio_music_volume";
    private const string PrefKeySfxVol   = "audio_sfx_volume";

    [Header("Audio Sources")]
    [SerializeField] private AudioSource bgMusicSource;
    [SerializeField] private AudioSource uiSource;
    [SerializeField] private AudioSource wheelSegmentSource;
    [SerializeField] private AudioSource reserveSource;
    [SerializeField] private AudioSource spinLoopSource;
    [SerializeField] private AudioSource roundCueSource;
    [SerializeField] private AudioSource countUpSource;

    [Header("Audio Clips")]
    [SerializeField] private AudioClip clipGameMainBg;
    [SerializeField] private AudioClip clipUltraWheelBg;
    [SerializeField] private AudioClip clipBetPlusMinus;
    [SerializeField] private AudioClip clipMaxBetReached;
    [SerializeField] private AudioClip clipPrimaryActionButton;
    [SerializeField] private AudioClip clipGeneralButtonClick;
    [SerializeField] private AudioClip clipPopupOpenClose;
    [SerializeField] private AudioClip clipAutoplayPanelOpen;
    [SerializeField] private AudioClip clipReelStop;

    [Header("GNG Round Sounds")]
    [SerializeField] private AudioClip clipSpinLoop;
    [SerializeField] private AudioClip clipTension;
    [SerializeField] private AudioClip clipScatterSymbolLand;
    [SerializeField] private AudioClip clipUltraWheelSymbolLand;
    [SerializeField] private AudioClip clipUltraWheelTriggerBell;
    [SerializeField] private AudioClip clipUltraWheelPrizeLand;
    [SerializeField] private AudioClip clipWildSymbolLand;
    [SerializeField] private AudioClip clipScatterWheelHit;
    [SerializeField] private AudioClip clipScatterWheelSpin;
    [SerializeField] private AudioClip clipWildWin;
    [SerializeField] private AudioClip clipSmallWinWithCount;
    [SerializeField] private AudioClip clipCountUp;

    [Header("Debug Settings")]
    [SerializeField, Tooltip("Logs each symbol landing sound with its count for the current base spin.")]
    private bool logLandingSounds = false;

    private int landingSoundCount;
    private Component spinLoopOwner;
    private Tween countUpOwner;
    private Tween ultraWheelBellFade;
    private float ultraWheelBellGain = 1f;
    private const float UltraWheelBellFadeDuration = 0.25f;
    private readonly List<AudioSource> scatterSpinSources = new();

    internal float ScatterWheelHitDuration => clipScatterWheelHit != null ? clipScatterWheelHit.length : 0f;
    internal bool HasSmallWinCountSound => clipSmallWinWithCount != null && clipSmallWinWithCount.length > 0f;

    private bool _musicEnabled = true;
    private bool _sfxEnabled   = true;
    private float _musicVolume = 0.5f;
    private float _sfxVolume   = 1.0f;

    internal bool MusicEnabled => _musicEnabled;
    internal bool SfxEnabled   => _sfxEnabled;
    internal float MusicVolume => _musicVolume;
    internal float SfxVolume   => _sfxVolume;

    internal void SetMusicEnabled(bool on)
    {
        _musicEnabled = on;
        PlayerPrefs.SetInt(PrefKeyMusic, on ? 1 : 0);
        PlayerPrefs.Save();
        ApplyMusicVolume();
    }

    internal void SetSfxEnabled(bool on)
    {
        _sfxEnabled = on;
        PlayerPrefs.SetInt(PrefKeysfx, on ? 1 : 0);
        PlayerPrefs.Save();
        ApplySfxVolume();
    }

    internal void SetMusicVolume(float volume)
    {
        _musicVolume = Mathf.Clamp01(volume);
        PlayerPrefs.SetFloat(PrefKeyMusicVol, _musicVolume);
        PlayerPrefs.Save();
        ApplyMusicVolume();
    }

    internal void SetSfxVolume(float volume)
    {
        _sfxVolume = Mathf.Clamp01(volume);
        PlayerPrefs.SetFloat(PrefKeySfxVol, _sfxVolume);
        PlayerPrefs.Save();
        ApplySfxVolume();
    }

    private void ApplyMusicVolume()
    {
        if (bgMusicSource == null) return;
        bgMusicSource.volume = _musicEnabled ? _musicVolume : 0f;
    }

    private void ApplySfxVolume()
    {
        float v = _sfxEnabled ? _sfxVolume : 0f;
        if (uiSource           != null) uiSource.volume           = v;
        if (wheelSegmentSource != null) wheelSegmentSource.volume = v;
        if (reserveSource      != null) reserveSource.volume      = v;
        if (spinLoopSource     != null) spinLoopSource.volume     = v;
        ApplyRoundCueVolume();
        if (countUpSource      != null) countUpSource.volume      = v;
        foreach (var source in scatterSpinSources)
            if (source != null) source.volume = v;
    }

    private void ApplyRoundCueVolume()
    {
        if (roundCueSource != null)
            roundCueSource.volume = _sfxEnabled ? _sfxVolume * ultraWheelBellGain : 0f;
    }

    /// <summary>
    /// Uses UI source (AudioSource 2). If busy/playing, falls back to reserve source (AudioSource 4).
    /// </summary>
    private bool PlayUISound(AudioClip clip)
    {
        if (!_sfxEnabled || clip == null) return false;

        AudioSource source = uiSource;
        if ((source == null || source.isPlaying) && reserveSource != null)
            source = reserveSource;

        if (source == null || !source.isActiveAndEnabled) return false;

        source.PlayOneShot(clip);
        return true;
    }

    private void PlayLoop(AudioSource source, AudioClip clip)
    {
        if (source == null || clip == null) return;
        source.clip   = clip;
        source.loop   = true;
        source.volume = _musicEnabled ? _musicVolume : 0f;
        source.Play();
    }

    private void StopSource(AudioSource source)
    {
        if (source == null) return;
        source.Stop();
        source.loop = false;
        if (source == roundCueSource)
        {
            ultraWheelBellFade?.Kill();
            ultraWheelBellFade = null;
            ultraWheelBellGain = 1f;
            ApplyRoundCueVolume();
        }
    }

    // 1. Game Main BG
    internal void PlayBgMusic()
    {
        if (bgMusicSource == null || clipGameMainBg == null) return;
        if (bgMusicSource.isPlaying && bgMusicSource.clip == clipGameMainBg) return;

        PlayLoop(bgMusicSource, clipGameMainBg);
    }

    internal void PlayMainBg() => PlayBgMusic();

    internal void StopBgMusic()
    {
        StopSource(bgMusicSource);
    }

    // 2. Bet Plus / Bet Minus (one for both)
    internal void PlayBetPlusMinus()
    {
        PlayUISound(clipBetPlusMinus);
    }

    internal void PlayBetPlus()  => PlayBetPlusMinus();
    internal void PlayBetMinus() => PlayBetPlusMinus();

    // 3. Max Bet Reached
    internal void PlayMaxBetReached()
    {
        PlayUISound(clipMaxBetReached);
    }

    // 6. Spin / Stop / Take / AutoplayStop / WheelStart Btn Sound
    internal void PlayPrimaryActionButton()
    {
        PlayUISound(clipPrimaryActionButton != null ? clipPrimaryActionButton : clipGeneralButtonClick);
    }

    internal void PlaySpinStart()    => PlayPrimaryActionButton();
    internal void PlaySpinStop()     => PlayPrimaryActionButton();
    internal void PlayTakeButton()   => PlayPrimaryActionButton();
    internal void PlayAutoplayStop() => PlayPrimaryActionButton();
    internal void PlayWheelStart()   => PlayPrimaryActionButton();

    // 7. General Button Click
    internal void PlayButton()
    {
        PlayUISound(clipGeneralButtonClick);
    }

    internal void PlayGeneralButtonClick() => PlayButton();

    // 8. Popup Open Close Sound
    internal void PlayPopupOpenClose()
    {
        PlayUISound(clipPopupOpenClose != null ? clipPopupOpenClose : clipGeneralButtonClick);
    }

    internal void PlayPopupClose() => PlayPopupOpenClose();
    internal void PlayPopupOpen()  => PlayPopupOpenClose();

    // 9. Autoplay Panel Open Sound
    internal void PlayAutoplayPanelOpen()
    {
        PlayUISound(clipAutoplayPanelOpen != null ? clipAutoplayPanelOpen : clipPopupOpenClose);
    }

    // 14. Slot Reel Column Stop Sound
    internal void PlayReelStop()
    {
        PlayWheelSound(clipReelStop);
    }

    private void PlayWheelSound(AudioClip clip)
    {
        if (!_sfxEnabled || clip == null) return;
        if (wheelSegmentSource != null)
            wheelSegmentSource.PlayOneShot(clip);
        else
            PlayUISound(clip);
    }

    internal void StartSpinLoop(Component owner)
    {
        StopSource(roundCueSource);
        PlayRoundSound(spinLoopSource, clipSpinLoop, loop: true);
        spinLoopOwner = owner;
    }

    internal void StopSpinLoop(Component owner)
    {
        if (spinLoopOwner != owner) return;
        StopSource(spinLoopSource);
        spinLoopOwner = null;
    }

    internal void PlayTension()
    {
        if (clipTension != null)
            PlayRoundSound(roundCueSource, clipTension);
    }

    internal void StopTension()
    {
        if (roundCueSource != null && roundCueSource.clip == clipTension)
            StopSource(roundCueSource);
    }

    internal void ResetLandingSoundCount() => landingSoundCount = 0;

    internal void PlayReelLanding(bool hasScatter, bool hasUltraWheel, bool hasWild, int? reelNumber)
    {
        AudioClip landingClip = null;
        string landingSymbol = null;
        if (hasScatter && clipScatterSymbolLand != null)
        {
            landingClip = clipScatterSymbolLand;
            landingSymbol = "Scatter Wheel";
        }
        else if (hasUltraWheel && clipUltraWheelSymbolLand != null)
        {
            landingClip = clipUltraWheelSymbolLand;
            landingSymbol = "Ultra Wheel";
        }
        else if (hasWild && clipWildSymbolLand != null)
        {
            landingClip = clipWildSymbolLand;
            landingSymbol = "Wild";
        }

        if (!reelNumber.HasValue || landingClip == null)
            PlayReelStop();

        if (!PlayUISound(landingClip)) return;

        landingSoundCount++;
        if (logLandingSounds)
        {
            string stop = reelNumber.HasValue ? $"Reel {reelNumber.Value}" : "Quick Stop";
            Debug.Log($"[Landing SFX] #{landingSoundCount} | {stop} | {landingSymbol}", this);
        }
    }

    internal void PlayUltraWheelTriggerBell()
    {
        if (clipUltraWheelTriggerBell != null)
            PlayRoundSound(roundCueSource, clipUltraWheelTriggerBell);
    }

    internal void StartUltraWheelIntroAudio()
    {
        if (roundCueSource != null && roundCueSource.isPlaying && roundCueSource.clip == clipUltraWheelTriggerBell &&
            ultraWheelBellFade == null)
        {
            ultraWheelBellFade = DOVirtual.Float(ultraWheelBellGain, 0f, UltraWheelBellFadeDuration, gain =>
            {
                ultraWheelBellGain = gain;
                ApplyRoundCueVolume();
            }).SetEase(Ease.Linear).OnComplete(() =>
            {
                ultraWheelBellFade = null;
                StopSource(roundCueSource);
            });
        }

        if (bgMusicSource != null && (!bgMusicSource.isPlaying || bgMusicSource.clip != clipUltraWheelBg))
            PlayLoop(bgMusicSource, clipUltraWheelBg);
    }

    internal void EndUltraWheelAudio()
    {
        if (roundCueSource != null && clipUltraWheelTriggerBell != null && roundCueSource.clip == clipUltraWheelTriggerBell)
            StopSource(roundCueSource);

        if (bgMusicSource == null || !bgMusicSource.isPlaying || bgMusicSource.clip != clipUltraWheelBg) return;
        StopSource(bgMusicSource);
        PlayBgMusic();
    }

    internal void PlayUltraWheelPrizeLand() => PlayWheelSound(clipUltraWheelPrizeLand);
    internal void PlayScatterWheelHit() => PlayRoundSound(roundCueSource, clipScatterWheelHit);
    internal void BindScatterWheelSpinSound(Sequence spin, GameObject wheel, float landingTime)
    {
        if (clipScatterWheelSpin == null || clipScatterWheelSpin.length <= 0f) return;

        float playbackDuration = Mathf.Min(clipScatterWheelSpin.length, landingTime);
        AudioSource source = null;
        spin.InsertCallback(landingTime - playbackDuration, () =>
        {
            if (!_sfxEnabled) return;

            source = wheel.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.outputAudioMixerGroup = wheelSegmentSource != null
                ? wheelSegmentSource.outputAudioMixerGroup : uiSource?.outputAudioMixerGroup;
            source.volume = _sfxVolume;
            source.clip = clipScatterWheelSpin;
            // If the whole spin is shorter than the clip, play its ending.
            source.timeSamples = Mathf.Clamp(clipScatterWheelSpin.samples -
                Mathf.CeilToInt(playbackDuration * clipScatterWheelSpin.frequency), 0, clipScatterWheelSpin.samples - 1);
            scatterSpinSources.Add(source);
            source.Play();
        });
        spin.InsertCallback(landingTime, StopPlayback);
        spin.onKill += StopPlayback;

        void StopPlayback()
        {
            StopSource(source);
            scatterSpinSources.Remove(source);
            source = null;
        }
    }

    internal void PlayLineWin(bool includesWild) =>
        PlayRoundSound(roundCueSource, includesWild ? clipWildWin : clipSmallWinWithCount);

    internal void BindCountUpSound(Tween countUp)
    {
        countUp.OnStart(() =>
        {
            countUpOwner = countUp;
            if (clipCountUp != null)
                PlayRoundSound(countUpSource, clipCountUp, loop: countUp.Duration() > clipCountUp.length + 0.05f);
        });
        countUp.onComplete += () => StopCountUp(countUp);
        countUp.onKill += () => StopCountUp(countUp);
    }

    internal void StopCountUp(Tween countUp)
    {
        if (countUp == null || countUpOwner != countUp) return;
        StopSource(countUpSource);
        countUpOwner = null;
    }

    internal void StopRoundSounds()
    {
        StopSource(spinLoopSource);
        StopSource(roundCueSource);
        StopSource(countUpSource);
        StopSource(wheelSegmentSource);
        foreach (var source in scatterSpinSources)
            StopSource(source);
        scatterSpinSources.Clear();
        spinLoopOwner = null;
        countUpOwner = null;
    }

    private void PlayRoundSound(AudioSource source, AudioClip clip, bool loop = false)
    {
        if (source == null) return;
        StopSource(source);
        if (clip == null) return;

        source.clip = clip;
        source.loop = loop;
        source.time = 0f;
        source.Play();
    }

    private bool isForceMuted = false;

    internal void SetMuteAll(bool forceMute)
    {
        if (forceMute == isForceMuted) return;
        isForceMuted = forceMute;

        AudioListener.volume = forceMute ? 0f : 1f;
    }

    private void OnApplicationFocus(bool hasFocus)
    {
        SetMuteAll(!hasFocus);
    }

    private void OnApplicationPause(bool isPaused)
    {
        SetMuteAll(isPaused);
    }
}
