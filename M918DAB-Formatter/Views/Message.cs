namespace M918DAB_Formatter.Views;

public sealed record Message(MessageKind Kind, string Heading, string Text, string AcceptText = "OK", string? DeclineText = null, bool IsDeclineDefault = false);
