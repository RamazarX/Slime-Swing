using UnityEngine;

namespace SlimeSwing.Core
{
    public class AudioManager : MonoBehaviour
    {
        public static AudioManager Instance { get; private set; }

        [Header("Audio Clips")]
        [SerializeField] private AudioClip bgMusic;
        [SerializeField] private AudioClip grappleClip;
        [SerializeField] private AudioClip winClip;
        [SerializeField] private AudioClip loseClip;
        [SerializeField] private AudioClip clickClip;

        [Header("Volumes")]
        [SerializeField, Range(0f, 1f)] private float musicVolume = 0.45f;
        [SerializeField, Range(0f, 1f)] private float sfxVolume = 0.85f;

        private AudioSource musicSource;
        private AudioSource sfxSource;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);

            musicSource = gameObject.AddComponent<AudioSource>();
            musicSource.loop = true;
            musicSource.playOnAwake = false;

            sfxSource = gameObject.AddComponent<AudioSource>();
            sfxSource.playOnAwake = false;

            ApplyMusicState();
        }

        public void ApplyMusicState()
        {
            bool musicOn = SettingsManager.MusicOn;
            musicSource.volume = musicOn ? musicVolume : 0f;

            if (musicOn && bgMusic != null && !musicSource.isPlaying)
            {
                musicSource.clip = bgMusic;
                musicSource.Play();
            }
            else if (!musicOn && musicSource.isPlaying)
            {
                musicSource.Pause();
            }
        }

        public void PlaySFX(AudioClip clip)
        {
            if (!SettingsManager.SoundOn || clip == null) return;
            sfxSource.PlayOneShot(clip, sfxVolume);
        }

        public void PlayGrapple() => PlaySFX(grappleClip);
        public void PlayWin() => PlaySFX(winClip);
        public void PlayLose() => PlaySFX(loseClip);
        public void PlayClick() => PlaySFX(clickClip);

        public void Vibrate()
        {
            if (!SettingsManager.VibrationOn) return;
#if UNITY_ANDROID || UNITY_IOS
            Handheld.Vibrate();
#endif
        }
    }
}
