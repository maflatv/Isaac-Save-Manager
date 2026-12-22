using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace IsaacSaveManager
{
    /// <summary>
    /// Opción avanzada: marcar como conseguidos los logros que solo se obtienen con las Daily Challenges
    /// o jugando en línea, para quien no puede jugarlas. Nada viene marcado por defecto y hay que aceptar
    /// la advertencia. La escritura la hace la ventana principal (copia de seguridad, Steam Cloud, etc.).
    /// </summary>
    sealed class UnlockForm : Form
    {
        public int[] Selected { get; private set; } = new int[0];

        readonly List<Tuple<CheckBox, int>> boxes = new List<Tuple<CheckBox, int>>();
        readonly CheckBox ack = new CheckBox { AutoSize = true, Margin = new Padding(3, 10, 3, 6) };
        readonly Button btnOk = new Button { AutoSize = true, Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), Padding = new Padding(8, 2, 8, 2) };
        const int Width_ = 640;

        public UnlockForm(SaveFile file, string slotLabel, string summary)
        {
            Font = new Font("Segoe UI", 9.5F);
            AutoScaleMode = AutoScaleMode.Dpi;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = MinimizeBox = false;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            AutoSize = true;
            AutoSizeMode = AutoSizeMode.GrowAndShrink;
            Text = I18n.T("unl.title");
            try { Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath); } catch { /* sin icono */ }

            var bold = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            var max = new Size(Width_, 0);
            var root = new TableLayoutPanel { AutoSize = true, ColumnCount = 1, Padding = new Padding(16) };
            root.Controls.Add(new Label { AutoSize = true, Text = I18n.T("unl.slot"), Font = bold });
            root.Controls.Add(new Label { AutoSize = true, Text = slotLabel + "  —  " + summary, MaximumSize = max, Margin = new Padding(3, 2, 3, 10) });
            root.Controls.Add(new Label
            {
                AutoSize = true, Text = "⚠ " + I18n.T("unl.warning"), MaximumSize = max,
                ForeColor = Color.Firebrick, Margin = new Padding(3, 0, 3, 10),
            });

            AddGroup(root, bold, I18n.T("unl.groupDaily"), SaveFile.DailyAchievements, file);
            AddGroup(root, bold, I18n.T("unl.groupOnline"), SaveFile.OnlineAchievements, file);
            if (SaveFile.OnlineAchievements.Any(id => !file.SupportsAchievement(id)))
                root.Controls.Add(new Label { AutoSize = true, Text = I18n.T("unl.onlyPlus"), MaximumSize = max, ForeColor = SystemColors.GrayText, Margin = new Padding(20, 0, 3, 6) });

            ack.Text = I18n.T("unl.ack");
            ack.MaximumSize = max;
            root.Controls.Add(ack);
            root.Controls.Add(new Label { AutoSize = true, Text = I18n.T("unl.hint"), MaximumSize = max, ForeColor = SystemColors.GrayText, Margin = new Padding(3, 4, 3, 10) });

            var cancel = new Button { AutoSize = true, Text = I18n.T("imp.cancel"), DialogResult = DialogResult.Cancel };
            btnOk.Text = I18n.T("unl.ok");
            btnOk.DialogResult = DialogResult.OK;
            var buttons = new FlowLayoutPanel { AutoSize = true, FlowDirection = FlowDirection.RightToLeft, Dock = DockStyle.Fill };
            buttons.Controls.AddRange(new Control[] { cancel, btnOk });
            root.Controls.Add(buttons);
            Controls.Add(root);
            CancelButton = cancel;

            ack.CheckedChanged += (s, e) => UpdateOk();
            UpdateOk();
            FormClosing += (s, e) =>
            {
                if (DialogResult == DialogResult.OK)
                    Selected = boxes.Where(b => b.Item1.Enabled && b.Item1.Checked).Select(b => b.Item2).ToArray();
            };
        }

        void AddGroup(TableLayoutPanel root, Font bold, string title, int[] ids, SaveFile file)
        {
            root.Controls.Add(new Label { AutoSize = true, Text = title, Font = bold, Margin = new Padding(3, 6, 3, 2) });
            foreach (int id in ids)
            {
                var cb = new CheckBox { AutoSize = true, Text = I18n.T("unl.a" + id), Margin = new Padding(20, 1, 3, 1), MaximumSize = new Size(Width_ - 20, 0) };
                if (!file.SupportsAchievement(id)) cb.Enabled = false;
                else if (file.HasAchievement(id)) { cb.Checked = true; cb.Enabled = false; cb.Text += "  " + I18n.T("unl.have"); }
                cb.CheckedChanged += (s, e) => UpdateOk();
                boxes.Add(Tuple.Create(cb, id));
                root.Controls.Add(cb);
            }
        }

        void UpdateOk() => btnOk.Enabled = ack.Checked && boxes.Any(b => b.Item1.Enabled && b.Item1.Checked);
    }
}
