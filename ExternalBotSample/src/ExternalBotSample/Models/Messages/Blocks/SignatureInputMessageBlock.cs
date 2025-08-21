namespace ExternalBotSample.Models.Messages.Blocks;

/// <summary>
/// Block that presents a digital signature input to the user.
/// </summary>
public class SignatureInputMessageBlock : InputMessageBlock
{
    public override string Type => nameof(SignatureInputMessageBlock);

    /// <summary>
    /// Gets or sets a value indicating whether the terms and conditions should be included in the signature input block.
    /// </summary>
    public bool ShouldIncludeTerms { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether a signature image is required.
    /// </summary>
    public bool IsSignatureImageRequired { get; set; }

    /// <summary>
    /// The label for the terms and conditions section, if applicable.
    /// </summary>
    public string? TermsLabel { get; set; }

    /// <summary>
    /// The text for the button that the user can click to view the terms and conditions.
    /// </summary>
    public string? TermsButtonText { get; set; }

    /// <summary>
    /// The public URL where the terms and conditions can be viewed.
    /// </summary>
    public string? TermsUrl { get; set; }

    /// <summary>
    /// Gets or sets the label associated with the text signature input.
    /// </summary>
    public string? SignatureLabel { get; set; }

    /// <summary>
    /// Gets or sets the placeholder text for the text signature input field.
    /// </summary>
    public string? SignaturePlaceholder { get; set; }

    /// <summary>
    /// Gets or sets the label for the signature image input, if applicable.
    /// </summary>
    public string? SignatureImageLabel { get; set; }

    /// <summary>
    /// Gets or sets the placeholder text for the signature image input field, if applicable.
    /// </summary>
    public string? SignatureImagePlaceholder { get; set; }

    /// <summary>
    /// Gets or sets the label for the email address input field.
    /// </summary>
    public string? EmailLabel { get; set; }

    /// <summary>
    /// Gets or sets the placeholder text for the email address input field.
    /// </summary>
    public string? EmailPlaceholder { get; set; }
}