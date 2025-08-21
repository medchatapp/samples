namespace ExternalBotSample.Models.Messages;

/// <summary>
/// A visual card that can be used to present information in a structured format.
/// </summary>
public class Card
{
    /// <summary>
    /// The order in which this card should be displayed relative to other cards.
    /// </summary>
    public int DisplayOrder { get; set; }

    /// <summary>
    /// Optional title for the card
    /// </summary>
    public string? Title { get; set; }

    /// <summary>
    /// Optional subtitle for the card
    /// </summary>
    public string? SubTitle { get; set; }

    /// <summary>
    /// Optional description for the card
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// The value associated with this card, which will be submitted when selected.
    /// </summary>
    public required string Value { get; set; }

    /// <summary>
    /// Optional image asset ID for the card, which can be used to reference an image stored in the system. Should not be
    /// used if ImageUri is provided.
    /// </summary>
    public Guid? ImageAssetId { get; set; }

    /// <summary>
    /// Optional URI for an image to be displayed on the card. Should not be used if ImageAssetId is provided.
    /// </summary>
    public string? ImageUri { get; set; }
}