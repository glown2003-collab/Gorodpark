using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace Gorodpark
{
    public class MainForm : Form
    {
        private readonly ParkingController controller = new ParkingController();
        private readonly CountdownAnimator animator = new CountdownAnimator();
        private readonly RulesViewer rulesViewer = new RulesViewer();
        private readonly AudioNotifier audio = new AudioNotifier();

        private TextBox tbPlate = null!;
        private ComboBox cbMinutes = null!;
        private CheckBox chkDiscount = null!;
        private ListBox lbSessions = null!;
        private Label lblTotal = null!;
        private Label lblStatus = null!;
        private Label lblCountdown = null!;
        private Button btnPay = null!;
        private Button btnRemove = null!;
        private Button btnHelp = null!;
        private PictureBox picCountdown = null!;
        private RichTextBox rtfRules = null!;

        public MainForm()
        {
            Text = "Парковочный терминал «Городпарк»";
            Width = 1000;
            Height = 700;
            StartPosition = FormStartPosition.CenterScreen;
            KeyPreview = true;
            Font = new Font("Segoe UI", 10);

            BuildUi();
            WireEvents();
            EnsureData();
            RefreshSessions();

            animator.Tick += OnCountdownTick;
            animator.Finished += OnCountdownFinished;
        }

        private void BuildUi()
        {
            var top = new Panel { Dock = DockStyle.Top, Height = 150, Padding = new Padding(12) };
            Controls.Add(top);

            var lblPlate = new Label { Text = "Госномер:", Left = 12, Top = 18, Width = 90 };
            tbPlate = new TextBox
            {
                Left = 105,
                Top = 14,
                Width = 180,
                CharacterCasing = CharacterCasing.Upper,
                MaxLength = 10
            };

            var lblMin = new Label { Text = "Длительность:", Left = 300, Top = 18, Width = 100 };
            cbMinutes = new ComboBox
            {
                Left = 405,
                Top = 14,
                Width = 120,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cbMinutes.Items.AddRange(new object[] { 30, 60, 120, 180, 240 });
            cbMinutes.SelectedIndex = 1;

            chkDiscount = new CheckBox { Text = "Льготный тариф", Left = 540, Top = 14, Width = 160 };

            btnPay = new Button { Text = "Оплатить (Enter)", Left = 12, Top = 65, Width = 180, Height = 60 };
            btnRemove = new Button { Text = "Удалить (Delete)", Left = 202, Top = 65, Width = 180, Height = 60 };
            btnHelp = new Button { Text = "Правила (F1)", Left = 392, Top = 65, Width = 180, Height = 60 };

            lblTotal = new Label
            {
                Left = 590,
                Top = 68,
                Width = 260,
                Height = 30,
                Text = "Сумма: 0,00 ₽",
                Font = new Font("Segoe UI", 12, FontStyle.Bold)
            };
            lblStatus = new Label { Left = 590, Top = 102, Width = 380, Height = 30, Text = "Готово" };

            top.Controls.AddRange(new Control[]
            {
                lblPlate, tbPlate, lblMin, cbMinutes, chkDiscount,
                btnPay, btnRemove, btnHelp, lblTotal, lblStatus
            });

            var split = new SplitContainer
            {
                Dock = DockStyle.Fill,
                SplitterDistance = 420,
                Orientation = Orientation.Vertical
            };
            Controls.Add(split);
            split.BringToFront();

            lbSessions = new ListBox { Dock = DockStyle.Fill, Font = new Font("Consolas", 11) };
            split.Panel1.Controls.Add(lbSessions);

            lblCountdown = new Label
            {
                Dock = DockStyle.Top,
                Height = 55,
                Text = "00:00",
                Font = new Font("Segoe UI", 24, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter
            };
            picCountdown = new PictureBox
            {
                Dock = DockStyle.Top,
                Height = 120,
                BackColor = Color.LightSteelBlue,
                SizeMode = PictureBoxSizeMode.CenterImage
            };
            rtfRules = new RichTextBox
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                Font = new Font("Segoe UI", 11)
            };

            split.Panel2.Controls.Add(rtfRules);
            split.Panel2.Controls.Add(picCountdown);
            split.Panel2.Controls.Add(lblCountdown);
        }

        private void WireEvents()
        {
            btnPay.Click += btnPay_Click;
            btnRemove.Click += btnRemove_Click;
            btnHelp.Click += btnHelp_Click;
            tbPlate.KeyPress += tbPlate_KeyPress;
            cbMinutes.SelectedIndexChanged += (s, e) => UpdateTotal();
            chkDiscount.CheckedChanged += (s, e) => UpdateTotal();
            KeyDown += MainForm_KeyDown;
        }

        private void EnsureData()
        {
            var helpDir = Path.Combine(Application.StartupPath, "help");
            var mediaDir = Path.Combine(Application.StartupPath, "media");
            Directory.CreateDirectory(helpDir);
            Directory.CreateDirectory(mediaDir);

            var rules = Path.Combine(helpDir, "parking_rules.txt");
            if (!File.Exists(rules))
            {
                File.WriteAllText(rules,
                    "Правила парковки «Городпарк»:\n" +
                    "1. Оплата действует на указанное время.\n" +
                    "2. Контролёр проверяет оплату по госномеру.\n" +
                    "3. Льготный тариф — 50% стоимости.");
            }

            var tariffs = Path.Combine(helpDir, "tariffs.txt");
            if (!File.Exists(tariffs))
            {
                File.WriteAllText(tariffs,
                    "Тарифы «Городпарк»:\n" +
                    "Базовый тариф: 100 руб/час.\n" +
                    "Льготный тариф: 50%.\n" +
                    "Минимальная оплата: 30 минут.");
            }
        }

        private int GetSelectedMinutes()
        {
            return cbMinutes.SelectedItem is int m ? m : 60;
        }

        private void UpdateTotal()
        {
            lblTotal.Text = $"Сумма: {controller.Calculate(GetSelectedMinutes(), chkDiscount.Checked):0.00} ₽";
        }

        private void RefreshSessions()
        {
            lbSessions.Items.Clear();
            foreach (var s in controller.Sessions)
                lbSessions.Items.Add(s);
            UpdateTotal();
        }

        private void btnPay_Click(object? sender, EventArgs e)
        {
            var plate = tbPlate.Text.Trim().ToUpperInvariant();

            if (string.IsNullOrWhiteSpace(plate))
            {
                audio.PlayError();
                lblStatus.Text = "Введите номер автомобиля";
                return;
            }

            if (!controller.IsValidPlate(plate))
            {
                audio.PlayError();
                lblStatus.Text = "Некорректный госномер";
                return;
            }

            try
            {
                var session = controller.PayParking(plate, GetSelectedMinutes(), chkDiscount.Checked);
                audio.PlayPaid();
                animator.StartCountdown(session.Minutes * 60);
                RefreshSessions();
                lblStatus.Text = $"Оплачено: {session.Plate}, {session.Amount:0.00} ₽";

                using (var rf = new ReceiptForm(session))
                    rf.ShowDialog(this);
            }
            catch (Exception ex)
            {
                audio.PlayError();
                lblStatus.Text = ex.Message;
            }
        }

        private void btnRemove_Click(object? sender, EventArgs e)
        {
            if (lbSessions.SelectedItem is ParkingSession session)
            {
                controller.RemoveSession(session);
                RefreshSessions();
                lblStatus.Text = "Запись удалена";
            }
            else
            {
                lblStatus.Text = "Выберите запись";
            }
        }

        private void btnHelp_Click(object? sender, EventArgs e)
        {
            rtfRules.Text = rulesViewer.Load("parking_rules.txt");
            rtfRules.Visible = true;
            lblStatus.Text = "Правила парковки";
        }

        private void tbPlate_KeyPress(object? sender, KeyPressEventArgs e)
        {
            if (!char.IsLetterOrDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
                e.Handled = true;
            else
                e.KeyChar = char.ToUpperInvariant(e.KeyChar);
        }

        private void MainForm_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnPay.PerformClick();
                e.SuppressKeyPress = true;
            }
            else if (e.KeyCode == Keys.Delete)
            {
                btnRemove.PerformClick();
                e.SuppressKeyPress = true;
            }
            else if (e.KeyCode == Keys.F1)
            {
                btnHelp.PerformClick();
                e.SuppressKeyPress = true;
            }
            else if (e.KeyCode == Keys.Escape)
            {
                rtfRules.Visible = false;
                lblStatus.Text = "Справка закрыта";
                e.SuppressKeyPress = true;
            }
        }

        private void OnCountdownTick(int seconds)
        {
            var m = seconds / 60;
            var s = seconds % 60;
            lblCountdown.Text = $"{m:00}:{s:00}";
            picCountdown.BackColor = (seconds % 2 == 0) ? Color.LightGreen : Color.LightCoral;
        }

        private void OnCountdownFinished()
        {
            lblCountdown.Text = "00:00";
            lblStatus.Text = "Оплаченное время истекло";
        }
    }
}