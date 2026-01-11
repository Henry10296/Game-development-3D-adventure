using UnityEngine;

public class TestItemCollect : MonoBehaviour
{
    public ItemCollectUIController itemUI;

    public Sprite iconSword;
    public Sprite iconPotion;
    public Sprite iconCoin;
    public Sprite iconScroll;
    public Sprite iconGem;

    private void Update()
    {
        if (itemUI == null) return;

        // 1: Sword
        if (Input.GetKeyDown(KeyCode.Alpha6))
        {
            itemUI.OnItemCollected("sword", iconSword, "Rusty Sword", 1);
        }

        // 2: Potion
        if (Input.GetKeyDown(KeyCode.Alpha7))
        {
            itemUI.OnItemCollected("potion", iconPotion, "Healing Potion", 1);
        }

        // 3: Coin
        if (Input.GetKeyDown(KeyCode.Alpha8))
        {
            itemUI.OnItemCollected("coin", iconCoin, "Ancient Coin", 3);
        }

        // 4: Scroll
        if (Input.GetKeyDown(KeyCode.Alpha9))
        {
            itemUI.OnItemCollected("scroll", iconScroll, "Old Scroll", 1);
        }

        // 5: Gem
        if (Input.GetKeyDown(KeyCode.Alpha0))
        {
            itemUI.OnItemCollected("gem", iconGem, "Spirit Gem", 1);
        }
    }
}