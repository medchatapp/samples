namespace ExternalBotSample.Models.Messages.Blocks;

/// <summary>
/// Input block that allows users to upload files.
/// </summary>
public class FileUploadInputMessageBlock : InputMessageBlock
{
    public override string Type => nameof(FileUploadInputMessageBlock);
}
