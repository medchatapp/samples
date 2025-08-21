namespace ExternalBotSample.Models.Messages.Blocks;

/// <summary>
/// Block that presents a file download link to the user.
/// </summary>
public class FileDownloadInputMessageBlock : InputMessageBlock
{
    public override string Type => nameof(FileDownloadInputMessageBlock);

    /// <summary>
    /// The ID of the organization asset to be downloaded.
    /// </summary>
    public required Guid AssetId { get; set; }

    /// <summary>
    /// The name to use when downloading the file.
    /// </summary>
    public required string FileName { get; set; }
}
