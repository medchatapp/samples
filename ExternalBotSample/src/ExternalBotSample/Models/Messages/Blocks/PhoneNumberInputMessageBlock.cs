namespace ExternalBotSample.Models.Messages.Blocks;

/// <summary>
/// Block that presents a phone number input field to the user.
/// </summary>
public class PhoneNumberInputMessageBlock : InputMessageBlock
{
    public override string Type => nameof(PhoneNumberInputMessageBlock);

    /// <summary>
    /// Optional placeholder text for the phone number input field.
    /// </summary>
    public string? Placeholder { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether international phone numbers are allowed.
    /// </summary>
    public bool AllowInternational { get; set; }
}
