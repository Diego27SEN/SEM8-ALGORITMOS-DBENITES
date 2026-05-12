using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.InputSystem;

public class GameManager : MonoBehaviour
{
    [Title("Loot Configuration")]
    [TableList]
    [SerializeField] private List<LootEntry> lootConfiguration;

    [Header("Input System")]
    private InputSystem_Actions inputActions;

    private Dictionary<ItemQuality, List<ItemData>> lootDictionary;

    private void Awake()
    {
        lootDictionary = new Dictionary<ItemQuality, List<ItemData>>();
        foreach (var entry in lootConfiguration)
        {
            if (!lootDictionary.ContainsKey(entry.quality))
            {
                lootDictionary[entry.quality] = new List<ItemData>();
            }

            lootDictionary[entry.quality].AddRange(entry.items);
        }

        inputActions = new InputSystem_Actions();
    }

    private void OnEnable()
    {
        inputActions.Player.Common.performed += SpawnLootCommon;
        inputActions.Player.Common.Enable();

        inputActions.Player.Rare.performed += SpawnLootRare;
        inputActions.Player.Rare.Enable();

        inputActions.Player.Epic.performed += SpawnLootEpic;
        inputActions.Player.Epic.Enable();

        inputActions.Player.Legendary.performed += SpawnLootLegendary;
        inputActions.Player.Legendary.Enable();
    }

    private void OnDisable()
    {
        inputActions.Player.Common.performed -= SpawnLootCommon;
        inputActions.Player.Common.Disable();

        inputActions.Player.Rare.performed -= SpawnLootRare;
        inputActions.Player.Rare.Disable();

        inputActions.Player.Epic.performed -= SpawnLootEpic;
        inputActions.Player.Epic.Disable();

        inputActions.Player.Legendary.performed -= SpawnLootLegendary;
        inputActions.Player.Legendary.Disable();
    }
    private void SpawnLootCommon(InputAction.CallbackContext context)
    {
        ItemData randomItem = GetRandomItem(ItemQuality.Common);

        if (randomItem != null)
        {
            Debug.Log("Arma Comun obtenida" + randomItem.nombre);
        }
    }
    private void SpawnLootRare(InputAction.CallbackContext context)
    {
        ItemData randomItem = GetRandomItem(ItemQuality.Rare);

        if (randomItem != null)
        {
            Debug.Log(" Arma Rara obtenida" + randomItem.nombre);
        }
    }

    private void SpawnLootEpic(InputAction.CallbackContext context)
    {
        ItemData randomItem = GetRandomItem(ItemQuality.Epic);

        if (randomItem != null)
        {
            Debug.Log(" Arma Epica obtenida" + randomItem.nombre);
        }
    }

    private void SpawnLootLegendary(InputAction.CallbackContext context)
    {
        ItemData randomItem = GetRandomItem(ItemQuality.Legendary);

        if (randomItem != null)
        {
            Debug.Log("Arma Legendaria obtenida" + randomItem.nombre);
        }
    }
    public ItemData GetRandomItem(ItemQuality quality)
    {
        if (lootDictionary.ContainsKey(quality) && lootDictionary[quality].Count > 0)
        {
            List<ItemData> items = lootDictionary[quality];
            return items[Random.Range(0, items.Count)];
        }
        return null;
    }
}
