using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UI;

public enum DesktopPageId
{
    Printer,
    FileDetail
}

public sealed class DesktopPageNavigator : MonoBehaviour
{
    [Header("Desktop")]
    [SerializeField] private GameObject desktopRoot;

    [Header("Pages")]
    [SerializeField] private GameObject printerPage;
    [SerializeField] private GameObject fileDetailPage;

    [Header("Page Canvas Groups")]
    [SerializeField] private CanvasGroup printerPageCanvasGroup;
    [SerializeField] private CanvasGroup fileDetailPageCanvasGroup;

    [Header("Desktop App Buttons")]
    [SerializeField] private Button printerAppButton;
    [SerializeField] private Button fileAppButton;

    [Header("Taskbar App Buttons")]
    [SerializeField] private Button printerTaskbarButton;
    [SerializeField] private Button fileDetailTaskbarButton;

    [Header("Page Close Buttons")]
    [SerializeField] private Button printerCloseButton;
    [SerializeField] private Button fileDetailCloseButton;

    [Header("Page Collapse Buttons")]
    [SerializeField] private Button printerCollapseButton;
    [SerializeField] private Button fileDetailCollapseButton;

    private bool listenersRegistered;
    private bool hasLoggedMissingReferenceWarning;
    private bool isPrinterPageOpen;
    private bool isFileDetailPageOpen;
    private readonly List<DesktopPageId> openPageOrder = new List<DesktopPageId>();

    private void Awake()
    {
        if (!EnsureReferencesAssigned())
        {
            return;
        }

        ReturnToDesktop();
    }

    private void OnEnable()
    {
        if (!EnsureReferencesAssigned() || listenersRegistered)
        {
            return;
        }

        printerAppButton.onClick.AddListener(OpenPrinterPage);
        fileAppButton.onClick.AddListener(OpenFileDetailPage);
        printerTaskbarButton.onClick.AddListener(OpenPrinterPage);
        fileDetailTaskbarButton.onClick.AddListener(OpenFileDetailPage);
        printerCloseButton.onClick.AddListener(ClosePrinterPage);
        fileDetailCloseButton.onClick.AddListener(CloseFileDetailPage);
        printerCollapseButton.onClick.AddListener(CollapsePrinterPage);
        fileDetailCollapseButton.onClick.AddListener(CollapseFileDetailPage);

        listenersRegistered = true;
    }

    private void OnDisable()
    {
        if (!listenersRegistered)
        {
            return;
        }

        printerAppButton.onClick.RemoveListener(OpenPrinterPage);
        fileAppButton.onClick.RemoveListener(OpenFileDetailPage);
        printerTaskbarButton.onClick.RemoveListener(OpenPrinterPage);
        fileDetailTaskbarButton.onClick.RemoveListener(OpenFileDetailPage);
        printerCloseButton.onClick.RemoveListener(ClosePrinterPage);
        fileDetailCloseButton.onClick.RemoveListener(CloseFileDetailPage);
        printerCollapseButton.onClick.RemoveListener(CollapsePrinterPage);
        fileDetailCollapseButton.onClick.RemoveListener(CollapseFileDetailPage);

        listenersRegistered = false;
    }

    public void OpenPage(DesktopPageId pageId)
    {
        if (!EnsureReferencesAssigned())
        {
            return;
        }

        GameObject page = GetPage(pageId);
        if (page == null)
        {
            return;
        }

        if (!IsPageOpen(pageId))
        {
            SetPageOpen(pageId, true);
            openPageOrder.Add(pageId);
        }

        desktopRoot.SetActive(true);
        page.SetActive(true);
        page.transform.SetAsLastSibling();

        RefreshTaskbarButtonVisibility();
        RefreshPageInteractivity();
    }

    public void CollapsePage(DesktopPageId pageId)
    {
        if (!EnsureReferencesAssigned())
        {
            return;
        }

        GameObject page = GetPage(pageId);
        if (page == null)
        {
            return;
        }

        if (!IsPageOpen(pageId))
        {
            return;
        }

        page.SetActive(false);
        RefreshPageInteractivity();
    }

    public void ClosePage(DesktopPageId pageId)
    {
        if (!EnsureReferencesAssigned())
        {
            return;
        }

        GameObject page = GetPage(pageId);
        if (page == null)
        {
            return;
        }

        if (!IsPageOpen(pageId))
        {
            return;
        }

        SetPageOpen(pageId, false);
        openPageOrder.Remove(pageId);
        page.SetActive(false);

        RefreshTaskbarButtonVisibility();
        RefreshPageInteractivity();
    }

    public void CollapseTopPage()
    {
        if (!EnsureReferencesAssigned())
        {
            return;
        }

        GameObject topPage = GetTopVisiblePage();
        if (topPage == null)
        {
            return;
        }

        topPage.SetActive(false);
        RefreshPageInteractivity();
    }

    public void ReturnToDesktop()
    {
        if (!EnsureReferencesAssigned())
        {
            return;
        }

        desktopRoot.SetActive(true);
        isPrinterPageOpen = false;
        isFileDetailPageOpen = false;
        openPageOrder.Clear();
        printerPage.SetActive(false);
        fileDetailPage.SetActive(false);

        RefreshTaskbarButtonVisibility();
        RefreshPageInteractivity();
    }

    private void OpenPrinterPage()
    {
        OpenPage(DesktopPageId.Printer);
    }

    private void OpenFileDetailPage()
    {
        OpenPage(DesktopPageId.FileDetail);
    }

    private void CollapsePrinterPage()
    {
        CollapsePage(DesktopPageId.Printer);
    }

    private void CollapseFileDetailPage()
    {
        CollapsePage(DesktopPageId.FileDetail);
    }

    private void ClosePrinterPage()
    {
        ClosePage(DesktopPageId.Printer);
    }

    private void CloseFileDetailPage()
    {
        ClosePage(DesktopPageId.FileDetail);
    }

    private GameObject GetPage(DesktopPageId pageId)
    {
        switch (pageId)
        {
            case DesktopPageId.Printer:
                return printerPage;

            case DesktopPageId.FileDetail:
                return fileDetailPage;

            default:
                return null;
        }
    }

    private void SetPageOpen(DesktopPageId pageId, bool isOpen)
    {
        switch (pageId)
        {
            case DesktopPageId.Printer:
                isPrinterPageOpen = isOpen;
                break;

            case DesktopPageId.FileDetail:
                isFileDetailPageOpen = isOpen;
                break;
        }
    }

    private bool IsPageOpen(DesktopPageId pageId)
    {
        switch (pageId)
        {
            case DesktopPageId.Printer:
                return isPrinterPageOpen;

            case DesktopPageId.FileDetail:
                return isFileDetailPageOpen;

            default:
                return false;
        }
    }

    private void RefreshTaskbarButtonVisibility()
    {
        printerTaskbarButton.gameObject.SetActive(isPrinterPageOpen);
        fileDetailTaskbarButton.gameObject.SetActive(isFileDetailPageOpen);

        for (int index = 0; index < openPageOrder.Count; index++)
        {
            GetTaskbarButton(openPageOrder[index]).transform.SetSiblingIndex(index);
        }
    }

    private Button GetTaskbarButton(DesktopPageId pageId)
    {
        switch (pageId)
        {
            case DesktopPageId.Printer:
                return printerTaskbarButton;

            case DesktopPageId.FileDetail:
                return fileDetailTaskbarButton;

            default:
                return null;
        }
    }


    private GameObject GetTopVisiblePage()
    {
        if (!printerPage.activeSelf)
        {
            return fileDetailPage.activeSelf ? fileDetailPage : null;
        }

        if (!fileDetailPage.activeSelf)
        {
            return printerPage;
        }

        return printerPage.transform.GetSiblingIndex() > fileDetailPage.transform.GetSiblingIndex()
            ? printerPage
            : fileDetailPage;
    }

    private void RefreshPageInteractivity()
    {
        GameObject topPage = GetTopVisiblePage();

        SetPageInteractivity(printerPageCanvasGroup, topPage == printerPage);
        SetPageInteractivity(fileDetailPageCanvasGroup, topPage == fileDetailPage);
    }

    private void SetPageInteractivity(CanvasGroup pageCanvasGroup, bool isInteractive)
    {
        pageCanvasGroup.interactable = isInteractive;
        pageCanvasGroup.blocksRaycasts = isInteractive;
    }

    private bool EnsureReferencesAssigned()
    {
        bool referencesAssigned = desktopRoot != null
            && printerPage != null
            && fileDetailPage != null
            && printerPageCanvasGroup != null
            && fileDetailPageCanvasGroup != null
            && printerAppButton != null
            && fileAppButton != null
            && printerTaskbarButton != null
            && fileDetailTaskbarButton != null
            && printerCloseButton != null
            && fileDetailCloseButton != null
            && printerCollapseButton != null
            && fileDetailCollapseButton != null;

        if (!referencesAssigned && !hasLoggedMissingReferenceWarning)
        {
            Debug.LogWarning("DesktopPageNavigator requires all Inspector references before entering Play Mode.", this);
            hasLoggedMissingReferenceWarning = true;
        }

        return referencesAssigned;
    }
}
