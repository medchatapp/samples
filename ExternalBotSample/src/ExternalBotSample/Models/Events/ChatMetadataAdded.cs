namespace ExternalBotSample.Models.Events;

public class ChatMetadataAdded(string blockId, Guid messageId, List<string> values) : ChatContextUpdate
{
    public override string Type => nameof(ChatMetadataAdded);

    public required string BlockId { get; set; } = blockId;

    public Guid MessageId { get; set; } = messageId;

    public List<string> Values { get; set; } = values;
}