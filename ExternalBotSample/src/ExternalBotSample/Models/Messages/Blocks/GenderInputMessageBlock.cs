namespace ExternalBotSample.Models.Messages.Blocks;

/// <summary>
/// Block that presents a gender input to the user.
/// </summary>
public class GenderInputMessageBlock : InputMessageBlock
{
    public override string Type => nameof(GenderInputMessageBlock);

    /// <summary>
    /// Optional placeholder for the gender input field.
    /// </summary>
    public string? Placeholder { get; set; }

    /// <summary>
    /// The list of shown gender options. The following options are available: Female, Male, Unknown, Other, Nonbinary.
    /// </summary>
    public List<string> Options { get; set; } = [];
}