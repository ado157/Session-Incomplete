using UnityEngine;

[CreateAssetMenu(menuName = "Desktop/Printable Document Data", fileName = "PrintableDocument")]
public sealed class PrintableDocumentData : ScriptableObject
{
    [SerializeField] private string id;
    [SerializeField] private string displayName;
    [SerializeField] private string fileType = "文本文件";
    [SerializeField] private string fileSize = "12 KB";
    [SerializeField, TextArea(1, 3)] private string summary;
    [SerializeField, TextArea(3, 10)] private string content;
    [SerializeField, Min(0.1f)] private float printDurationSeconds = 20f;

    public string Id => id;
    public string DisplayName => displayName;
    public string FileType => fileType;
    public string FileSize => fileSize;
    public string Summary => summary;
    public string Content => content;
    public float PrintDurationSeconds => printDurationSeconds;
}
