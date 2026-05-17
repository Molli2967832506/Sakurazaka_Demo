using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class InnerPage : MonoBehaviour
{
    [Header("UI Controls")]
    public Text descriptionText;
    public TMP_Text descriptionTMPText;
    public Button startButton;
    public Button closeButton;
    public Button outsideClickButton;
    public UnityEvent onRequestClose;

    private void Awake()
    {
        EnsureDescriptionText();
    }

    private void Start()
    {
        if (closeButton != null)
            closeButton.onClick.AddListener(OnCloseRequested);

        if (outsideClickButton != null)
            outsideClickButton.onClick.AddListener(OnCloseRequested);

        ClosePanel();
    }

    private void OnCloseRequested()
    {
        onRequestClose?.Invoke();
        ClosePanel();
    }

    public void OpenPanel()
    {
        gameObject.SetActive(true);
    }

    public void ClosePanel()
    {
        gameObject.SetActive(false);
    }

    public void UpdateUI(string message, bool isButtonInteractable)
    {
        EnsureDescriptionText();

        if (descriptionText != null)
            descriptionText.text = message;

        if (descriptionTMPText != null)
            descriptionTMPText.text = message;

        if (startButton != null)
            startButton.interactable = isButtonInteractable;
    }

    private void EnsureDescriptionText()
    {
        if (descriptionText == null)
            descriptionText = GetComponentInChildren<Text>(true);

        if (descriptionTMPText == null)
            descriptionTMPText = GetComponentInChildren<TMP_Text>(true);
    }
}
