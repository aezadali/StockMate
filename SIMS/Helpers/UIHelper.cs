using System.Drawing;
using System.Windows.Forms;

namespace SIMS.Helpers
{
    public static class UIHelper
    {
        // Color Palette (You can adjust these)
        public static Color PrimaryColor = Color.FromArgb(0, 122, 204); // VS Blue
        public static Color SecondaryColor = Color.FromArgb(45, 45, 48); // Dark Grey
        public static Color BackgroundColor = Color.WhiteSmoke;
        public static Color TextColor = Color.FromArgb(30, 30, 30);
        public static Color LightText = Color.White;

        public static Font MainFont = new Font("Segoe UI", 10F, FontStyle.Regular);
        public static Font HeaderFont = new Font("Segoe UI", 14F, FontStyle.Bold);

        public static void StyleButton(Button btn, bool isPrimary = true)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btn.Cursor = Cursors.Hand;
            
            if (isPrimary)
            {
                btn.BackColor = PrimaryColor;
                btn.ForeColor = LightText;
            }
            else
            {
                btn.BackColor = Color.Gray;
                btn.ForeColor = LightText;
            }
        }

        public static void StyleGrid(DataGridView grid)
        {
            grid.BackgroundColor = Color.White;
            grid.BorderStyle = BorderStyle.None;
            grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            
            grid.EnableHeadersVisualStyles = false;
            grid.ColumnHeadersDefaultCellStyle.BackColor = PrimaryColor;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = LightText;
            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            grid.ColumnHeadersHeight = 35;

            grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(85, 170, 255);
            grid.DefaultCellStyle.SelectionForeColor = Color.White;
            grid.DefaultCellStyle.Font = MainFont;
            grid.RowHeadersVisible = false;
            grid.RowTemplate.Height = 30;
            grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(240, 240, 240);
        }

        public static void StyleTextBox(TextBox txt)
        {
            txt.Font = MainFont;
            txt.BorderStyle = BorderStyle.FixedSingle;
        }
        
        public static void StyleLabel(Label lbl, bool isHeader = false)
        {
            if (isHeader)
            {
                lbl.Font = HeaderFont;
                lbl.ForeColor = PrimaryColor;
            }
            else
            {
                lbl.Font = MainFont;
                lbl.ForeColor = TextColor;
            }
        }
    }
}
