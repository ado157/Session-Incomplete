using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public sealed class FileDocumentItem : MonoBehaviour, IPointerClickHandler
{
    [SerializeField] private Text fileNameText;
    [SerializeField] private Text fileTypeText;
    [SerializeField] private Text fileSizeText;

    private PrintableDocumentData document;
    private Action<PrintableDocumentData> onOpenRequested;

    public void Configure(PrintableDocumentData documentData, Action<PrintableDocumentData> openCallback)
    {
        document = documentData;
        onOpenRequested = openCallback;
        fileNameText.text = document.DisplayName;
        fileTypeText.text = document.FileType;
        fileSizeText.text = document.FileSize;
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.clickCount == 2 && document != null)
        {
            onOpenRequested?.Invoke(document);
        }
    }
}
