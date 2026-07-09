using MudBlazor;

namespace HRIS.Web.Layout
{
    public static class HRISTheme
    {
        public static MudTheme Theme => new MudTheme()
        {
            PaletteLight = new PaletteLight()
            {
                Primary = "#1E293B",
                Secondary = "#0F766E",
                Tertiary = "#2DD4BF",
                Background = "#F8FAFC",
                Surface = "#FFFFFF",
                TextPrimary = "#191C1E",
                TextSecondary = "#45474C",
                LinesDefault = "#E2E8F0",
                Divider = "#E2E8F0",
                Success = "#006A63",
                Error = "#BA1A1A",
                Warning = "#E65100",
                Info = "#0EA5E9",
                AppbarBackground = "#FFFFFF",
                AppbarText = "#191C1E",
                DrawerBackground = "#1E293B",
                DrawerText = "#FFFFFF",
                DrawerIcon = "#8590A6"                
            },
            LayoutProperties = new LayoutProperties()
            {
                DefaultBorderRadius = "0.25rem",
                DrawerWidthLeft = "260px"
            },
            Typography = new Typography()
            {
                Default = new DefaultTypography()
                {
                    FontFamily = new[] { "Inter", "sans-serif" },
                    FontSize = "14px",
                    FontWeight = "400",
                    LineHeight = "1.42"
                },

                H1 = new H1Typography() { FontFamily = new[] { "Geist", "sans-serif" }, FontSize = "36px", FontWeight = "600", LineHeight = "1.22", LetterSpacing = "-0.02em" },
                H2 = new H2Typography() { FontFamily = new[] { "Geist", "sans-serif" }, FontSize = "24px", FontWeight = "600", LineHeight = "1.33", LetterSpacing = "-0.01em" },
                H3 = new H3Typography() { FontFamily = new[] { "Geist", "sans-serif" }, FontSize = "20px", FontWeight = "500", LineHeight = "1.4" },

                Button = new ButtonTypography { FontFamily = new[] { "Geist", "sans-serif" }, FontSize = "13px", FontWeight = "500", LetterSpacing = "0.01em" },
                Caption = new CaptionTypography() { FontFamily = new[] { "Geist", "sans-serif" }, FontSize = "11px", FontWeight = "600", LetterSpacing = "0.05em" },

                Body1 = new Body1Typography() { FontFamily = new[] { "Inter", "sans-serif" }, FontSize = "16px", FontWeight = "400", LineHeight = "1.5" },
                Body2 = new Body2Typography() { FontFamily = new[] { "Inter", "sans-serif" }, FontSize = "14px", FontWeight = "400", LineHeight = "1.42" }
            }
        };
    }
}
