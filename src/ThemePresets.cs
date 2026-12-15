using System;
using System.Collections.Generic;

namespace RightClickStudio
{
    public class ThemePresetDef
    {
        public string Id { get; set; }
        public string NameKey { get; set; }
        public string FallbackName { get; set; }
        public string Dark { get; set; }
        public int Effect { get; set; }
        public int Opacity { get; set; }
        public int BorderRadius { get; set; }
        public int ItemRadius { get; set; }
        public int BorderPadX { get; set; }
        public int BorderPadY { get; set; }
        public int ItemPadX { get; set; }
        public int ItemPadY { get; set; }
        public bool Shadow { get; set; }
        public string BgColor { get; set; }
        public string BorderColor { get; set; }
        public string TextNormal { get; set; }
        public string TextSelect { get; set; }
        public string BackSelect { get; set; }
        public string SepColor { get; set; }
        public string[] Swatches { get; set; }

        public ThemePresetDef(
            string id, string nameKey, string fallbackName,
            string dark, int effect, int opacity, int borderRadius, int itemRadius,
            int borderPadX, int borderPadY, int itemPadX, int itemPadY, bool shadow,
            string bgColor, string borderColor, string textNormal, string textSelect, string backSelect, string sepColor,
            string[] swatches)
        {
            Id = id;
            NameKey = nameKey;
            FallbackName = fallbackName;
            Dark = dark;
            Effect = effect;
            Opacity = opacity;
            BorderRadius = borderRadius;
            ItemRadius = itemRadius;
            BorderPadX = borderPadX;
            BorderPadY = borderPadY;
            ItemPadX = itemPadX;
            ItemPadY = itemPadY;
            Shadow = shadow;
            BgColor = bgColor;
            BorderColor = borderColor;
            TextNormal = textNormal;
            TextSelect = textSelect;
            BackSelect = backSelect;
            SepColor = sepColor;
            Swatches = swatches;
        }
    }

    public static class ThemePresets
    {
        public static List<ThemePresetDef> GetAll()
        {
            return new List<ThemePresetDef>
            {
                new ThemePresetDef(
                    "win11", "preset.win11", "Win11 Acrylic",
                    "auto", 2, 82, 2, 2, 10, 6, 8, 5, true,
                    "auto", "auto", "auto", "auto", "auto", "auto",
                    new string[] { "#242731", "#3E4354", "#E8ECF4", "#4F7DF3" }),
                new ThemePresetDef(
                    "darkround", "preset.darkround", "Dark Rounded",
                    "true", 2, 88, 3, 2, 10, 6, 10, 5, true,
                    "#1B1D24", "#383C4A", "#E8EAF0", "#FFFFFF", "#2D6CDF", "#343846",
                    new string[] { "#1B1D24", "#383C4A", "#E8EAF0", "#2D6CDF" }),
                new ThemePresetDef(
                    "acrylic", "preset.acrylic", "Crystal Acrylic",
                    "auto", 2, 65, 3, 2, 10, 6, 8, 5, true,
                    "auto", "auto", "auto", "auto", "auto", "auto",
                    new string[] { "#202430", "#4B5268", "#F1F5F9", "#38BDF8" }),
                new ThemePresetDef(
                    "lightmica", "preset.lightmica", "Soft Light Mica",
                    "false", 3, 88, 2, 2, 10, 6, 8, 5, true,
                    "#F6F7FA", "#D6DAE2", "#202228", "#FFFFFF", "#2D6CDF", "#E0E3EA",
                    new string[] { "#F6F7FA", "#D6DAE2", "#202228", "#2D6CDF" }),
                new ThemePresetDef(
                    "catppuccin_mocha", "", "Catppuccin Mocha",
                    "true", 2, 92, 3, 2, 10, 6, 10, 5, true,
                    "#1E1E2E", "#585B70", "#CDD6F4", "#CDD6F4", "#45475A", "#313244",
                    new string[] { "#1E1E2E", "#45475A", "#CDD6F4", "#CBA6F7" }),
                new ThemePresetDef(
                    "catppuccin_macchiato", "", "Catppuccin Macchiato",
                    "true", 2, 92, 3, 2, 10, 6, 10, 5, true,
                    "#24273A", "#5B6078", "#CAD3F5", "#CAD3F5", "#494D64", "#363A4F",
                    new string[] { "#24273A", "#494D64", "#CAD3F5", "#8AADF4" }),
                new ThemePresetDef(
                    "catppuccin_frappe", "", "Catppuccin Frappé",
                    "true", 2, 92, 3, 2, 10, 6, 10, 5, true,
                    "#303446", "#626880", "#C6D0F5", "#C6D0F5", "#51576D", "#414559",
                    new string[] { "#303446", "#51576D", "#C6D0F5", "#CA9EE6" }),
                new ThemePresetDef(
                    "catppuccin_latte", "", "Catppuccin Latte",
                    "false", 2, 94, 3, 2, 10, 6, 10, 5, true,
                    "#EFF1F5", "#BCC0CC", "#4C4F69", "#FFFFFF", "#8839EF", "#CCD0DA",
                    new string[] { "#EFF1F5", "#CCD0DA", "#4C4F69", "#8839EF" }),
                new ThemePresetDef(
                    "tokyo_night", "", "Tokyo Night",
                    "true", 2, 92, 3, 2, 10, 6, 10, 5, true,
                    "#1A1B26", "#3B4261", "#C0CAF5", "#FFFFFF", "#3D59A1", "#292E42",
                    new string[] { "#1A1B26", "#292E42", "#C0CAF5", "#7AA2F7" }),
                new ThemePresetDef(
                    "nord", "", "Nord",
                    "true", 2, 92, 2, 2, 10, 6, 10, 5, true,
                    "#2E3440", "#4C566A", "#ECEFF4", "#2E3440", "#88C0D0", "#3B4252",
                    new string[] { "#2E3440", "#434C5E", "#ECEFF4", "#88C0D0" }),
                new ThemePresetDef(
                    "dracula", "", "Dracula",
                    "true", 2, 92, 3, 2, 10, 6, 10, 5, true,
                    "#282A36", "#6272A4", "#F8F8F2", "#F8F8F2", "#44475A", "#44475A",
                    new string[] { "#282A36", "#44475A", "#F8F8F2", "#BD93F9" }),
                new ThemePresetDef(
                    "gruvbox_dark", "", "Gruvbox Dark",
                    "true", 2, 92, 2, 2, 10, 6, 10, 5, true,
                    "#282828", "#665C54", "#EBDBB2", "#282828", "#D79921", "#3C3836",
                    new string[] { "#282828", "#504945", "#EBDBB2", "#FE8019" }),
                new ThemePresetDef(
                    "rose_pine", "", "Rosé Pine",
                    "true", 2, 92, 3, 2, 10, 6, 10, 5, true,
                    "#191724", "#403D52", "#E0DEF4", "#E0DEF4", "#393552", "#26233A",
                    new string[] { "#191724", "#26233A", "#E0DEF4", "#C4A7E7" }),
                new ThemePresetDef(
                    "one_dark", "", "One Dark",
                    "true", 2, 92, 2, 2, 10, 6, 10, 5, true,
                    "#282C34", "#4B5263", "#ABB2BF", "#FFFFFF", "#3E4451", "#3A3F4B",
                    new string[] { "#282C34", "#3E4451", "#ABB2BF", "#61AFEF" })
            };
        }

        public static ThemePresetDef FindById(string id)
        {
            if (string.IsNullOrEmpty(id)) return null;
            List<ThemePresetDef> all = GetAll();
            for (int i = 0; i < all.Count; i++)
            {
                if (string.Equals(all[i].Id, id, StringComparison.OrdinalIgnoreCase))
                    return all[i];
            }
            return null;
        }
    }
}
