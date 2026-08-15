using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UI;

public enum DesktopPageId
{
    Printer,
    FileDetail,
    Browser,
    WorkChecklist,
    MicrophoneControl,
    AudioControl
}

public sealed class DesktopPageNavigator : MonoBehaviour
{
    [Header("Desktop")]
    [SerializeField] private GameObject desktopRoot;

    [Header("Pages")]
    [SerializeField] private GameObject printerPage;
    [SerializeField] private GameObject fileDetailPage;
    [SerializeField] private GameObject browserPage;
    [SerializeField] private GameObject workChecklistPage;
    [SerializeField] private GameObject microphoneControlPage;
    [SerializeField] private GameObject audioControlPage;

    [Header("Page Controllers")]
    [SerializeField] private PrinterController printerController;
    [SerializeField] private FileDetailController fileDetailController;

    [Header("Page Canvas Groups")]
    [SerializeField] private CanvasGroup printerPageCanvasGroup;
    [SerializeField] private CanvasGroup fileDetailPageCanvasGroup;
    [SerializeField] private CanvasGroup browserPageCanvasGroup;
    [SerializeField] private CanvasGroup workChecklistPageCanvasGroup;
    [SerializeField] private CanvasGroup microphoneControlPageCanvasGroup;
    [SerializeField] private CanvasGroup audioControlPageCanvasGroup;

    [Header("Desktop App Buttons")]
    [SerializeField] private Button printerAppButton;
    [SerializeField] private Button fileAppButton;
    [SerializeField] private Button browserAppButton;
    [SerializeField] private Button workChecklistAppButton;
    [SerializeField] private Button microphoneControlAppButton;
    [SerializeField] private Button audioControlAppButton;

    [Header("Taskbar App Buttons")]
    [SerializeField] private Button printerTaskbarButton;
    [SerializeField] private Button fileDetailTaskbarButton;
    [SerializeField] private Button browserTaskbarButton;
    [SerializeField] private Button workChecklistTaskbarButton;
    [SerializeField] private Button microphoneControlTaskbarButton;
    [SerializeField] private Button audioControlTaskbarButton;

    [Header("Page Close Buttons")]
    [SerializeField] private Button printerCloseButton;
    [SerializeField] private Button fileDetailCloseButton;
    [SerializeField] private Button browserCloseButton;
    [SerializeField] private Button workChecklistCloseButton;
    [SerializeField] private Button microphoneControlCloseButton;
    [SerializeField] private Button audioControlCloseButton;

    [Header("Page Collapse Buttons")]
    [SerializeField] private Button printerCollapseButton;
    [SerializeField] private Button fileDetailCollapseButton;
    [SerializeField] private Button browserCollapseButton;
    [SerializeField] private Button workChecklistCollapseButton;
    [SerializeField] private Button microphoneControlCollapseButton;
    [SerializeField] private Button audioControlCollapseButton;

    private bool listenersRegistered;
    private bool hasLoggedMissingReferenceWarning;
    private bool isPrinterPageOpen;
    private bool isFileDetailPageOpen;
    private bool isBrowserPageOpen;
    private bool isWorkChecklistPageOpen;
    private bool isMicrophoneControlPageOpen;
    private bool isAudioControlPageOpen;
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

        if (HasBrowserNavigationConfigured())
        {
            browserAppButton.onClick.AddListener(OpenBrowserPage);
            browserTaskbarButton.onClick.AddListener(OpenBrowserPage);
            browserCloseButton.onClick.AddListener(CloseBrowserPage);
            browserCollapseButton.onClick.AddListener(CollapseBrowserPage);
        }

        if (HasWorkChecklistNavigationConfigured())
        {
            workChecklistAppButton.onClick.AddListener(OpenWorkChecklistPage);
            workChecklistTaskbarButton.onClick.AddListener(OpenWorkChecklistPage);
            workChecklistCloseButton.onClick.AddListener(CloseWorkChecklistPage);
            workChecklistCollapseButton.onClick.AddListener(CollapseWorkChecklistPage);
        }

        if (HasMicrophoneControlNavigationConfigured())
        {
            microphoneControlAppButton.onClick.AddListener(OpenMicrophoneControlPage);
            microphoneControlTaskbarButton.onClick.AddListener(OpenMicrophoneControlPage);
            microphoneControlCloseButton.onClick.AddListener(CloseMicrophoneControlPage);
            microphoneControlCollapseButton.onClick.AddListener(CollapseMicrophoneControlPage);
        }

        if (HasAudioControlNavigationConfigured())
        {
            audioControlAppButton.onClick.AddListener(OpenAudioControlPage);
            audioControlTaskbarButton.onClick.AddListener(OpenAudioControlPage);
            audioControlCloseButton.onClick.AddListener(CloseAudioControlPage);
            audioControlCollapseButton.onClick.AddListener(CollapseAudioControlPage);
        }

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

        if (HasBrowserNavigationConfigured())
        {
            browserAppButton.onClick.RemoveListener(OpenBrowserPage);
            browserTaskbarButton.onClick.RemoveListener(OpenBrowserPage);
            browserCloseButton.onClick.RemoveListener(CloseBrowserPage);
            browserCollapseButton.onClick.RemoveListener(CollapseBrowserPage);
        }

        if (HasWorkChecklistNavigationConfigured())
        {
            workChecklistAppButton.onClick.RemoveListener(OpenWorkChecklistPage);
            workChecklistTaskbarButton.onClick.RemoveListener(OpenWorkChecklistPage);
            workChecklistCloseButton.onClick.RemoveListener(CloseWorkChecklistPage);
            workChecklistCollapseButton.onClick.RemoveListener(CollapseWorkChecklistPage);
        }

        if (HasMicrophoneControlNavigationConfigured())
        {
            microphoneControlAppButton.onClick.RemoveListener(OpenMicrophoneControlPage);
            microphoneControlTaskbarButton.onClick.RemoveListener(OpenMicrophoneControlPage);
            microphoneControlCloseButton.onClick.RemoveListener(CloseMicrophoneControlPage);
            microphoneControlCollapseButton.onClick.RemoveListener(CollapseMicrophoneControlPage);
        }

        if (HasAudioControlNavigationConfigured())
        {
            audioControlAppButton.onClick.RemoveListener(OpenAudioControlPage);
            audioControlTaskbarButton.onClick.RemoveListener(OpenAudioControlPage);
            audioControlCloseButton.onClick.RemoveListener(CloseAudioControlPage);
            audioControlCollapseButton.onClick.RemoveListener(CollapseAudioControlPage);
        }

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

        if (pageId == DesktopPageId.Printer && printerController != null)
        {
            printerController.CancelActivePrint();
        }

        if (pageId == DesktopPageId.FileDetail && fileDetailController != null)
        {
            fileDetailController.ResetToFileList();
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
        isBrowserPageOpen = false;
        isWorkChecklistPageOpen = false;
        isMicrophoneControlPageOpen = false;
        isAudioControlPageOpen = false;
        openPageOrder.Clear();
        SetPageActive(printerPage, false);
        SetPageActive(fileDetailPage, false);
        SetPageActive(browserPage, false);
        SetPageActive(workChecklistPage, false);
        SetPageActive(microphoneControlPage, false);
        SetPageActive(audioControlPage, false);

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

    private void OpenBrowserPage()
    {
        OpenPage(DesktopPageId.Browser);
    }

    private void OpenWorkChecklistPage()
    {
        OpenPage(DesktopPageId.WorkChecklist);
    }

    private void OpenMicrophoneControlPage()
    {
        OpenPage(DesktopPageId.MicrophoneControl);
    }

    private void OpenAudioControlPage()
    {
        OpenPage(DesktopPageId.AudioControl);
    }

    private void CollapsePrinterPage()
    {
        CollapsePage(DesktopPageId.Printer);
    }

    private void CollapseFileDetailPage()
    {
        CollapsePage(DesktopPageId.FileDetail);
    }

    private void CollapseBrowserPage()
    {
        CollapsePage(DesktopPageId.Browser);
    }

    private void CollapseWorkChecklistPage()
    {
        CollapsePage(DesktopPageId.WorkChecklist);
    }

    private void CollapseMicrophoneControlPage()
    {
        CollapsePage(DesktopPageId.MicrophoneControl);
    }

    private void CollapseAudioControlPage()
    {
        CollapsePage(DesktopPageId.AudioControl);
    }

    private void ClosePrinterPage()
    {
        ClosePage(DesktopPageId.Printer);
    }

    private void CloseFileDetailPage()
    {
        ClosePage(DesktopPageId.FileDetail);
    }

    private void CloseBrowserPage()
    {
        ClosePage(DesktopPageId.Browser);
    }

    private void CloseWorkChecklistPage()
    {
        ClosePage(DesktopPageId.WorkChecklist);
    }

    private void CloseMicrophoneControlPage()
    {
        ClosePage(DesktopPageId.MicrophoneControl);
    }

    private void CloseAudioControlPage()
    {
        ClosePage(DesktopPageId.AudioControl);
    }

    private GameObject GetPage(DesktopPageId pageId)
    {
        switch (pageId)
        {
            case DesktopPageId.Printer:
                return printerPage;

            case DesktopPageId.FileDetail:
                return fileDetailPage;

            case DesktopPageId.Browser:
                return browserPage;

            case DesktopPageId.WorkChecklist:
                return workChecklistPage;

            case DesktopPageId.MicrophoneControl:
                return microphoneControlPage;

            case DesktopPageId.AudioControl:
                return audioControlPage;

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

            case DesktopPageId.Browser:
                isBrowserPageOpen = isOpen;
                break;

            case DesktopPageId.WorkChecklist:
                isWorkChecklistPageOpen = isOpen;
                break;

            case DesktopPageId.MicrophoneControl:
                isMicrophoneControlPageOpen = isOpen;
                break;

            case DesktopPageId.AudioControl:
                isAudioControlPageOpen = isOpen;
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

            case DesktopPageId.Browser:
                return isBrowserPageOpen;

            case DesktopPageId.WorkChecklist:
                return isWorkChecklistPageOpen;

            case DesktopPageId.MicrophoneControl:
                return isMicrophoneControlPageOpen;

            case DesktopPageId.AudioControl:
                return isAudioControlPageOpen;

            default:
                return false;
        }
    }

    private void RefreshTaskbarButtonVisibility()
    {
        SetTaskbarButtonVisibility(printerTaskbarButton, isPrinterPageOpen);
        SetTaskbarButtonVisibility(fileDetailTaskbarButton, isFileDetailPageOpen);
        SetTaskbarButtonVisibility(browserTaskbarButton, isBrowserPageOpen);
        SetTaskbarButtonVisibility(workChecklistTaskbarButton, isWorkChecklistPageOpen);
        SetTaskbarButtonVisibility(microphoneControlTaskbarButton, isMicrophoneControlPageOpen);
        SetTaskbarButtonVisibility(audioControlTaskbarButton, isAudioControlPageOpen);

        for (int index = 0; index < openPageOrder.Count; index++)
        {
            Button taskbarButton = GetTaskbarButton(openPageOrder[index]);
            if (taskbarButton != null)
            {
                taskbarButton.transform.SetSiblingIndex(index);
            }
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

            case DesktopPageId.Browser:
                return browserTaskbarButton;

            case DesktopPageId.WorkChecklist:
                return workChecklistTaskbarButton;

            case DesktopPageId.MicrophoneControl:
                return microphoneControlTaskbarButton;

            case DesktopPageId.AudioControl:
                return audioControlTaskbarButton;

            default:
                return null;
        }
    }

    private GameObject GetTopVisiblePage()
    {
        DesktopPageId? topPageId = null;
        int highestSiblingIndex = int.MinValue;

        foreach (DesktopPageId pageId in openPageOrder)
        {
            GameObject page = GetPage(pageId);
            if (page == null || !page.activeSelf)
            {
                continue;
            }

            int siblingIndex = page.transform.GetSiblingIndex();
            if (siblingIndex > highestSiblingIndex)
            {
                highestSiblingIndex = siblingIndex;
                topPageId = pageId;
            }
        }

        return topPageId.HasValue ? GetPage(topPageId.Value) : null;
    }

    private void RefreshPageInteractivity()
    {
        GameObject topPage = GetTopVisiblePage();

        SetPageInteractivity(printerPage, printerPageCanvasGroup, topPage);
        SetPageInteractivity(fileDetailPage, fileDetailPageCanvasGroup, topPage);
        SetPageInteractivity(browserPage, browserPageCanvasGroup, topPage);
        SetPageInteractivity(workChecklistPage, workChecklistPageCanvasGroup, topPage);
        SetPageInteractivity(microphoneControlPage, microphoneControlPageCanvasGroup, topPage);
        SetPageInteractivity(audioControlPage, audioControlPageCanvasGroup, topPage);
    }

    private void SetPageInteractivity(GameObject page, CanvasGroup pageCanvasGroup, GameObject topPage)
    {
        if (page == null || pageCanvasGroup == null)
        {
            return;
        }

        bool isInteractive = topPage != null && topPage == page;
        pageCanvasGroup.interactable = isInteractive;
        pageCanvasGroup.blocksRaycasts = isInteractive;
    }

    private void SetPageActive(GameObject page, bool isActive)
    {
        if (page != null)
        {
            page.SetActive(isActive);
        }
    }

    private void SetTaskbarButtonVisibility(Button taskbarButton, bool isVisible)
    {
        if (taskbarButton != null)
        {
            taskbarButton.gameObject.SetActive(isVisible);
        }
    }

    private bool HasBrowserNavigationConfigured()
    {
        return browserPage != null
            && browserPageCanvasGroup != null
            && browserAppButton != null
            && browserTaskbarButton != null
            && browserCloseButton != null
            && browserCollapseButton != null;
    }

    private bool HasWorkChecklistNavigationConfigured()
    {
        return workChecklistPage != null
            && workChecklistPageCanvasGroup != null
            && workChecklistAppButton != null
            && workChecklistTaskbarButton != null
            && workChecklistCloseButton != null
            && workChecklistCollapseButton != null;
    }

    private bool HasMicrophoneControlNavigationConfigured()
    {
        return microphoneControlPage != null
            && microphoneControlPageCanvasGroup != null
            && microphoneControlAppButton != null
            && microphoneControlTaskbarButton != null
            && microphoneControlCloseButton != null
            && microphoneControlCollapseButton != null;
    }

    private bool HasAudioControlNavigationConfigured()
    {
        return audioControlPage != null
            && audioControlPageCanvasGroup != null
            && audioControlAppButton != null
            && audioControlTaskbarButton != null
            && audioControlCloseButton != null
            && audioControlCollapseButton != null;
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
