using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public sealed class PrinterController : MonoBehaviour
{
    [Header("Documents")]
    [SerializeField] private PrintableDocumentData[] documents;
    [SerializeField] private PrinterDocumentItem documentItemPrefab;
    [SerializeField] private Transform documentListContent;

    [Header("Controls")]
    [SerializeField] private Button printButton;

    [Header("Status")]
    [SerializeField] private string printerDeviceName = "Office Printer";
    [SerializeField] private Text printerDeviceText;
    [SerializeField] private Text printingFileNameText;
    [SerializeField] private Text printingStatusText;
    [SerializeField] private Text printingProgressText;
    [SerializeField] private Slider printingProgressSlider;

    private readonly Dictionary<PrintableDocumentData, PrinterDocumentItem> documentItems = new Dictionary<PrintableDocumentData, PrinterDocumentItem>();
    private readonly HashSet<string> printedDocumentIds = new HashSet<string>();
    private PrintableDocumentData selectedDocument;
    private Coroutine printingCoroutine;
    private bool isPrinting;

    private void Awake()
    {
        if (!ReferencesAssigned())
        {
            enabled = false;
            return;
        }

        printButton.onClick.AddListener(BeginPrint);
    }

    private void Start()
    {
        BuildDocumentList();
        ResetStatusView();
        RefreshDocumentItems();
    }

    private void OnDestroy()
    {
        if (printButton != null)
        {
            printButton.onClick.RemoveListener(BeginPrint);
        }
    }

    public void CancelActivePrint()
    {
        if (printingCoroutine != null)
        {
            StopCoroutine(printingCoroutine);
            printingCoroutine = null;
        }

        isPrinting = false;
        selectedDocument = null;
        ResetStatusView();
        RefreshDocumentItems();
    }

    private void BuildDocumentList()
    {
        foreach (PrintableDocumentData document in documents)
        {
            if (document == null || string.IsNullOrWhiteSpace(document.Id) || documentItems.ContainsKey(document))
            {
                Debug.LogWarning("PrinterController skipped a document with a missing ID, null reference, or duplicate asset.", this);
                continue;
            }

            PrinterDocumentItem item = Instantiate(documentItemPrefab, documentListContent);
            item.Configure(document, SelectDocument);
            documentItems.Add(document, item);
        }
    }

    private void SelectDocument(PrintableDocumentData document)
    {
        if (isPrinting || printedDocumentIds.Contains(document.Id))
        {
            return;
        }

        selectedDocument = document;
        printingFileNameText.text = document.DisplayName;
        printingStatusText.text = "准备打印";
        RefreshDocumentItems();
    }

    private void BeginPrint()
    {
        if (isPrinting || selectedDocument == null || printedDocumentIds.Contains(selectedDocument.Id))
        {
            return;
        }

        printingCoroutine = StartCoroutine(PrintDocument(selectedDocument));
    }

    private IEnumerator PrintDocument(PrintableDocumentData document)
    {
        isPrinting = true;
        printingFileNameText.text = document.DisplayName;
        printingStatusText.text = "打印中";
        RefreshDocumentItems();

        float elapsedSeconds = 0f;
        float durationSeconds = Mathf.Max(0.1f, document.PrintDurationSeconds);

        while (elapsedSeconds < durationSeconds)
        {
            elapsedSeconds += Time.deltaTime;
            SetProgress(Mathf.Clamp01(elapsedSeconds / durationSeconds));
            yield return null;
        }

        printedDocumentIds.Add(document.Id);
        isPrinting = false;
        printingCoroutine = null;
        selectedDocument = null;
        SetProgress(1f);
        printingStatusText.text = "已完成";
        RefreshDocumentItems();
    }

    private void RefreshDocumentItems()
    {
        foreach (KeyValuePair<PrintableDocumentData, PrinterDocumentItem> entry in documentItems)
        {
            bool printed = printedDocumentIds.Contains(entry.Key.Id);
            entry.Value.SetPrinted(printed);
            entry.Value.SetListLocked(isPrinting);
            entry.Value.SetSelected(!printed && entry.Key == selectedDocument);
        }

        printButton.interactable = !isPrinting && selectedDocument != null && !printedDocumentIds.Contains(selectedDocument.Id);
    }

    private void ResetStatusView()
    {
        printerDeviceText.text = printerDeviceName;
        printingFileNameText.text = "未选择文件";
        printingStatusText.text = "就绪";
        SetProgress(0f);
    }

    private void SetProgress(float normalizedProgress)
    {
        printingProgressSlider.value = normalizedProgress;
        printingProgressText.text = Mathf.FloorToInt(normalizedProgress * 100f) + "%";
    }

    private bool ReferencesAssigned()
    {
        bool assigned = documents != null
            && documentItemPrefab != null
            && documentListContent != null
            && printButton != null
            && printerDeviceText != null
            && printingFileNameText != null
            && printingStatusText != null
            && printingProgressText != null
            && printingProgressSlider != null;

        if (!assigned)
        {
            Debug.LogWarning("PrinterController requires all Inspector references before entering Play Mode.", this);
        }

        return assigned;
    }
}
