using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class InventoryUI : MonoBehaviour
{
    [SerializeField] private Inventory Inventory;
    [SerializeField] private GameObject UIPrefab;
    [SerializeField] private Canvas ItemUiArea;
    private string[] InventoryItems;
    private string[] CurrentItems;
    private int CreatedUIelements = 0;
    private List<TextMeshProUGUI> ItemSlots;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        ItemSlots = new List<TextMeshProUGUI>();
        InventoryItems = Inventory.GetInventory();

        CreateUI(InventoryItems);
        CurrentItems = InventoryItems;

    }

    private void CreateUI(string[] Items)
    {
        
        foreach (string item in Items)
        {
            GameObject UiElement = Instantiate(UIPrefab, new Vector3(0, 600 - (80 * CreatedUIelements), 0), UIPrefab.transform.rotation, ItemUiArea.transform);
            CreatedUIelements++;           

            UiElement.GetComponentInChildren<TextMeshProUGUI>().text = item;
            ItemSlots.Add(UiElement.GetComponentInChildren<TextMeshProUGUI>());

        }

    }

    private void UpdateUi(string[] Items)
    {
        int index = 0;
        foreach(TextMeshProUGUI TextField in ItemSlots)
        {
            TextField.text = Items[index];
            index++;
        }
    }

    // Update is called once per frame
    void Update()
    {
        
        InventoryItems = Inventory.GetInventory();
        UpdateUi(InventoryItems);
            
        
        
        


    }
}
