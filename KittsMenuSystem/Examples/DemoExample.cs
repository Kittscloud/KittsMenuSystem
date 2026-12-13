using KittsMenuSystem.Features.Menus;
using KittsMenuSystem.Features.Settings;
using PlayerRoles;
using System;
using System.Collections.Generic;
using UserSettings.ServerSpecific;

namespace KittsMenuSystem.Examples;

internal class DemoExample : Menu
{
    private static readonly string[] _options =
    [
        "Option 1",
        "Option 2",
        "Option 3",
        "Option 4"
    ];

    public override List<BaseSetting> Settings(ReferenceHub hub) =>
    [
        new GroupHeader("GroupHeader"),
        new ABButton("TwoButtonsSetting", "Option A", "Option B"),
        new TextArea("TextArea"),
        new TextArea("Multiline collapsable TextArea.\nThis is another line\nAnd another.", SSTextArea.FoldoutMode.ExtendedByDefault),
        new Slider( "SliderSetting", 0.0f, 1f),
        new TextBox("Textbox"),
        new Keybind("KeybindSetting"),
        new Dropdown("DropdownSetting", _options),
        new Dropdown("Scrollable DropdownSetting", _options, entryType: SSDropdownSetting.DropdownEntryType.Scrollable),
        new Button("Button", "Press me!", (_, _) => { }),
        new GroupHeader("Hints", hint: "Group headers are used to separate settings into subcategories."),
        new ABButton("Another TwoButtonsSetting", "Option A", "Option B", hint: "Two Buttons are used to store Boolean values."),
        new Slider("Another SliderSetting", 0.0f, 1f, hint: "Sliders store a numeric value within a defined range."),
        new TextBox("Another Textbox", hint: "Plaintext fields store any provided text."),
        new Keybind("Another KeybindSetting", hint: "Allows checking if the player is currently holding the action key."),
        new Dropdown("Another DropdownSetting", _options, hint: "Stores an integer value between 0 and the length of options minus 1."),
        new Dropdown("Another Scrollable DropdownSetting", _options, entryType: SSDropdownSetting.DropdownEntryType.Scrollable),
        new Button("Another Button", "Press me! (again)", (_, _) => { }, hint: "Triggers an event whenever it is pressed."),
        new TextBox("You are spectator", isVisible: (h) => !h.IsAlive()),
        new Button("Go to Previous Menu", "Go", (h, _) => h.GoBack()),
        new ABButton(1, "Parent TwoButtonsSetting", "Option A", "Option B", hint: "This setting parents the dependent slider."),
        new Slider("Dependent Slider", 0.0f, 1f, hint: "This slider depends on the option selected above.", isVisible: (h) => h.GetSetting<DemoExample, SSTwoButtonsSetting>(1).SyncIsB == true),
    ];

    public override string Name { get; } = "Demo Example";
    public override int Id { get; } = -2;
    public override Type ParentMenu { get; set; } = typeof(MainExample);
}