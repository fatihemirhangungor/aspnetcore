using System;

namespace ECommerce.Api.Options;

public class ShopSettingsOption
{
    public string Currency { get; set; } = string.Empty;
    public int MaxOrderItems { get; set; }
    public const string ShopSettings = "ShopSettings";
}
