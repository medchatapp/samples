namespace ExternalBotSample.Models.Messages.Blocks;

/// <summary>
/// Block that presents an answer bot article to the user.
/// </summary>
public class AnswerBotArticleMessageBlock : MessageBlock
{
    public override string Type => nameof(AnswerBotArticleMessageBlock);

    /// <summary>
    /// The ID of the answer bot that provides the article content.
    /// </summary>
    public required Guid AnswerBotId { get; set; }

    /// <summary>
    /// The short code of the article to be displayed.
    /// </summary>
    public required string ArticleShortCode { get; set; }
}
