using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;

namespace WaWaWW
{
    public enum ESfx
    {
        
    }
    public enum EMusic
    {

    }
    public enum EMixer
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
        private int _sfxAudioPoolSize = 12;
        private GameObject[] _musicAudioClips;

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
                AudioSource gc = _sfxAudioPool[i].AddComponent<AudioSource>();
                if (null != gc)
                {
                    gc.outputAudioMixerGroup = _SFX;
                    gc.maxDistance = 1.5f;                        
                    gc.minDistance = 0.1f;
                    gc.spread = 0.5f;
                    gc.spatialBlend = 0.5f;                       
                    gc.rolloffMode = AudioRolloffMode.Linear;      
                    gc.pitch = 1f;

                }

                // Don't ever want to destroy these!
                DontDestroyOnLoad(_sfxAudioPool[i]);

            }
            
        }

    }
}
