using UnityEngine;

namespace Scripts.Player
{
    public class CharacterView : MonoBehaviour
    {
        private CharacterViewModel _viewModel;

        public void BindViewModel(CharacterViewModel viewModel)
        {
            _viewModel = viewModel;
        }

        private void Update() => _viewModel?.Diagnostics();
    }
}