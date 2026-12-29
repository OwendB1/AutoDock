using System;
using System.Collections.Generic;
using Sandbox;
using Sandbox.Graphics.GUI;
using VRage.Utils;
using VRageMath;

namespace ClientPlugin.Settings;

internal class SettingsScreen : MyGuiScreenBase
{
    public readonly string FriendlyName;
    public Func<List<MyGuiControlBase>> GetControls;

    public override string GetFriendlyName() => FriendlyName;

    public SettingsScreen(
        string friendlyName,
        Func<List<MyGuiControlBase>> getControls,
        Vector2? position = null,
        Vector2? size = null

    ) : base(
        position ?? new Vector2(0.5f, 0.5f),
        MyGuiConstants.SCREEN_BACKGROUND_COLOR,
        size ?? new Vector2(0.3f, 0.42f),
        false,
        null,
        MySandboxGame.Config.UIBkOpacity,
        MySandboxGame.Config.UIOpacity)
    {
        FriendlyName = friendlyName;
        GetControls = getControls;

        EnabledBackgroundFade = true;
        m_closeOnEsc = true;
        m_drawEvenWithoutFocus = true;
        CanHideOthers = true;
        CanBeHidden = true;
        CloseButtonEnabled = true;
    }

    public void UpdateSize(Vector2 screenSize)
    {
        Size = screenSize;
        CloseButtonEnabled = CloseButtonEnabled; // Force close button to update
    }

    public override void LoadContent()
    {
        base.LoadContent();
        RecreateControls(true);
    }

    public override void OnRemoved()
    {
        try
        {
            ConfigStorage.Save(Config.Current);
        }
        catch (Exception exception)
        {
            MyLog.Default.Warning($"{Plugin.Name}: Failed to save config: {exception}");
        }

        base.OnRemoved();
    }

    public override void RecreateControls(bool constructor)
    {
        base.RecreateControls(constructor);
        AddCaption(Name);

        foreach (var item in GetControls())
        {
            Controls.Add(item);
        }
    }
}