using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;

namespace WaWaWW
{
    public enum GSFX
    {
        
    }
    public enum GMusic
    {

    }
    public enum GMixer
    {
        _MIXER_MASTER,
        _MIXER_MUSIC,
        _MIXER_SFX
    }
    public class AudioManager : MonoBehaviour
    {
        public static AudioManager Instance;

        //Mixers used
        [Header("Mixer Groups")]
        [SerializeField] private AudioMixer _Master = null;
        [SerializeField] private AudioMixerGroup _Music = null;
        [SerializeField] private AudioMixerGroup _SFX = null;
        
        [Header("SFX")]
        [SerializeField] AudioClip jump;

        [Header("Music")]
        [SerializeField] AudioClip music;
        //Other stuff
        private GameObject[] _sfxAudioPool;
        private int _sfxAudioPoolIndex = 0;
        private int _sfxAudioPoolSize = 12;
        private GameObject[] _musicClips;
        private int _musicClipsIndex = 0;

        void Awake()
        {
            DontDestroyOnLoad(gameObject);
            if (Instance != null)
                throw new System.ApplicationException("There should only be one AudioManager! The end times are near...");
            Instance = this;

            _sfxAudioPool = new GameObject[_sfxAudioPoolSize];
            for (int i = 0; i < _sfxAudioPoolSize; i++)
            {
                _sfxAudioPool[i] = new GameObject
                {
                    name = "SFX_Pool_" + i.ToString()
                };
                AudioSource aSource = _sfxAudioPool[i].AddComponent<AudioSource>();
                if (null != aSource)
                {
                    aSource.outputAudioMixerGroup = _SFX;
                    aSource.maxDistance = 1.5f;
                    aSource.minDistance = 0.1f;
                    aSource.spread = 0.5f;
                    aSource.spatialBlend = 0.5f;
                    aSource.rolloffMode = AudioRolloffMode.Linear;      
                    aSource.pitch = 1f;

                }

                // Don't ever want to destroy these!
                DontDestroyOnLoad(_sfxAudioPool[i]);

            }
            _musicClips = new GameObject[2];
            for (int i = 0; i < 2; i++)
            {
                _musicClips[i] = new GameObject
                {
                    name= "Music_Clip" + i.ToString()
                };
                AudioSource aSource = _musicClips[i].AddComponent<AudioSource>();
                if (null != aSource)
                {
                    aSource.outputAudioMixerGroup = _Music;
                    aSource.bypassEffects = true;
                    aSource.bypassListenerEffects = true;
                    aSource.bypassReverbZones = true;
                    aSource.loop = true;
                    aSource.spatialBlend = 0.0f;
                    aSource.rolloffMode = AudioRolloffMode.Custom;
                    aSource.minDistance = 0.1f;
                    aSource.maxDistance = 100000000000.0f;
                }

                DontDestroyOnLoad(_sfxAudioPool[i]);
            }
            _sfxAudioPoolIndex = 0;
            _musicClipsIndex = 0;
            
        }

        //Missing switch
        public void PlayAudio(GSFX sfx)
        {
            AudioSource aSFX = _sfxAudioPool[_sfxAudioPoolIndex].GetComponent<AudioSource>();
            aSFX.Play();
        }

    }
}
