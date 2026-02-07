using EmsClient.Shared.Models;
using MudBlazor;

namespace EmsClient.Shared.Services;

public class HeaderButtonManager
{
    private List<HeaderButton> Buttons = new();
    public event Action? OnButtonsChanged;
    public IReadOnlyList<HeaderButton>? GetButtons() => Buttons.AsReadOnly();
    private void SetButtons(List<HeaderButton> buttons)
    {
        Buttons = buttons;
        OnButtonsChanged?.Invoke();
    }
    public void ClearButtons()
    {
        Buttons.Clear();
        OnButtonsChanged?.Invoke();
    }

    public void RemoveButtons(Models.ButtonType ButtonToRemove)
    {
        if (Buttons == null) return;
        var b = Buttons.Where(b => b.Type == ButtonToRemove).FirstOrDefault();
        if (b != null)
        {
            Buttons.Remove(b);
            OnButtonsChanged?.Invoke();
        }
    }
    public void AddButtonsRange(List<ButtonInitInfo> Infos)
    {
        var existing = Infos.Where(i => Buttons.Select(b => b.Type).Contains(i.Type));
        foreach (var i in existing)
        {
            Infos.Remove(i);
        }
        var buttons = CreateButtonsFactory(Infos);
        if (Buttons is not null)
        {
            Buttons.AddRange(buttons);
            OnButtonsChanged?.Invoke();
        }
    }
    public void AddButton(ButtonInitInfo Info)
    {
        if (Buttons.Select(b => b.Type).Contains(Info.Type))
            return;

        var buttons = CreateButtonsFactory(new List<ButtonInitInfo> { Info });
        if (Buttons != null)
        {
            Buttons.AddRange(buttons);
            OnButtonsChanged?.Invoke();
        }
    }
    public List<HeaderButton> CreateButtonsFactory(List<ButtonInitInfo> Infos)
    {
        List<HeaderButton> buttons = new();
        foreach (ButtonInitInfo info in Infos)
        {
            switch (info.Type)
            {
                case Models.ButtonType.Delete:
                    var DeleteButton = new HeaderButton()
                    {
                        Text = "Delete",
                        Color = Color.Error,
                        Variant = Variant.Outlined,
                        Icon = Icons.Material.Filled.Delete,
                        Disabled = false,
                        OnClick = info.OnClick,
                        Type = info.Type,
                    };
                    buttons.Add(DeleteButton);
                    break;

                case Models.ButtonType.Edit:
                    var EditButton = new HeaderButton()
                    {
                        Text = "Edit",
                        Color = Color.Default,
                        Variant = Variant.Outlined,
                        Icon = Icons.Material.Filled.Edit,
                        Disabled = false,
                        OnClick = info.OnClick,
                        Type = info.Type,
                    };
                    buttons.Add(EditButton);
                    break;
                case Models.ButtonType.DeleteRange:
                    var DeleteRangedButton = new HeaderButton()
                    {
                        Text = "Delete Multiple",
                        Color = Color.Error,
                        Variant = Variant.Outlined,
                        Icon = Icons.Material.Filled.DeleteSweep,
                        Disabled = false,
                        OnClick = info.OnClick,
                        Type = info.Type,
                    };
                    buttons.Add(DeleteRangedButton);
                    break;
                case Models.ButtonType.HBD:
                    var HBDButton = new HeaderButton()
                    {
                        Text = "Press",
                        Color = Color.Success,
                        Variant = Variant.Outlined,
                        Icon = Icons.Material.Filled.ViewComfy,
                        Disabled = false,
                        OnClick = info.OnClick,
                        Type = info.Type,
                    };
                    buttons.Add(HBDButton);
                    break;

                default:
                    break;
            }
        }
        return buttons;
    }


}
