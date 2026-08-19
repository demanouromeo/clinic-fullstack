using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace CliniquesSainteSylvie.Desktop.Behaviors;

public enum NumericInputMode
{
    Integer,
    Decimal,
}

/// <summary>
/// Attached behavior that blocks non-numeric keystrokes and pasted text on a TextBox.
/// Plain WPF TextBox has no equivalent of HTML's &lt;input type="number"&gt; (used throughout
/// the React frontend), so numeric-only fields need this instead.
/// </summary>
public static class NumericInputBehavior
{
    public static readonly DependencyProperty ModeProperty =
        DependencyProperty.RegisterAttached(
            "Mode",
            typeof(NumericInputMode?),
            typeof(NumericInputBehavior),
            new PropertyMetadata(null, OnModeChanged));

    public static void SetMode(DependencyObject element, NumericInputMode? value) => element.SetValue(ModeProperty, value);

    public static NumericInputMode? GetMode(DependencyObject element) => (NumericInputMode?)element.GetValue(ModeProperty);

    private static void OnModeChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is not TextBox textBox) return;

        textBox.PreviewTextInput -= OnPreviewTextInput;
        textBox.PreviewKeyDown -= OnPreviewKeyDown;
        DataObject.RemovePastingHandler(textBox, OnPaste);

        if (e.NewValue is NumericInputMode)
        {
            textBox.PreviewTextInput += OnPreviewTextInput;
            textBox.PreviewKeyDown += OnPreviewKeyDown;
            DataObject.AddPastingHandler(textBox, OnPaste);
        }
    }

    private static void OnPreviewKeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Space) e.Handled = true;
    }

    private static void OnPreviewTextInput(object sender, TextCompositionEventArgs e)
    {
        var textBox = (TextBox)sender;
        e.Handled = !IsValid(GetProposedText(textBox, e.Text), GetMode(textBox)!.Value);
    }

    private static void OnPaste(object sender, DataObjectPastingEventArgs e)
    {
        var textBox = (TextBox)sender;
        if (!e.DataObject.GetDataPresent(DataFormats.Text))
        {
            e.CancelCommand();
            return;
        }

        var pasted = (string)e.DataObject.GetData(DataFormats.Text);
        if (!IsValid(GetProposedText(textBox, pasted), GetMode(textBox)!.Value))
        {
            e.CancelCommand();
        }
    }

    private static string GetProposedText(TextBox textBox, string input)
    {
        var text = textBox.Text.Remove(textBox.SelectionStart, textBox.SelectionLength);
        return text.Insert(textBox.SelectionStart, input);
    }

    private static bool IsValid(string text, NumericInputMode mode)
    {
        if (text.Length == 0) return true;
        var pattern = mode == NumericInputMode.Integer ? @"^\d+$" : @"^\d*\.?\d*$";
        return Regex.IsMatch(text, pattern);
    }
}
