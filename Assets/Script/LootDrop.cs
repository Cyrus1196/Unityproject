using UnityEngine;

public class LootDrop : MonoBehaviour
{
    [System.Serializable]
    public class LootItem
    {
        public GameObject prefab;
        [Range(0f, 1f)]
        public float dropChance; // 0.25 = 25%
    }

    public LootItem[] lootTable;

    public void DropLoot()
    {
        foreach (LootItem item in lootTable)
        {
            if (Random.value <= item.dropChance)
            {
                Instantiate(
                    item.prefab,
                    transform.position,
                    Quaternion.identity
                );
            }
        }
    }
}