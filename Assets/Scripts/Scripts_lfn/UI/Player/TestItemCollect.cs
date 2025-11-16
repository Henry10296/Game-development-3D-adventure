using UnityEngine;

public class TestItemCollect : MonoBehaviour
{
    public ItemCollectUIController itemUI;
    public Sprite testIcon1;
    public Sprite testIcon2;

    void Update()
    {
        // 按 1：捡到物品 A 1 个
        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            if (itemUI != null)
                itemUI.OnItemCollected("itemA", testIcon1, "古币", 1);
        }

        // 按 2：捡到物品 B 1 个
        if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            if (itemUI != null)
                itemUI.OnItemCollected("itemB", testIcon2, "破旧的竹简", 1);
        }
    }
}