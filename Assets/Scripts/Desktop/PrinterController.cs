using System.Collections;
using System.Collections.Generic;
using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public sealed class PrinterController : MonoBehaviour
{
    [Header("Document Session")]
    [SerializeField] private PrintableDocumentSession documentSession;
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

    [Header("Victory")]
    [Min(0)]
    [SerializeField] private int victorySceneBuildIndex = 2;

    private readonly Dictionary<PrintableDocumentData, PrinterDocumentItem> documentItems = new Dictionary<PrintableDocumentData, PrinterDocumentItem>();
    private PrintableDocumentData selectedDocument;
    private Coroutine printingCoroutine;
    private bool isPrinting;

    public int PrintedDocumentCount => documentSession != null ? documentSession.PrintedDocumentCount : 0;
    public int TotalDocumentCount => documentSession != null ? documentSession.DocumentCount : 0;
    public event Action<int> PrintedDocumentCountChanged;

    private void Awake()
    {
        if (!ReferencesAssigned())
        {
            enabled = false;
            return;
        }

        printButton.onClick.AddListener(BeginPrint);
        documentSession.StateChanged += RefreshDocumentItems;
        documentSession.PrintedDocumentCountChanged += NotifyPrintedDocumentCountChanged;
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

        if (documentSession != null)
        {
            documentSession.StateChanged -= RefreshDocumentItems;
            documentSession.PrintedDocumentCountChanged -= NotifyPrintedDocumentCountChanged;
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
        foreach (PrintableDocumentData document in documentSession.Documents)
        {
            if (documentItems.ContainsKey(document))
            {
                continue;
            }

            PrinterDocumentItem item = Instantiate(documentItemPrefab, documentListContent);
            item.Configure(document, SelectDocument);
            documentItems.Add(document, item);
        }
    }

    private void SelectDocument(PrintableDocumentData document)
    {
        if (isPrinting || documentSession.IsDocumentPrinted(document))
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
        if (isPrinting || selectedDocument == null || documentSession.IsDocumentPrinted(selectedDocument))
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

        isPrinting = false;
        printingCoroutine = null;
        selectedDocument = null;

        if (!documentSession.TryCompletePrint(document))
        {
            ResetStatusView();
            RefreshDocumentItems();
            yield break;
        }

        if (documentSession.AllDocumentsPrinted)
        {
            SceneManager.LoadScene(victorySceneBuildIndex);
            yield break;
        }

        SetProgress(1f);
        printingStatusText.text = "已完成";
        RefreshDocumentItems();
    }

    private void RefreshDocumentItems()
    {
        foreach (KeyValuePair<PrintableDocumentData, PrinterDocumentItem> entry in documentItems)
        {
            bool printed = documentSession.IsDocumentPrinted(entry.Key);
            entry.Value.gameObject.SetActive(documentSession.IsDocumentVisible(entry.Key));
            entry.Value.SetPrinted(printed);
            entry.Value.SetListLocked(isPrinting);
            entry.Value.SetSelected(!printed && entry.Key == selectedDocument);
        }

        printButton.interactable = !isPrinting && selectedDocument != null && !documentSession.IsDocumentPrinted(selectedDocument);
    }

    private void ResetStatusView()
    {
        printerDeviceText.text = printerDeviceName;
        printingFileNameText.text = "未选择文件";
        printingStatusText.text = "就绪";
        SetProgress(0f);
    }

    private void NotifyPrintedDocumentCountChanged(int printedDocumentCount)
    {
        PrintedDocumentCountChanged?.Invoke(printedDocumentCount);
    }

    private void SetProgress(float normalizedProgress)
    {
        printingProgressSlider.value = normalizedProgress;
        printingProgressText.text = Mathf.FloorToInt(normalizedProgress * 100f) + "%";
    }

    private bool ReferencesAssigned()
    {
        bool assigned = documentSession != null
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
