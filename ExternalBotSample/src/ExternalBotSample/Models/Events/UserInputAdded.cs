namespace ExternalBotSample.Models.Events;

public class UserInputAdded(string blockId, Guid messageId, Guid requestMessageId) : ChatContextUpdate
{
    public override string Type => nameof(UserInputAdded);

    public required string BlockId { get; set; } = blockId;

    public Guid MessageId { get; set; } = messageId;

    public Guid RequestMessageId { get; set; } = requestMessageId;
}