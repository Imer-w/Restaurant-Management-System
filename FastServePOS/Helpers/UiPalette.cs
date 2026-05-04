using System.Drawing;
using System.Windows.Forms;

namespace FastServePOS.Helpers
{
    public static class UiPalette
    {
        public static readonly Color Primary = Color.FromArgb(32, 76, 140);
        public static readonly Color PrimaryDark = Color.FromArgb(21, 49, 91);
        public static readonly Color Surface = Color.FromArgb(244, 246, 249);
        public static readonly Color Accent = Color.FromArgb(232, 125, 49);
        public static readonly Color Success = Color.FromArgb(52, 168, 83);
        public static readonly Color Warning = Color.FromArgb(251, 188, 5);
        public static readonly Color Danger = Color.FromArgb(217, 48, 37);

        public static void ApplyGlobalStyles()
        {
            Application.ApplicationExit += delegate { };
        }

        public static Button CreatePrimaryButton(string text)
        {
            return CreateButton(text, Primary, Color.White);
        }

        public static Button CreateSecondaryButton(string text)
        {
            return CreateButton(text, Color.White, PrimaryDark);
        }

        public static Button CreateStatusButton(string text, Color background)
        {
            return CreateButton(text, background, Color.White);
        }

        private static Button CreateButton(string text, Color backColor, Color foreColor)
        {
            var button = new Button();
            button.Text = text;
            button.Height = 38;
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.BackColor = backColor;
            button.ForeColor = foreColor;
            button.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            button.Margin = new Padding(5);
            return button;
        }
    }
}
