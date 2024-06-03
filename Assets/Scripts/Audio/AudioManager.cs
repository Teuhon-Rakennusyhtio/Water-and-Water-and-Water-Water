using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Audio;

namespace WaWaWW
{
    public enum GSFX
    {
        _JUMP,
        _DASH_1,
        _DASH_2
    }
    public enum GMusic
    {
        _MUSIC_CLIP,
        _MUSIC_CLIP_2
    }
    public enum GMixer
    {
        _MIXER_MASTER,
        _MIXER_MUSIC,
        _MIXER_SFX,
        _MIXER_UNDERWATER
    }
    public class AudioManager : MonoBehaviour
    {
        public static AudioManager Instance;

        //Mixers used
        [Header("Mixer Groups")]
        [SerializeField] private AudioMixer _Master = null;
        [SerializeField] private AudioMixerGroup _Music = null;
        [SerializeField] private AudioMixerGroup _SFX = null;
        [SerializeField] private AudioMixerGroup _Underwater_SFX = null;
        
        [Header("SFX")]
        [SerializeField] AudioClip _Jump;
        [SerializeField] AudioClip _Dash_1;
        [SerializeField] AudioClip _Dash_2;

        [Header("Music")]
        [SerializeField] AudioClip _MusicClip;
        [SerializeField] AudioClip _MusicClip_2;
        //Other stuff
        private GameObject[] _sfxAudioPool;
        private int _sfxAudioPoolIndex = 0;
        private int _sfxAudioPoolSize = 12;
        private GameObject[] _musicPool;
        private int _musicPoolIndex = 0;
        private int _musicPoolPreviousIndex = 0;
        private int _musicPoolSize = 2;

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
            _musicPool = new GameObject[2];
            for (int i = 0; i < 2; i++)
            {
                _musicPool[i] = new GameObject
                {
                    name= "Music_Clip" + i.ToString()
                };
                AudioSource aSource = _musicPool[i].AddComponent<AudioSource>();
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
            _musicPoolIndex = 0;
            
        }


        public void PlayAudio(GSFX sfx, Vector3 vPos, float pitch = 1f)
        {
            AudioSource aSFX = _sfxAudioPool[_sfxAudioPoolIndex].GetComponent<AudioSource>();
            switch(sfx)
            {
                case GSFX._JUMP: aSFX.clip = _Jump; break;
                case GSFX._DASH_1: aSFX.clip = _Dash_1; break;
                case GSFX._DASH_2: aSFX.clip = _Dash_2; break;
            }
            aSFX.pitch = pitch;
            _sfxAudioPool[_sfxAudioPoolIndex].transform.position = vPos;
            aSFX.Play();
            _sfxAudioPoolIndex++;
            if(_sfxAudioPoolIndex >= _sfxAudioPoolSize) _sfxAudioPoolIndex = 0;
        }

        public void GoUnderWater()
        {
            foreach (GameObject g in _sfxAudioPool)
            {
                g.GetComponent<AudioSource>().outputAudioMixerGroup = _Underwater_SFX;
            }
        }

        public void GoOutOfWater()
        {
            foreach (GameObject g in _sfxAudioPool)
            {
                g.GetComponent<AudioSource>().outputAudioMixerGroup = _SFX;
            }
        }

        public void PlayMusic(GMusic musicClip)
        {
            AudioSource aMusic = _musicPool[_musicPoolIndex].GetComponent<AudioSource>();
            switch(musicClip)
                {
                    case GMusic._MUSIC_CLIP: aMusic.clip = _MusicClip; break;
                    case GMusic._MUSIC_CLIP_2: aMusic.clip = _MusicClip_2; break;
                } 
            if (_musicPoolIndex > 0)
            {
                _musicPool[_musicPoolPreviousIndex].GetComponent<AudioSource>().Stop();
                _musicPoolPreviousIndex++;
            } else
            {
                _musicPool[_musicPoolSize-1].GetComponent<AudioSource>().Stop();
                _musicPoolPreviousIndex = 0;
            }
            
            aMusic.Play();
            _musicPoolIndex++;
            if(_musicPoolIndex >= _musicPoolSize) _musicPoolIndex = 0;
        }

    }
}
