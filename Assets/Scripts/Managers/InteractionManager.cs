using Microsoft.Unity.VisualStudio.Editor;
using TMPro;
using UnityEngine;

public class InteractionManager : MonoBehaviour
{
    [SerializeField] private float interactRange = 3f;
    [SerializeField] private Camera playerCamera;

    private IInteractable currentTarget;

    void Update()
    {
        CheckForInteractable();

        if (currentTarget != null && Input.GetKeyDown(KeyCode.E))
        {
            currentTarget.Interact(gameObject);
        }
    }

    void CheckForInteractable()
    {
        Ray ray = new Ray(playerCamera.transform.position, playerCamera.transform.forward);
        if (Physics.Raycast(ray, out RaycastHit hit, interactRange))
        {
            currentTarget = hit.collider.GetComponent<IInteractable>();

            if (currentTarget != null)
            {
                UIManager.Instance.ShowPrompt(currentTarget.GetPrompt());
                return;
            }
        }

        currentTarget = null;
        UIManager.Instance.HidePrompt();
    }
}
