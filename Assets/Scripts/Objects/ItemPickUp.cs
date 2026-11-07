using UnityEngine;

public class ItemPickUp : MonoBehaviour, ActivityInterface
{
    [Header("itemPickUp")]
    [SerializeField] ItemData myItem;
    public KeyCode key => KeyCode.G;
    public string actionText => myItem.description;

    public void OnActivity()
    {
        bool isPickedUp = PlayerInventory.Instance.PickUpItem(myItem);

        if(isPickedUp)
        {
            //?? ????? ??? ?????? ??? ?? ??? ??
            SoundManager.Instance.PlayItemPickUp();
            if(myItem.itemType == ItemType.Camera)
                PlayerInventory.Instance.AcquireCamera();
            Destroy(gameObject);
        }
    }

   
}
