using UnityEngine;
using System;

namespace GS
{
    public class CharacterExtraManager : MonoBehaviour
    {
        private int _currentStamina;
        private int _maxStamina;

        public event Action<int, int> OnStaminaChanged; // Event for current stamina (old and new values)
        public event Action<int, int> OnMaxStaminaChanged; // Event for max stamina (old and new values)


        private void Start()
        {
            // Example initialization
            MaxStamina = 100;
            CurrentStamina = MaxStamina;
        }
        public int CurrentStamina
        {
            get => _currentStamina;
            set
            {
                if (_currentStamina != value)
                {
                    int oldStamina = _currentStamina;
                    _currentStamina = value;
                    OnStaminaChanged?.Invoke(oldStamina, _currentStamina); // Notify listeners
                }
            }
        }

        public int MaxStamina
        {
            get => _maxStamina;
            set
            {
                if (_maxStamina != value)
                {
                    int oldMaxStamina = _maxStamina;
                    _maxStamina = value;
                    OnMaxStaminaChanged?.Invoke(oldMaxStamina, _maxStamina); // Notify listeners
                }
            }
        }

        
    }




}
