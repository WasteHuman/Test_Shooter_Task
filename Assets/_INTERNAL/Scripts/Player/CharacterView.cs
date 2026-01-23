using UnityEngine;

namespace Scripts.Player
{
    public class CharacterView : MonoBehaviour
    {
        private CharacterViewModel _viewModel;

        public void BindViewModel(CharacterViewModel viewModel)
        {
            _viewModel = viewModel;
            _viewModel.OnItemEquipped += HandleEquippedItem;
        }

        public void Begin()
        {
            _viewModel.EquipsItem();
        }

        private void HandleEquippedItem()
        {
            Debug.Log("Item Equipped");
        }
    }
}