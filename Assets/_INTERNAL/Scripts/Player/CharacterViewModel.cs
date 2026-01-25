using System;

namespace Scripts.Player
{
    public class CharacterViewModel
    {
        private readonly CharacterModel _model;

        public event Action OnItemEquipped;

        public CharacterViewModel(CharacterModel model)
        {
            _model = model;
            _model.OnItemEquipped += HandleEquippedItem;
        }

        private void HandleEquippedItem() => OnItemEquipped?.Invoke();

        public void EquipsItem() => _model.EquipsTheItem();

        public void Diagnostics() => _model.Diagnostics();
    }
}