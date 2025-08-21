using ExternalBotSample.Models.Messages;
using ExternalBotSample.Models.Messages.Blocks;

namespace ExternalBotSample.Services;

public static class RandomMessageGenerator
{
    private static readonly Random Random = new();

    private static readonly List<Func<MessageBlock>> MessageBlockGenerators =
    [
        GenerateAnswerBotArticleMessageBlock,
        //GenerateCardInputMessageBlock,
        GenerateDatePickerInputMessageBlock,
        GenerateDropDownInputMessageBlock,
        GenerateFileDownloadInputMessageBlock,
        GenerateFileUploadInputMessageBlock,
        GenerateGenderInputMessageBlock,
        GenerateMultiChoiceInputMessageBlock,
        GenerateParagraphInputMessageBlock,
        GeneratePhoneNumberInputMessageBlock,
        GenerateScaleInputMessageBlock,
        GenerateSecretInputMessageBlock,
        GenerateSignatureInputMessageBlock,
        GenerateTextInputMessageBlock,
        GenerateTextMessageBlock,
        GenerateTimePickerInputMessageBlock
    ];

    public static List<MessageBlock> GenerateRandomMessageBlocks()
    {
        return [MessageBlockGenerators[Random.Next(0, MessageBlockGenerators.Count)]()];
    }

    private static MessageBlock GenerateAnswerBotArticleMessageBlock()
    {
        return new AnswerBotArticleMessageBlock
        {
            Id = Guid.NewGuid().ToString(),
            AnswerBotId = Guid.Parse("d0f4114d-361e-b8c1-c332-3a1bbb9e18bf"),
            ArticleShortCode = "pk2md6t044"
        };
    }

    private static MessageBlock GenerateCardInputMessageBlock()
    {
        return new CardInputMessageBlock
        {
            Id = Guid.NewGuid().ToString(),
            ImageLayout = "Left",
            CanSearch = true,
            Cards =
            [
                new Card {Title = "Apple", SubTitle = "A sweet red fruit", Value = "apple"},
                new Card {Title = "Banana", SubTitle = "A long yellow fruit", Value = "banana"},
                new Card {Title = "Cherry", SubTitle = "A small red fruit", Value = "cherry"}
            ]
        };
    }

    private static MessageBlock GenerateDatePickerInputMessageBlock()
    {
        return new DatePickerInputMessageBlock
        {
            Id = Guid.NewGuid().ToString(),
            Label = "Select your birth date",
            Placeholder = "MM/DD/YYYY",
            DaysInTheFutureLimit = 0,
            DaysInThePastLimit = 365 * 120, // 120 years
            PickerType = PickerType.Single,
            DateFormatOption = new DateFormatOption
            {
                Example = "05/24/2003",
                FormatString = "MM/dd/yyyy"
            }
        };
    }

    private static MessageBlock GenerateDropDownInputMessageBlock()
    {
        return new DropDownInputMessageBlock
        {
            Id = Guid.NewGuid().ToString(),
            Label = "What is the best day of the week?",
            AllowCustomInput = false,
            Options =
            [
                new DropDownOption {Label = "Monday", Value = "mon"},
                new DropDownOption {Label = "Tuesday", Value = "tue"},
                new DropDownOption {Label = "Wednesday", Value = "wed"},
                new DropDownOption {Label = "Thursday", Value = "thu"},
                new DropDownOption {Label = "Friday", Value = "fri"},
                new DropDownOption {Label = "Saturday", Value = "sat"},
                new DropDownOption {Label = "Sunday", Value = "sun"}
            ]
        };
    }

    private static MessageBlock GenerateFileDownloadInputMessageBlock()
    {
        return new FileDownloadInputMessageBlock
        {
            Id = Guid.NewGuid().ToString(),
            Label = "Download our brochure",
            FileName = "Focusrite Control Scarlett 2nd Gen User Guid - EN.pdf",
            AssetId = Guid.Parse("f1830c5a-c758-e6d8-5361-3a0cb09d1b8a")
        };
    }

    private static MessageBlock GenerateGenderInputMessageBlock()
    {
        return new GenderInputMessageBlock
        {
            Id = Guid.NewGuid().ToString(),
            Label = "Select your gender",
            Placeholder = "Select option from list",
            Options = ["Male", "Female"]
        };
    }

    private static MessageBlock GenerateFileUploadInputMessageBlock()
    {
        return new FileUploadInputMessageBlock
        {
            Id = Guid.NewGuid().ToString(),
            Label = "Upload your file"
        };
    }

    private static MessageBlock GenerateMultiChoiceInputMessageBlock()
    {
        return new MultiChoiceInputMessageBlock
        {
            Id = Guid.NewGuid().ToString(),
            Label = "What is the meaning of life?",
            IsMultiSelectEnabled = true,
            DisplayMode = MultiChoiceInputDisplayMode.Buttons,
            NullOptionLabel = "None of the above",
            Options =
            [
                new MultiChoiceOption {Label = "To be happy", Value = "happy"},
                new MultiChoiceOption {Label = "To help others", Value = "help"},
                new MultiChoiceOption {Label = "To love", Value = "love"},
                new MultiChoiceOption {Label = "42", Value = "42"}
            ]
        };
    }

    private static MessageBlock GenerateParagraphInputMessageBlock()
    {
        return new ParagraphInputMessageBlock
        {
            Id = Guid.NewGuid().ToString(),
            Label = "Tell us a bit about yourself",
            Placeholder = "Type your answer here"
        };
    }

    private static MessageBlock GeneratePhoneNumberInputMessageBlock()
    {
        return new PhoneNumberInputMessageBlock
        {
            Id = Guid.NewGuid().ToString(),
            Label = "What is your phone number?",
            Placeholder = "Enter your phone number",
            AllowInternational = true
        };
    }

    private static MessageBlock GenerateScaleInputMessageBlock()
    {
        return new ScaleInputMessageBlock
        {
            Id = Guid.NewGuid().ToString(),
            Label = "How satisfied are you with our service?",
            MinValue = 1,
            MaxValue = 10,
            Step = 1,
            MinLabel = "Not satisfied",
            MaxLabel = "Very satisfied",
        };
    }

    private static MessageBlock GenerateSecretInputMessageBlock()
    {
        return new SecretInputMessageBlock
        {
            Id = Guid.NewGuid().ToString(),
            Label = "What was the name of your childhood best friend?",
            Placeholder = "Answer here"
        };
    }

    private static MessageBlock GenerateSignatureInputMessageBlock()
    {
        return new SignatureInputMessageBlock
        {
            Id = Guid.NewGuid().ToString(),
            Label = "Sign here",
            ShouldIncludeTerms = true,
            IsSignatureImageRequired = true,
            TermsLabel = "Terms and Conditions",
            TermsButtonText = "View Terms",
            TermsUrl = "https://medchatapp.com/site/terms-of-service",
            SignatureLabel = "Signature",
            SignaturePlaceholder = "Type full name here",
            SignatureImageLabel = "Signature Image",
            SignatureImagePlaceholder = "Sign here",
            EmailLabel = "Email",
            EmailPlaceholder = "Enter your email address"
        };
    }

    private static MessageBlock GenerateTextInputMessageBlock()
    {
        return new TextInputMessageBlock
        {
            Id = Guid.NewGuid().ToString(),
            Label = "What is your favorite color?",
            Placeholder = "Type your answer here"
        };
    }

    private static MessageBlock GenerateTextMessageBlock()
    {
        return new TextMessageBlock
        {
            Id = Guid.NewGuid().ToString(),
            Text = "This is an example text message block."
        };
    }

    private static MessageBlock GenerateTimePickerInputMessageBlock()
    {
        return new TimePickerInputMessageBlock
        {
            Id = Guid.NewGuid().ToString(),
            Label = "What time would you like for your appointment?",
            Placeholder = "Select an option",
            PickerType = PickerType.Single,
            StartTimeLimit = "08:00",
            EndTimeLimit = "17:00",
            TimeIntervalInMinutes = 30
        };
    }
}