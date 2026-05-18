using NativeMessageBox;

namespace Terr3D.Utils;

/// <summary>
/// Provides access to native system dialogue boxes.
/// </summary>
public static class NativeDialogue
{
    /// <summary>
    /// Shows a simple system message box with an OK button.
    /// </summary>
    /// <param name="message">The message to display.</param>
    /// <param name="title">The title of the message box.</param>
    public static void ShowMessage(string message, string title = "Terr3D")
    {
        var buttons = new List<MessageBoxButton>
        {
            new MessageBoxButton(1, "OK", MessageBoxButtonKind.Primary, true, false)
        };

        var options = new MessageBoxOptions(message, buttons, title, MessageBoxIcon.Information);

        NativeMessageBoxClient.ShowAsync(options).GetAwaiter().GetResult();
    }

    /// <summary>
    /// Shows a system error box.
    /// </summary>
    public static void ShowError(string message, string title = "Error")
    {
        var buttons = new List<MessageBoxButton>
        {
            new MessageBoxButton(1, "OK", MessageBoxButtonKind.Primary, true, false)
        };

        var options = new MessageBoxOptions(message, buttons, title, MessageBoxIcon.Error);

        NativeMessageBoxClient.ShowAsync(options).GetAwaiter().GetResult();
    }

    /// <summary>
    /// Shows a message box asynchronously.
    /// </summary>
    public static async Task ShowMessageAsync(string message, string title = "Terr3D")
    {
        var buttons = new List<MessageBoxButton>
        {
            new MessageBoxButton(1, "OK", MessageBoxButtonKind.Primary, true, false)
        };

        var options = new MessageBoxOptions(message, buttons, title, MessageBoxIcon.Information);

        await NativeMessageBoxClient.ShowAsync(options);
    }
}
