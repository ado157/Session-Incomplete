# Printer Page Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Build the UGUI printer window's fixed-document selection and a single simulated print task with an Inspector-configurable duration.

**Architecture:** Each fixed test file is a ScriptableObject asset. A PrinterController on Canvas or DesktopRoot owns session-only completion records and its coroutine, while PrinterDocumentItem only renders one selectable row. DesktopPageNavigator notifies the controller when the printer page is closed.

**Tech Stack:** Unity 2022.3.62f3, C#, UGUI Button/Image/Slider/legacy Text. The existing Unity Test Framework package is reused; no package changes.

---

## File Structure

- Create: Assets/Scripts/Desktop/PrintableDocumentData.cs
- Create: Assets/Scripts/Desktop/PrinterDocumentItem.cs
- Create: Assets/Scripts/Desktop/PrinterController.cs
- Modify: Assets/Scripts/Desktop/DesktopPageNavigator.cs
- Create in Unity: Assets/Prefabs/Desktop/PrinterDocumentItem.prefab
- Create in Unity: Assets/Data/PrintableDocuments/*.asset
- Modify in Unity: Assets/Scenes/DesktopPrototype.unity

The code scope remains Assets/Scripts/Desktop. Because the UI references are authored in the Inspector, acceptance uses the manual Play Mode matrix below rather than adding a test assembly or changing project configuration.

### Task 1: Add Fixed Document Data

**Files:**
- Create: Assets/Scripts/Desktop/PrintableDocumentData.cs

- [ ] **Step 1: Write the data asset type**

~~~csharp
using UnityEngine;

[CreateAssetMenu(menuName = "Desktop/Printable Document Data", fileName = "PrintableDocument")]
public sealed class PrintableDocumentData : ScriptableObject
{
    [SerializeField] private string id;
    [SerializeField] private string displayName;
    [TextArea(1, 3)]
    [SerializeField] private string summary;
    [TextArea(3, 10)]
    [SerializeField] private string content;
    [Min(0.1f)]
    [SerializeField] private float printDurationSeconds = 20f;

    public string Id => id;
    public string DisplayName => displayName;
    public string Summary => summary;
    public string Content => content;
    public float PrintDurationSeconds => printDurationSeconds;
}
~~~

- [ ] **Step 2: Verify Unity compilation**

Open Unity, wait for compilation, then use Assets > Create. Expected: Desktop/Printable Document Data appears and the Console has no new error.

- [ ] **Step 3: Commit only the data script**

~~~powershell
git add -- Assets/Scripts/Desktop/PrintableDocumentData.cs Assets/Scripts/Desktop/PrintableDocumentData.cs.meta
git commit -m "feat: 添加可打印文件数据资产"
~~~

### Task 2: Add the File-Row Component

**Files:**
- Create: Assets/Scripts/Desktop/PrinterDocumentItem.cs

- [ ] **Step 1: Write the row UI component**

~~~csharp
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

    public PrintableDocumentData Document => document;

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
        summaryText.text = document.Summary;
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
        stateText.text = printed ? "已打印" : string.Empty;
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
~~~

- [ ] **Step 2: Verify Unity compilation**

Expected: PrinterDocumentItem appears in Add Component and Console has no new error.

- [ ] **Step 3: Commit only the row script**

~~~powershell
git add -- Assets/Scripts/Desktop/PrinterDocumentItem.cs Assets/Scripts/Desktop/PrinterDocumentItem.cs.meta
git commit -m "feat: 添加打印文件列表项组件"
~~~

### Task 3: Add the Printer Controller

**Files:**
- Create: Assets/Scripts/Desktop/PrinterController.cs

- [ ] **Step 1: Write the single-task controller**

~~~csharp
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

    private readonly Dictionary<PrintableDocumentData, PrinterDocumentItem> documentItems =
        new Dictionary<PrintableDocumentData, PrinterDocumentItem>();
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

        printButton.interactable = !isPrinting
            && selectedDocument != null
            && !printedDocumentIds.Contains(selectedDocument.Id);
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
~~~

- [ ] **Step 2: Verify Unity compilation**

Expected: no Console error and PrinterController appears in Add Component.

- [ ] **Step 3: Commit only the controller script**

~~~powershell
git add -- Assets/Scripts/Desktop/PrinterController.cs Assets/Scripts/Desktop/PrinterController.cs.meta
git commit -m "feat: 添加单任务打印控制器"
~~~

### Task 4: Notify the Controller When the Printer Window Closes

**Files:**
- Modify: Assets/Scripts/Desktop/DesktopPageNavigator.cs

- [ ] **Step 1: Add an optional serialized field below the existing Pages section**

~~~csharp
[Header("Page Controllers")]
[SerializeField] private PrinterController printerController;
~~~

- [ ] **Step 2: Add this exact block in ClosePage**

Place it after the IsPageOpen guard and before SetPageOpen(pageId, false). Do not alter CollapsePage.

~~~csharp
if (pageId == DesktopPageId.Printer && printerController != null)
{
    printerController.CancelActivePrint();
}
~~~

- [ ] **Step 3: Verify compilation and navigation regression**

Expected: no Console error; closing a printer page with no assigned controller still follows the existing close flow, because the reference is optional.

- [ ] **Step 4: Commit the targeted navigation change**

~~~powershell
git add -- Assets/Scripts/Desktop/DesktopPageNavigator.cs
git commit -m "feat: 关闭打印机时取消活动打印"
~~~

### Task 5: Assemble the UGUI Scene and Data

**Files:**
- Create in Unity: Assets/Prefabs/Desktop/PrinterDocumentItem.prefab
- Create in Unity: Assets/Data/PrintableDocuments/*.asset
- Modify in Unity: Assets/Scenes/DesktopPrototype.unity

- [ ] **Step 1: Create the file-row prefab**

Create PrinterDocumentItem in a temporary Canvas. Its root has Image, Button, and PrinterDocumentItem. Add child legacy Text objects named FileNameText, SummaryText, and StateText. Bind the five required component fields. Drag it to Assets/Prefabs/Desktop/PrinterDocumentItem.prefab, then delete only the temporary scene object.

- [ ] **Step 2: Add controls above the existing PrinterPage background**

Under Canvas/Pages/PrinterPage, create:

~~~text
PrinterContent
  DocumentListContent (VerticalLayoutGroup)
  PrintButton (Button)
  DeviceNameText (Text)
  PrintingFileNameText (Text)
  PrintingStatusText (Text)
  PrintingProgressText (Text)
  PrintingProgressSlider (Slider)
~~~

Keep ClosePrinter, CollapsePrinter, and the existing printer background unchanged. Set the Slider minimum to 0, maximum to 1, and value to 0.

- [ ] **Step 3: Create fixed test-file assets**

Create three Printable Document Data assets in Assets/Data/PrintableDocuments. Give each a distinct non-empty id, a file name, summary, optional content, and Print Duration Seconds = 20. The field is per asset, so designers can later adjust an individual print time directly in Inspector.

- [ ] **Step 4: Configure controller references**

Attach PrinterController to Canvas or DesktopRoot, not PrinterPage. Assign all assets, the row prefab, list content, button, four Text components, and Slider. Assign that controller in the existing DesktopPageNavigator Printer Controller field. Do not add Button On Click events for printing; PrinterController registers its own listener.

- [ ] **Step 5: Commit only printer-related scene objects and assets**

~~~powershell
git add -- Assets/Scenes/DesktopPrototype.unity Assets/Prefabs/Desktop/PrinterDocumentItem.prefab Assets/Prefabs/Desktop/PrinterDocumentItem.prefab.meta Assets/Data/PrintableDocuments
git commit -m "feat: 配置打印机页面文件与状态界面"
~~~

### Task 6: Execute the Play Mode Acceptance Matrix

**Files:**
- Verify: Assets/Scenes/DesktopPrototype.unity

- [ ] **Step 1: Initial state**

Enter Play Mode, open PrinterPage. Expected: every unprinted row displays name and summary; status is 就绪; progress is 0%; PrintButton is disabled.

- [ ] **Step 2: Single 20-second task**

Select one file and click PrintButton. Expected: status shows that file and 打印中; PrintButton and all rows are disabled; Slider and percentage progress to 100 in about 20 seconds; no second task starts.

- [ ] **Step 3: Completion lock**

Expected at completion: status is 已完成 and 100%; its row is grey, displays 已打印, and cannot be selected. A different unprinted row can then be printed.

- [ ] **Step 4: Collapse and close behavior**

Start printing, click CollapsePrinter, wait five seconds, restore via the taskbar. Expected: progress continued. Start another uncompleted task, close the page, and reopen it. Expected: task reset to 就绪 and 0%; previously completed rows remain disabled and marked 已打印.

- [ ] **Step 5: Desktop regression and Console**

Open both pages, alter z-order through the taskbar, collapse and close pages, then repeat a printer task. Expected: existing navigation remains intact and Console has no new error or warning.

- [ ] **Step 6: Review the final worktree before the final commit**

~~~powershell
git status --short
git log --oneline -5
~~~

Expected: stage only intentionally changed printer files. Do not stage separate group-member scene, resource, or ProjectSettings changes already present in the shared worktree.

