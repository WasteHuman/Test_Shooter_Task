using Opsive.UltimateCharacterController.Character;
using Opsive.UltimateCharacterController.Character.Abilities.Items;
using Opsive.UltimateCharacterController.Traits;
using System;
using System.Linq;
using UnityEngine;

namespace Scripts.Player
{
    public class CharacterModel
    {
        private readonly GameObject _character;
        private readonly int _itemIndex;

        public event Action OnItemEquipped;

        public CharacterModel(GameObject character, int itemIndex)
        {
            _character = character;
            _itemIndex = itemIndex;
        }

        public void EquipsTheItem()
        {
            if(_character.TryGetComponent<UltimateCharacterLocomotion>(out var characterLocomotion))
            {
                var equipUnequip = characterLocomotion.GetAbility<EquipUnequip>();
                if (equipUnequip != null)
                {
                    equipUnequip.StartEquipUnequip(_itemIndex);
                    OnItemEquipped?.Invoke();
                }  
            }
        }

        public void Diagnostics()
        {
            if (Input.GetKeyDown(KeyCode.N))
            {
                var health = _character.GetComponent<CharacterHealth>();
                health.Damage(health.HealthValue);
                Debug.Log($"Player was killed: {health.HealthValue}");
            }
        }
    }
}