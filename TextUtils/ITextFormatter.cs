namespace TextUtils;

public interface ITextFormatter
{
    string RemoveExtraSpaces(string text);
    string ChangeCase(string text, TextCase textCase);
    string JustifyText(string text, int lineWidth = 80);
}