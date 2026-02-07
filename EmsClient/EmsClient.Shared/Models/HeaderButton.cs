using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using MudBlazor;

namespace EmsClient.Shared.Models;

public class HeaderButton
{
    public required string Text { get; set; }
    public Color Color { get; set; }
    public Variant Variant { get; set; }
    public string? Icon { get; set; }
    public required EventCallback<MouseEventArgs> OnClick { get; set; }
    public bool Disabled { get; set; }
    public ButtonType Type { get; set; }
    public HeaderButton()
    {
    }
    //public HeaderButton(string text, Color color, Variant variant, EventCallback<MouseEventArgs> onClick, bool disabled, string? icon = null)
    //{
    //    this.Text = text;
    //    this.Color = color;
    //    this.Variant = variant;
    //    this.OnClick = onClick;
    //    this.Disabled = disabled;
    //    if (icon is not null)
    //    {
    //        this.Icon = icon;
    //    }
    //    this.Type = 
    //}


}
public enum ButtonType
{
    Delete = 0,
    Edit = 1,
    DeleteRange = 2,
    HBD = 3,
}
public class ButtonInitInfo()
{
    public required ButtonType Type { get; set; }
    public required EventCallback<MouseEventArgs> OnClick { get; set; }

}