using System.Text.Json.Serialization;

namespace ExternalBotSample.Models.Messages.Blocks;

[JsonPolymorphic(TypeDiscriminatorPropertyName = "Type")]
[JsonDerivedType(typeof(AnswerBotArticleMessageBlock), typeDiscriminator: nameof(AnswerBotArticleMessageBlock))]
[JsonDerivedType(typeof(CardInputMessageBlock), typeDiscriminator: nameof(CardInputMessageBlock))]
[JsonDerivedType(typeof(ContainerMessageBlock), typeDiscriminator: nameof(ContainerMessageBlock))]
[JsonDerivedType(typeof(DatePickerInputMessageBlock), typeDiscriminator: nameof(DatePickerInputMessageBlock))]
[JsonDerivedType(typeof(DropDownInputMessageBlock), typeDiscriminator: nameof(DropDownInputMessageBlock))]
[JsonDerivedType(typeof(FileDownloadInputMessageBlock), typeDiscriminator: nameof(FileDownloadInputMessageBlock))]
[JsonDerivedType(typeof(FileUploadInputMessageBlock), typeDiscriminator: nameof(FileUploadInputMessageBlock))]
[JsonDerivedType(typeof(GenderInputMessageBlock), typeDiscriminator: nameof(GenderInputMessageBlock))]
[JsonDerivedType(typeof(MetadataMessageBlock), typeDiscriminator: nameof(MetadataMessageBlock))]
[JsonDerivedType(typeof(MultiChoiceInputMessageBlock), typeDiscriminator: nameof(MultiChoiceInputMessageBlock))]
[JsonDerivedType(typeof(ParagraphInputMessageBlock), typeDiscriminator: nameof(ParagraphInputMessageBlock))]
[JsonDerivedType(typeof(PhoneNumberInputMessageBlock), typeDiscriminator: nameof(PhoneNumberInputMessageBlock))]
[JsonDerivedType(typeof(ScaleInputMessageBlock), typeDiscriminator: nameof(ScaleInputMessageBlock))]
[JsonDerivedType(typeof(SecretInputMessageBlock), typeDiscriminator: nameof(SecretInputMessageBlock))]
[JsonDerivedType(typeof(SignatureInputMessageBlock), typeDiscriminator: nameof(SignatureInputMessageBlock))]
[JsonDerivedType(typeof(SubmittedFormMessageBlock), typeDiscriminator: nameof(SubmittedFormMessageBlock))]
[JsonDerivedType(typeof(SubmittedInputMessageBlock), typeDiscriminator: nameof(SubmittedInputMessageBlock))]
[JsonDerivedType(typeof(TextInputMessageBlock), typeDiscriminator: nameof(TextInputMessageBlock))]
[JsonDerivedType(typeof(TextMessageBlock), typeDiscriminator: nameof(TextMessageBlock))]
[JsonDerivedType(typeof(TimePickerInputMessageBlock), typeDiscriminator: nameof(TimePickerInputMessageBlock))]
public abstract class MessageBlock
{
    public abstract string Type { get; }

    /// <summary>
    /// This ID must be unique within the message.
    /// </summary>
    public required string Id { get; set; }
}