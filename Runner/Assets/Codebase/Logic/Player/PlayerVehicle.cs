using System;
using Codebase.Data;
using CodeBase.Infrastructure.Services.PersistentProgress;
using UnityEngine;

namespace CodeBase.Logic.Player
{
    [RequireComponent(typeof(HeroMove))]
    public sealed class PlayerVehicle : MonoBehaviour, IHealth, ISavedProgressReader
    {
        [Serializable]
        public struct Car
        {
            public GameObject Model;
            [Range(1, 3)] public int Hearts;
            [Min(0)] public int RequiredStars;
        }

        private const double ProtectionSeconds = 1.5;
        [SerializeField] private GameObject _starterModel;
        [SerializeField] private Car[] _cars;

        private GameObject _alternateModel;
        private float _current = 1;
        private float _max = 1;
        private double _protectedUntil;

        public event Action ChangeHealth;
        public bool TookDamage { get; private set; }
        public int CarCount => _cars.Length;
        public Car GetCar(int number) => _cars[number - 1];
        public bool IsProtected => _current > 0 && Time.timeAsDouble < _protectedUntil;

        public float Current
        {
            get => _current;
            set
            {
                float hearts = Mathf.Clamp(Mathf.Round(value), 0f, _max);
                if (hearts == _current || float.IsNaN(hearts))
                    return;

                _current = hearts;
                GetComponent<HeroMove>().enabled = hearts > 0;
                ChangeHealth?.Invoke();
            }
        }

        public float Max
        {
            get => _max;
            set
            {
                float hearts = Mathf.Clamp(Mathf.Round(value), 1f, 3f);
                if (hearts == _max || float.IsNaN(hearts))
                    return;

                _max = hearts;
                _current = Mathf.Min(_current, hearts);
                ChangeHealth?.Invoke();
            }
        }

        public void LoadProgress(PlayerProgress progress)
        {
            if (progress.SelectedCar < 1 || progress.SelectedCar > _cars.Length ||
                GetCar(progress.SelectedCar).RequiredStars > progress.Campaign.Stars)
                progress.SelectedCar = 1;
            BeginAttempt(progress.SelectedCar);
        }

        public void BeginAttempt(int carNumber)
        {
            Car car = _cars[carNumber - 1];
            SetModel(carNumber == 1 ? null : car.Model);
            _current = _max = car.Hearts;
            _protectedUntil = 0;
            TookDamage = false;
            GetComponent<HeroMove>().enabled = true;
            ChangeHealth?.Invoke();
        }

        public void TakeDamage(float damage)
        {
            if (!(damage > 0) || _current <= 0 || IsProtected)
                return;

            TookDamage = true;
            float remaining = _current - Mathf.Ceil(damage);
            if (remaining > 0)
                _protectedUntil = Time.timeAsDouble + ProtectionSeconds;
            Current = remaining;
        }

        private void OnTriggerEnter(Collider other)
        {
            var obstacle = other.GetComponentInParent<RoadObstacle>();
            if (obstacle != null && obstacle.isActiveAndEnabled)
                TakeDamage(1);
        }

        private void SetModel(GameObject prefab)
        {
            if (_alternateModel != null)
            {
                _alternateModel.SetActive(false);
                Destroy(_alternateModel);
            }

            _starterModel.SetActive(prefab == null);
            if (prefab == null)
                return;

            // The player root owns movement and the single gameplay hitbox.
            _alternateModel = Instantiate(prefab, transform, false);
            foreach (var collider in _alternateModel.GetComponentsInChildren<Collider>(true))
                collider.enabled = false;
            foreach (var body in _alternateModel.GetComponentsInChildren<Rigidbody>(true))
            {
                body.isKinematic = true;
                body.detectCollisions = false;
            }
        }
    }
}
