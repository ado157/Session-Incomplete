using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public sealed class FileDetailController : MonoBehaviour
{
    [Header("Document Session")]
    [SerializeField] private PrintableDocumentSession documentSession;

    [Header("List View")]
    [SerializeField] private GameObject fileListView;
    [SerializeField] private Transform fileListContent;
    [SerializeField] private FileDocumentItem fileDocumentItemPrefab;

    [Header("Content View")]
    [SerializeField] private GameObject documentContentView;
    [SerializeField] private Text documentContentText;
    [SerializeField] private ScrollRect documentContentScrollRect;
    [SerializeField] private Button backButton;

    private readonly List<FileDocumentItem> documentItems = new List<FileDocumentItem>();
    private bool isShowingDocumentContent;
    private bool subscribedToSession;

    private void Awake()
    {
        if (!ReferencesAssigned())
        {
            enabled = false;
            return;
        }

        backButton.onClick.AddListener(ResetToFileList);
    }

    private void OnEnable()
    {
        if (!enabled || !ReferencesAssigned())
        {
            return;
        }

        if (!subscribedToSession)
        {
            documentSession.StateChanged += RefreshDocumentList;
            subscribedToSession = true;
        }

        RefreshDocumentList();
        RefreshViewVisibility();
    }

    private void OnDisable()
    {
        if (subscribedToSession)
        {
            documentSession.StateChanged -= RefreshDocumentList;
            subscribedToSession = false;
        }
    }

    private void OnDestroy()
    {
        if (backButton != null)
        {
            backButton.onClick.RemoveListener(ResetToFileList);
        }
    }

    public void ResetToFileList()
    {
        isShowingDocumentContent = false;
        RefreshViewVisibility();
    }

    private void RefreshDocumentList()
    {
        foreach (FileDocumentItem item in documentItems)
        {
            if (item != null)
            {
                Destroy(item.gameObject);
            }
        }

        documentItems.Clear();
        foreach (PrintableDocumentData document in documentSession.Documents)
        {
            if (!documentSession.IsDocumentVisible(document))
            {
                continue;
            }

            FileDocumentItem item = Instantiate(fileDocumentItemPrefab, fileListContent);
            item.Configure(document, OpenDocumentContent);
            documentItems.Add(item);
        }
    }

    private void OpenDocumentContent(PrintableDocumentData document)
    {
        documentContentText.text = document.Content;
        isShowingDocumentContent = true;
        RefreshViewVisibility();
        Canvas.ForceUpdateCanvases();
        documentContentScrollRect.verticalNormalizedPosition = 1f;
    }

    private void RefreshViewVisibility()
    {
        fileListView.SetActive(!isShowingDocumentContent);
        documentContentView.SetActive(isShowingDocumentContent);
    }

    private bool ReferencesAssigned()
    {
        bool assigned = documentSession != null
            && fileListView != null
            && fileListContent != null
            && fileDocumentItemPrefab != null
            && documentContentView != null
            && documentContentText != null
            && documentContentScrollRect != null
            && backButton != null;

        if (!assigned)
        {
            Debug.LogWarning("FileDetailController requires all Inspector references before entering Play Mode.", this);
        }

        return assigned;
    }
}
