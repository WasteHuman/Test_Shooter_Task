using Opsive.UltimateCharacterController.Items;
using Opsive.UltimateCharacterController.Items.Actions;

namespace Scripts
{
    public static class ItemExtensions
    {
        public static T GetItemAction<T>(this Item item) where T : ItemAction
        {
            if (item.ItemActions == null) return null;

            foreach(var action in item.ItemActions)
            {
                if (action is T result)
                    return result;
            }

            return null;
        }
    }
}