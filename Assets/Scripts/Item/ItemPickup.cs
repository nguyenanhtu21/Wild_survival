using UnityEngine;

public class ItemPickup : MonoBehaviour, IInteractable
{
    public ItemData data;

    public string GetPrompt()
    {
        return $"[E]: Nhặt {data.itemName}";
    }

    public void Interact(GameObject interactor)
    {
        Debug.Log($"{interactor.name} đã nhặt {data.itemName}");
        UIManager.Instance.ShowNotification(data.itemName);
        Destroy(gameObject);
    }
}