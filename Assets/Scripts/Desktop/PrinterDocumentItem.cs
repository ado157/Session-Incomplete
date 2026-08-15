using System;
using UnityEngine;
using UnityEngine.UI;

public sealed class PrinterDocumentItem : MonoBehaviour
{
    [SerializeField] private Button selectionButton;
    [SerializeField] private Image backgroundImage;
    [SerializeField] private Text fileNameText;
    [SerializeField] private Text summaryText;
    [SerializeField] private Text stateText;
    [SerializeField] private Color normalColor = Color.white;
    [SerializeField] private Color selectedColor = new Color(0.75f, 0.88f, 1f, 1f);
    [SerializeField] private Color printedColor = new Color(0.7f, 0.7f, 0.7f, 1f);

    private PrintableDocumentData document;
    private Action<PrintableDocumentData> onSelected;
    private bool isPrinted;
    private bool isListLocked;

    private void Awake()
    {
        selectionButton.onClick.AddListener(Select);
    }

    private void OnDestroy()
    {
        if (selectionButton != null)
        {
            selectionButton.onClick.RemoveListener(Select);
        }
    }

    public void Configure(PrintableDocumentData documentData, Action<PrintableDocumentData> selectionCallback)
    {
        document = documentData;
        onSelected = selectionCallback;
        fileNameText.text = document.DisplayName;

        if (summaryText != null)
        {
            summaryText.gameObject.SetActive(false);
        }

        SetPrinted(false);
        SetSelected(false);
    }

    public void SetSelected(bool selected)
    {
        if (!isPrinted)
        {
            backgroundImage.color = selected ? selectedColor : normalColor;
        }
    }

    public void SetPrinted(bool printed)
    {
        isPrinted = printed;
        stateText.text = printed ? "已打印" : "待打印";
        backgroundImage.color = printed ? printedColor : normalColor;
        RefreshInteractable();
    }

    public void SetListLocked(bool locked)
    {
        isListLocked = locked;
        RefreshInteractable();
    }

    private void Select()
    {
        if (!isPrinted && !isListLocked)
        {
            onSelected?.Invoke(document);
        }
    }

    private void RefreshInteractable()
    {
        selectionButton.interactable = !isPrinted && !isListLocked;
    }
}
