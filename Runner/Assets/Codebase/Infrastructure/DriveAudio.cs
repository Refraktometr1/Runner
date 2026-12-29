using Codebase.Data;
using CodeBase.Infrastructure.Services.SaveLoad;
using CodeBase.Logic;
using CodeBase.Logic.Player;
using UnityEngine;

namespace CodeBase.Infrastructure
{
    public sealed class DriveAudio : MonoBehaviour
    {
        private static readonly string[] Tracks = { "Suburbs", "Countryside", "Highway", "Sunset" };
        internal static DriveAudio Current { get; private set; }
        private AudioSource _music, _motor, _effects, _keys;
        // Five notes, each a semitone higher, starting three semitones below the original.
        private static readonly float[] CoinPitches = { .8409f, .8909f, .9439f, 1f, 1.0595f };
        private readonly AudioSource[] _chimes = new AudioSource[2];
        private AudioClip _tap, _impact;
        private float _lastCoin = float.NegativeInfinity;
        private int _note, _voice;
        private PlayerVehicle _car;
        private RoadCourse _course;
        private float _health, _previousX;

        private void Awake()
        {
            DriveOptions.Load();
            Current = this;
            _music = Channel();
            _motor = Channel();
            _motor.loop = true;
            _motor.clip = Load("Engine");
            _effects = Channel();
            _keys = Channel();
            _keys.ignoreListenerPause = true;
            _tap = Load("Tap");
            _impact = Load("Impact");
            var coin = Load("Coin");
            for (int i = 0; i < _chimes.Length; i++)
            {
                _chimes[i] = Channel();
                _chimes[i].clip = coin;
            }
            ApplyVolume();
        }

        private AudioSource Channel()
        {
            var source = gameObject.AddComponent<AudioSource>();
            source.playOnAwake = false;
            return source;
        }

        internal void ApplyVolume()
        {
            _music.volume = .103f*DriveOptions.Music;
            _motor.volume = .016f*DriveOptions.Effects;
            _effects.volume = .165f*DriveOptions.Effects;
            foreach (var chime in _chimes) chime.volume = .5f*_effects.volume;
            _keys.volume = .087f*DriveOptions.Effects;
        }

        private static AudioClip Load(string name) => Resources.Load<AudioClip>("Audio/"+name);

        internal void Tap() => _keys.PlayOneShot(_tap);

        internal void StartDrive(PlayerVehicle car, RoadCourse course)
        {
            _car = car;
            _course = course;
            _previousX = car.transform.position.x;
            _health = car.Current;
            course.CoinsChanged += Chime;
            car.ChangeHealth += Impact;
            Play(Tracks[StageCatalog.Chapter(course.Level)],true);
            _motor.pitch = .72f;
            _motor.Play();
        }

        private void Update()
        {
            if (!_car || Time.deltaTime <= 0) return;
            float x = _car.transform.position.x;
            float speed = Mathf.Min(1,Mathf.Abs(x-_previousX)/(Time.deltaTime*12));
            _previousX = x;
            float pitch = _car.IsProtected ? .84f : 1.04f+.14f*speed+.024f*Mathf.Sin(Time.time*3);
            _motor.pitch = Mathf.MoveTowards(_motor.pitch,pitch,Time.deltaTime*.86f);
        }

        private void Chime()
        {
            // Pickups are 0.2 s apart. Missing one leaves a gap of at least 0.4 s.
            float now = Time.fixedTime;
            if (now - _lastCoin > .3f) _note = 0;
            _lastCoin = now;
            // Let the previous note ring out without changing its pitch or the impact sound.
            var source = _chimes[_voice];
            source.pitch = CoinPitches[_note];
            source.Play();
            _voice = (_voice + 1) % _chimes.Length;
            _note = (_note + 1) % CoinPitches.Length;
        }

        private void Impact()
        {
            if (_car.Current < _health) _effects.PlayOneShot(_impact);
            _health = _car.Current;
        }

        internal void StopDrive()
        {
            if (_course) _course.CoinsChanged -= Chime;
            if (_car) _car.ChangeHealth -= Impact;
            _course = null;
            _car = null;
            _motor.Stop();
            _music.Stop();
            foreach (var chime in _chimes) chime.Stop();
            _lastCoin = float.NegativeInfinity;
        }

        internal void Result(bool won) => Play(won ? "Win" : "Loss",false);

        private void Play(string clip, bool loop)
        {
            _music.clip = Load(clip);
            _music.loop = loop;
            _music.Play();
        }

        private void OnDestroy()
        {
            StopDrive();
            if (Current == this) Current = null;
        }
    }
}
