using Scripts.Player;
using UnityEngine;

namespace Scripts
{
    public class EntryPoint : MonoBehaviour
    {
        [SerializeField] private CharacterView _characterView;
        [SerializeField] private int _itemIndex;

        private void Start()
        {
            var model = new CharacterModel(_characterView.gameObject, _itemIndex);
            var viewModel = new CharacterViewModel(model);

            _characterView.BindViewModel(viewModel);
            _characterView.Begin();
        }
    }
}