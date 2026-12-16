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
        private AudioClip _coin, _tap, _impact;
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
            _coin = Load("Coin");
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

        private void Chime() => _effects.PlayOneShot(_coin,.6f);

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
