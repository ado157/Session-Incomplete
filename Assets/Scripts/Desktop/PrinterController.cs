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
    [SerializeField] private Button pauseButton;

    [Header("Audio")]
    [SerializeField] private AudioSource printingAudioSource;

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
    private bool isPaused;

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
        pauseButton.onClick.AddListener(PausePrint);
        documentSession.StateChanged += RefreshDocumentItems;
        documentSession.PrintedDocumentCountChanged += NotifyPrintedDocumentCountChanged;

        printingAudioSource.playOnAwake = false;
        printingAudioSource.loop = true;
        printingAudioSource.Stop();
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

        if (pauseButton != null)
        {
            pauseButton.onClick.RemoveListener(PausePrint);
        }

        if (documentSession != null)
        {
            documentSession.StateChanged -= RefreshDocumentItems;
            documentSession.PrintedDocumentCountChanged -= NotifyPrintedDocumentCountChanged;
        }

        StopPrintingAudio();
    }

    public void CancelActivePrint()
    {
        if (printingCoroutine != null)
        {
            StopCoroutine(printingCoroutine);
            printingCoroutine = null;
        }

        isPrinting = false;
        isPaused = false;
        selectedDocument = null;
        StopPrintingAudio();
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
        SetProgress(documentSession.GetPrintProgress(document));
        RefreshDocumentItems();
    }

    private void BeginPrint()
    {
        if (isPrinting)
        {
            if (isPaused)
            {
                ResumePrint();
            }

            return;
        }

        if (selectedDocument == null || documentSession.IsDocumentPrinted(selectedDocument))
        {
            return;
        }

        printingCoroutine = StartCoroutine(PrintDocument(selectedDocument));
    }

    private IEnumerator PrintDocument(PrintableDocumentData document)
    {
        isPrinting = true;
        isPaused = false;
        printingFileNameText.text = document.DisplayName;
        printingStatusText.text = "打印中";
        StartPrintingAudio();
        RefreshDocumentItems();

        float durationSeconds = Mathf.Max(0.1f, document.PrintDurationSeconds);
        float savedProgress = documentSession.GetPrintProgress(document);
        float elapsedSeconds = savedProgress * durationSeconds;
        SetProgress(savedProgress);

        while (elapsedSeconds < durationSeconds)
        {
            if (isPaused)
            {
                yield return null;
                continue;
            }

            elapsedSeconds += Time.deltaTime;
            float normalizedProgress = Mathf.Clamp01(elapsedSeconds / durationSeconds);
            documentSession.SetPrintProgress(document, normalizedProgress);
            SetProgress(normalizedProgress);
            yield return null;
        }

        isPrinting = false;
        isPaused = false;
        printingCoroutine = null;
        selectedDocument = null;
        StopPrintingAudio();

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
        if (isPrinting && isPaused)
        {
            printButton.interactable = true;
        }

        pauseButton.interactable = isPrinting && !isPaused;
    }

    private void PausePrint()
    {
        if (!isPrinting || isPaused)
        {
            return;
        }

        isPaused = true;
        printingStatusText.text = "已暂停";
        printingAudioSource.Pause();
        RefreshDocumentItems();
    }

    private void ResumePrint()
    {
        isPaused = false;
        printingStatusText.text = "打印中";
        printingAudioSource.UnPause();
        RefreshDocumentItems();
    }

    private void StartPrintingAudio()
    {
        if (printingAudioSource.clip != null)
        {
            printingAudioSource.Play();
        }
    }

    private void StopPrintingAudio()
    {
        if (printingAudioSource != null)
        {
            printingAudioSource.Stop();
        }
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
            && pauseButton != null
            && printingAudioSource != null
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
