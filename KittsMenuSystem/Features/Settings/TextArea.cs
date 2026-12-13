using Mirror;
using System;
using TMPro;
using UserSettings.ServerSpecific;

namespace KittsMenuSystem.Features.Settings;

/// <summary>
/// Initialize new <see cref="TextArea"/> setting with base <see cref="SSTextArea"/>.
/// </summary>
/// <remarks>
/// Initialize new <see cref="TextArea"/>.
/// </remarks>
/// <param name="id">Id of <see cref="SSTextArea"/>.</param>
/// <param name="content">Text in <see cref="SSTextArea"/>.</param>
/// <param name="foldoutMode">Mode that the text folds out.</param>
/// <param name="collapsedText">Text in <see cref="SSTextArea"/> when collapsed.</param>
/// <param name="textAlignment">Alignment of text.</param>
/// <param name="isVisible">Visibility of the setting.</param>
public class TextArea(int? id, string content, SSTextArea.FoldoutMode foldoutMode = SSTextArea.FoldoutMode.NotCollapsable, string collapsedText = null, TextAlignmentOptions textAlignment = TextAlignmentOptions.TopLeft, Func<ReferenceHub, bool?> isVisible = null)
    : BaseSetting(new SSTextArea(id ?? (content + nameof(TextArea)).GetStableHashCode(), content, foldoutMode, collapsedText, textAlignment), isVisible)
{
    /// <summary>
    /// Initialize new <see cref="TextArea"/> setting (automatic id) with base <see cref="SSTextArea"/>.
    /// </summary>
    /// <remarks>
    /// Initialize new <see cref="TextArea"/>.
    /// </remarks>
    /// <param name="content">Text in <see cref="SSTextArea"/>.</param>
    /// <param name="foldoutMode">Mode that the text folds out.</param>
    /// <param name="collapsedText">Text in <see cref="SSTextArea"/> when collapsed.</param>
    /// <param name="textAlignment">Alignment of text.</param>
    /// <param name="isVisible">Visibility of the setting.</param>
    public TextArea(string content, SSTextArea.FoldoutMode foldoutMode = SSTextArea.FoldoutMode.NotCollapsable, string collapsedText = null, TextAlignmentOptions textAlignment = TextAlignmentOptions.TopLeft, Func<ReferenceHub, bool?> isVisible = null)
        : this(null, content, foldoutMode, collapsedText, textAlignment, isVisible) { }

    /// <summary>
    /// Shortcut to underlying <see cref="BaseSetting.Label"/> to match naming.
    /// </summary>
    public string Content
    {
        get => Label;
        set => Label = value;
    }
}
