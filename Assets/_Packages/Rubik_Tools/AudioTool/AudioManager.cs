using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioManager : ManagerBase<AudioManager>
{
    private AudioSource _bgmSource;
    private AudioSource _sfxSource;
    private bool _isBgmEnabled = true;
    private bool _isSfxEnabled = true;
    public bool IsBgmEnabled => _isBgmEnabled;
    public bool IsSfxEnabled => _isSfxEnabled;
    private Action<bool> _onBgmEnableChanged;
    private Action<bool> _onSfxEnableChanged;

    private Dictionary<string, AudioClip> _clipsCatch;
    private List<AudioOb> waterAudioPool = new List<AudioOb>();
    private AudioOb audioObPrefab;

    public override void Init()
    {
        _clipsCatch = new Dictionary<string, AudioClip>();
        _bgmSource = transform.GetObComponent<AudioSource>();
        _sfxSource = transform.GetChild(0).GetObComponent<AudioSource>();
        LoadAudioEnablePlayerPref();
        EventManager.Instance.AddEvent(EventNameStr.PlaySFX, PlaySFX);
        PlayBGM(StrConstants.AudioClipPath.Bgm);
        audioObPrefab = AssetsManager.Instance.LoadAssetImmediate<AudioOb>(StrConstants.Prefabs.AuidoObPath);
        for (int i = 0; i < 5; i++)
        {
            CreatWaterAudio();
        }
    }





    private void LoadAudioEnablePlayerPref()
    {
        _isBgmEnabled = PlayerPrefs.GetInt("IsBgmEnabled", 1) == 1;
        _isSfxEnabled = PlayerPrefs.GetInt("IsSfxEnabled", 1) == 1;
        _onBgmEnableChanged?.Invoke(_isBgmEnabled);
        _onSfxEnableChanged?.Invoke(_isSfxEnabled);
        _bgmSource.volume = _isBgmEnabled ? 1 : 0;
        _sfxSource.volume = _isSfxEnabled ? 1 : 0;
    }

    public void PlayBGM(string bgmPath)
    {
        var newClip = GetFromCatch(bgmPath);

        if (_bgmSource.clip == newClip)
            return;

        _bgmSource.clip = newClip;
        _bgmSource.loop = true;
        _bgmSource.Play();
    }

    public void SetBGMVolume(float volume)
    {
        if (_isBgmEnabled)
        {
            _bgmSource.volume = volume;
        }
    }


    private float lastPlayTime;
    public void PlaySFX(string sfxPath)
    {
        if (!_isSfxEnabled)
            return;
        if (Time.time - lastPlayTime < 0.01f)
            return;

        _sfxSource.PlayOneShot(GetFromCatch(sfxPath));
        lastPlayTime = Time.time;

    }

    public void SwitchBgmEnable()
    {
        _isBgmEnabled = !_isBgmEnabled;
        if (!_isBgmEnabled)
        {
            _bgmSource.volume = 0;
        }
        else
        {
            _bgmSource.volume = 1;
        }


        PlayerPrefs.SetInt("IsBgmEnabled", _isBgmEnabled ? 1 : 0);

        _onBgmEnableChanged?.Invoke(_isBgmEnabled);
    }

    public void SwitchSfxEnable()
    {
        _isSfxEnabled = !_isSfxEnabled;
        if (!_isSfxEnabled)
        {
            _sfxSource.volume = 0;
        }
        else
        {
            _sfxSource.volume = 1;
            PlaySFX(StrConstants.AudioClipPath.Click);
        }

        PlayerPrefs.SetInt("IsSfxEnabled", _isSfxEnabled ? 1 : 0);


        _onSfxEnableChanged?.Invoke(_isSfxEnabled);
    }

    public void PlayWater()
    {
        PlaySFX(StrConstants.AudioClipPath.WaterList[UnityEngine.Random.Range(0,4)]);
    }
    public void StopWater()
    {
        _sfxSource.Stop();
    }


    private AudioClip GetFromCatch(string clipPath)
    {
        if (!_clipsCatch.ContainsKey(clipPath))
            _clipsCatch.Add(clipPath, AssetsManager.Instance.LoadAssetImmediate<AudioClip>(clipPath));

        return _clipsCatch[clipPath];
    }

    public void RegisterOnBgmSwitch(Action<bool> onBgmEnableChanged)
    {
        _onBgmEnableChanged += onBgmEnableChanged;
        onBgmEnableChanged?.Invoke(_isBgmEnabled);
    }

    public void RegisterOnSfxSwitch(Action<bool> onSfxEnableChanged)
    {
        _onSfxEnableChanged += onSfxEnableChanged;
        onSfxEnableChanged?.Invoke(_isSfxEnabled);
    }

    public void PlayWater(float stopTime)
    {
        if (waterAudioPool.Count > 0)
        {
            var ob = waterAudioPool[0];
            ob.Acitve(GetFromCatch(StrConstants.AudioClipPath.WaterList[UnityEngine.Random.Range(0, 4)]), stopTime);
            waterAudioPool.RemoveAt(0);
        }
    }

    private void CreatWaterAudio()
    {
        var ob = Instantiate<AudioOb>(audioObPrefab, this.transform);
        AddWaterAudio(ob);
        ob.gameObject.SetActive(false);
    }

    public void AddWaterAudio(AudioOb audioOb ) => waterAudioPool.Add(audioOb);
}
