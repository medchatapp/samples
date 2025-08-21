using ExternalBotSample.Models.Messages.Blocks;

namespace ExternalBotSample.Models.Messages;

public class Message
{
    public List<MessageBlock> Body { get; set; } = [];
}