using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace Canteen_PosIventory_system.UI
{
    public static class UiTheme
    {
        public static readonly Color Maroon = Color.FromArgb(128, 0, 32);
        public static readonly Color DarkMaroon = Color.FromArgb(92, 0, 23);
        public static readonly Color LightMaroon = Color.FromArgb(246, 235, 239);
        public static readonly Color Border = Color.FromArgb(220, 220, 220);
        public static readonly Color White = Color.White;
        public static readonly Color Black = Color.FromArgb(30, 30, 30);

        private static readonly Color Green = Color.FromArgb(46, 125, 50);
        private static readonly Color Blue = Color.FromArgb(35, 100, 180);
        private static readonly Color Red = Color.FromArgb(190, 45, 45);
        private static readonly Color Gray = Color.FromArgb(105, 105, 105);

        public static void Apply(Control root)
        {
            root.BackColor = White;
            root.ForeColor = Black;
            ApplyControls(root, false);
        }

        public static void ApplyToForm(Control root)
        {
            root.BackColor = White;
            root.ForeColor = Black;
            if (root is Form form)
            {
                form.StartPosition = FormStartPosition.CenterScreen;
                form.Font = new Font(
    "Segoe UI",
    8.5F,
    FontStyle.Regular);
            }
            ApplyControls(root, true);
        }

        private static void ApplyControls(Control parent, bool byAction)
        {
            foreach (Control control in parent.Controls)
            {
                if (!byAction) control.ForeColor = Black;

                if (control is Panel || control is UserControl) control.BackColor = White;

                if (control is Button button)
                {
                    if (byAction) StyleButtonByAction(button);
                    else StyleButton(button);
                }
                else if (control is TextBox textBox)
                {
                    textBox.BackColor = White;
                    textBox.BorderStyle = BorderStyle.FixedSingle;
                }
                else if (control is ComboBox comboBox)
                {
                    comboBox.BackColor = White;
                    comboBox.FlatStyle = FlatStyle.Flat;
                }
                else if (control is DataGridView grid) StyleGrid(grid);
                else if (control is MenuStrip menu) StyleMenu(menu);

                ApplyControls(control, byAction);
            }
        }

        private static void Flat(
    Button button,
    Color back,
    Color fore,
    Color? border = null)
{
    button.UseVisualStyleBackColor = false;
    button.BackColor = back;
    button.ForeColor = fore;
    button.FlatStyle = FlatStyle.Flat;
    button.FlatAppearance.BorderSize =
        border.HasValue ? 1 : 0;

    if (border.HasValue)
    {
        button.FlatAppearance.BorderColor =
            border.Value;
    }

    button.Font = new Font(
        "Segoe UI",
        9F,
        FontStyle.Bold);

    button.Cursor = Cursors.Hand;
}

        public static void StyleButton(Button button) => Flat(button, Maroon, White);
        public static void StyleCreateButton(Button button) => Flat(button, Green, White);
        public static void StyleModifyButton(Button button) => Flat(button, Blue, White);
        public static void StyleDeleteButton(Button button) => Flat(button, Red, White);
        public static void StyleProceedButton(Button button) => Flat(button, Gray, White);
        public static void StyleCategoryButton(Button button) => Flat(button, Maroon, White);
        public static void StyleHeaderButton(Button button) => Flat(button, White, Maroon);
        public static void StyleOutlineButton(Button button) => Flat(button, White, Maroon, Maroon);

        public static void StyleCategoryButton(Button button, bool selected) =>
            Flat(button, selected ? Maroon : White, selected ? White : Maroon, Maroon);

        public static void StyleButtonByAction(Button button)
        {
            string key = (button.Name + " " + button.Text).ToLowerInvariant();
            Func<string[], bool> has = words => words.Any(key.Contains);

            if (has(new[] { "clear", "reset" })) StyleOutlineButton(button);
            else if (has(new[] { "search" })) StyleButton(button);
            else if (has(new[] { "add", "create", "save" })) StyleCreateButton(button);
            else if (has(new[] { "edit", "modify", "update" })) StyleModifyButton(button);
            else if (has(new[] { "delete", "remove", "void", "cancel" })) StyleDeleteButton(button);
            else StyleProceedButton(button);
        }

        public static void StyleProductTile(Button button, bool lowStock, bool outOfStock)
        {
            if (outOfStock)
                Flat(button, Color.FromArgb(235, 235, 235), Color.FromArgb(130, 130, 130), Border);
            else if (lowStock)
                Flat(button, Color.FromArgb(255, 248, 225), Black, Color.FromArgb(230, 160, 0));
            else
                Flat(button, White, Black, Border);

            button.TextAlign = ContentAlignment.MiddleCenter;
            button.FlatAppearance.MouseOverBackColor = LightMaroon;
            if (outOfStock) button.Cursor = Cursors.Default;
        }

        public static void StyleHeader(Control header, Label title)
        {
            header.BackColor = Maroon;
            title.BackColor = Maroon;
            title.ForeColor = White;
            title.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            title.TextAlign = ContentAlignment.MiddleLeft;
            title.Padding = new Padding(16, 0, 0, 0);
        }

        public static void StyleGrid(DataGridView grid)
        {
            grid.BackgroundColor = White;
            grid.BorderStyle = BorderStyle.FixedSingle;
            grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            grid.GridColor = Border;
            grid.RowHeadersVisible = false;
            grid.EnableHeadersVisualStyles = false;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.RowTemplate.Height = 36;
            grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            grid.ColumnHeadersHeight = 40;
            grid.ColumnHeadersDefaultCellStyle.BackColor = Maroon;
            grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = Maroon;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = White;
            grid.ColumnHeadersDefaultCellStyle.Font =
    new Font(
        "Segoe UI",
        9F,
        FontStyle.Bold);
            grid.DefaultCellStyle.BackColor = White;
            grid.DefaultCellStyle.ForeColor = Black;
            grid.DefaultCellStyle.SelectionBackColor = LightMaroon;
            grid.DefaultCellStyle.SelectionForeColor = Black;
            grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(250, 250, 250);
        }

        private static void StyleMenu(MenuStrip menu)
        {
            menu.BackColor = Maroon;
            menu.ForeColor = White;
            menu.Renderer = MenuRenderer;
            foreach (ToolStripItem item in menu.Items) StyleMenuItem(item);
        }

        private static void StyleMenuItem(ToolStripItem item)
        {
            item.BackColor = Maroon;
            item.ForeColor = White;
            if (item is ToolStripMenuItem menuItem && menuItem.HasDropDownItems)
            {
                menuItem.DropDown.Renderer = MenuRenderer;
                menuItem.DropDown.BackColor = Maroon;
                foreach (ToolStripItem child in menuItem.DropDownItems) StyleMenuItem(child);
            }
        }

        private static readonly ToolStripRenderer MenuRenderer =
            new ToolStripProfessionalRenderer(new MaroonColorTable());

        private class MaroonColorTable : ProfessionalColorTable
        {
            public override Color MenuItemSelected => Color.FromArgb(92, 0, 23);
            public override Color MenuItemSelectedGradientBegin => MenuItemSelected;
            public override Color MenuItemSelectedGradientEnd => MenuItemSelected;
            public override Color MenuItemPressedGradientBegin => MenuItemSelected;
            public override Color MenuItemPressedGradientMiddle => MenuItemSelected;
            public override Color MenuItemPressedGradientEnd => MenuItemSelected;
            public override Color MenuItemBorder => MenuItemSelected;
            public override Color MenuBorder => MenuItemSelected;
            public override Color ToolStripDropDownBackground => Color.FromArgb(128, 0, 32);
            public override Color ImageMarginGradientBegin => ToolStripDropDownBackground;
            public override Color ImageMarginGradientMiddle => ToolStripDropDownBackground;
            public override Color ImageMarginGradientEnd => ToolStripDropDownBackground;
        }

        public static IEnumerable<Control> All(Control root) =>
            root.Controls.Cast<Control>().SelectMany(c => new[] { c }.Concat(All(c)));

        public static Button FindButton(Control root, string text) =>
            All(root).OfType<Button>().First(b => b.Text.Trim().StartsWith(text, StringComparison.OrdinalIgnoreCase));

        public static Control FindInput(Control root, string caption)
        {
            var label = All(root).OfType<Label>()
                .First(l => l.Text.Trim().StartsWith(caption, StringComparison.OrdinalIgnoreCase));

            return label.Parent.Controls.Cast<Control>()
                .Where(c => c is TextBoxBase || c is ComboBox || c is DateTimePicker || c is NumericUpDown)
                .OrderBy(c => Math.Abs(c.Top - label.Top) * 10 + Math.Abs(c.Left - label.Right))
                .First();
        }

        public static Control Field(string caption, Control input, int width)
        {
            var field = Flow(FlowDirection.TopDown);
            field.WrapContents = false;
            field.Margin = new Padding(0, 0, 16, 0);
            field.Controls.Add(new Label { Text = caption, AutoSize = true, Margin = new Padding(0, 0, 0, 4) });
            input.Dock = DockStyle.None;
            input.Anchor = AnchorStyles.Left;
            input.Margin = Padding.Empty;
            input.Width = width;
            input.Font = new Font("Segoe UI", 11F);
            field.Controls.Add(input);
            return field;
        }

        public static FlowLayoutPanel Row(params Control[] items) => Row(FlowDirection.LeftToRight, items);

        public static FlowLayoutPanel Row(FlowDirection direction, params Control[] items)
        {
            var row = Flow(direction);
            row.Dock = DockStyle.Fill;
            row.Padding = new Padding(16, 8, 16, 8);
            foreach (var item in items)
            {
                if (item is Button button)
                {
                    StyleButtonByAction(button);
                    button.Dock = DockStyle.None;
                    button.AutoSize = false;
                    button.Size = new Size(Math.Max(110, TextRenderer.MeasureText(button.Text, button.Font).Width + 32), 36);
                    button.Margin = new Padding(0, 0, 8, 0);
                }
                item.Anchor = AnchorStyles.Left | AnchorStyles.Bottom;
                row.Controls.Add(item);
            }
            return row;
        }

        private static FlowLayoutPanel Flow(FlowDirection direction) => new FlowLayoutPanel
        {
            FlowDirection = direction,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            Margin = Padding.Empty
        };

        public static void BuildPage(UserControl host, string title, Control[] toolbars, DataGridView grid, Control footer = null)
        {
            var oldControls = host.Controls.Cast<Control>().ToArray();
            host.SuspendLayout();
            host.Dock = DockStyle.Fill;
            host.BackColor = White;
            host.ForeColor = Black;
            host.Font = new Font("Segoe UI", 10F);

            var page = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1 };
            page.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));

            Action<Control, RowStyle> add = (control, style) =>
            {
                page.RowStyles.Add(style);
                page.Controls.Add(control, 0, page.RowCount++);
            };
            page.RowCount = 0;

            var header = new Label { Text = title, Dock = DockStyle.Fill, Margin = Padding.Empty };
            StyleHeader(header, header);
            add(header, new RowStyle(SizeType.Absolute, 64F));

            foreach (var toolbar in toolbars) add(toolbar, new RowStyle(SizeType.AutoSize));

            StyleGrid(grid);
            grid.Dock = DockStyle.Fill;
            grid.Margin = new Padding(16, 8, 16, 16);
            add(grid, new RowStyle(SizeType.Percent, 100F));

            if (footer != null) add(footer, new RowStyle(SizeType.AutoSize));

            host.Controls.Add(page);
            foreach (var old in oldControls) host.Controls.Remove(old);
            host.ResumeLayout(true);
        }
    }
}