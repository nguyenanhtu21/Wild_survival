using UnityEngine;
using TMPro;
using System.Collections;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance;
    public TextMeshProUGUI promptText;
    public GameObject pickupPromtUI;

    public GameObject pickupNotification;
    public TextMeshProUGUI notificationText;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);

        HidePrompt();
    }

    public void ShowPrompt(string message)
    {
        promptText.text = message;
        pickupPromtUI.SetActive(true);
    }

    public void HidePrompt()
    {
        pickupPromtUI.SetActive(false);
    }

    public void ShowNotification(string message)
    {
        notificationText.text = $"Đã nhặt {message}";
        pickupNotification.SetActive(true);
        StopAllCoroutines();
        StartCoroutine(HideAfterSeconds(3f));
    }

    private IEnumerator HideAfterSeconds(float time)
    {
        yield return new WaitForSeconds(time);
        pickupNotification.SetActive(false);
    }
}
