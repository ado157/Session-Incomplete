using System;
using System.Collections.Generic;
using UnityEngine;

public sealed class PrintableDocumentSession : MonoBehaviour
{
    [SerializeField] private PrintableDocumentData[] documents;
    [Min(1)]
    [SerializeField] private int initialVisibleDocumentCount = 2;

    private readonly List<PrintableDocumentData> validDocuments = new List<PrintableDocumentData>();
    private readonly HashSet<string> printedDocumentIds = new HashSet<string>();
    private int visibleDocumentCount;

    public event Action StateChanged;
    public event Action<int> PrintedDocumentCountChanged;

    public IReadOnlyList<PrintableDocumentData> Documents => validDocuments;
    public int DocumentCount => validDocuments.Count;
    public int VisibleDocumentCount => visibleDocumentCount;
    public int PrintedDocumentCount => printedDocumentIds.Count;
    public bool AllDocumentsPrinted => DocumentCount > 0 && PrintedDocumentCount == DocumentCount;

    private void Awake()
    {
        InitializeDocuments();
    }

    public bool IsDocumentVisible(PrintableDocumentData document)
    {
        int index = validDocuments.IndexOf(document);
        return index >= 0 && index < visibleDocumentCount;
    }

    public bool IsDocumentPrinted(PrintableDocumentData document)
    {
        return document != null && printedDocumentIds.Contains(document.Id);
    }

    public bool TryCompletePrint(PrintableDocumentData document)
    {
        if (!IsDocumentVisible(document) || IsDocumentPrinted(document))
        {
            return false;
        }

        printedDocumentIds.Add(document.Id);
        if (visibleDocumentCount < DocumentCount)
        {
            visibleDocumentCount++;
        }

        StateChanged?.Invoke();
        PrintedDocumentCountChanged?.Invoke(PrintedDocumentCount);
        return true;
    }

    private void InitializeDocuments()
    {
        validDocuments.Clear();
        printedDocumentIds.Clear();

        HashSet<string> documentIds = new HashSet<string>();
        if (documents != null)
        {
            foreach (PrintableDocumentData document in documents)
            {
                if (document == null || string.IsNullOrWhiteSpace(document.Id) || !documentIds.Add(document.Id))
                {
                    Debug.LogWarning("PrintableDocumentSession skipped a document with a missing ID, null reference, or duplicate ID.", this);
                    continue;
                }

                validDocuments.Add(document);
            }
        }

        visibleDocumentCount = validDocuments.Count == 0
            ? 0
            : Mathf.Clamp(initialVisibleDocumentCount, 1, validDocuments.Count);
    }
}
