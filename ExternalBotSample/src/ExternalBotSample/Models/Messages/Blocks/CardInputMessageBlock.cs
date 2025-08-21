namespace ExternalBotSample.Models.Messages.Blocks;

/// <summary>
/// Block that presents a card picker input to the user.
/// </summary>
public class CardInputMessageBlock : InputMessageBlock
{
    public override string Type => nameof(CardInputMessageBlock);

    /// <summary>
    /// The layout to use for displaying the cards in the picker. Options are Top, Left, Right, Center, None.
    /// </summary>
    public required string ImageLayout { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the user can search for cards in the picker.
    /// </summary>
    public bool CanSearch { get; set; }

    /// <summary>
    /// The available cards that the user can select from.
    /// </summary>
    public List<Card> Cards { get; set; } = [];
}