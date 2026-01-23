using Opsive.UltimateCharacterController.Character;
using Opsive.UltimateCharacterController.Character.Abilities.Items;
using System;
using UnityEngine;

namespace Scripts.Player
{
    public class CharacterModel
    {
        private GameObject _character;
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
    }
}