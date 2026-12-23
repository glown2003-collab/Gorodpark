using System.Drawing;
using System.Windows.Forms;

namespace Gorodpark
{
    public class ReceiptForm : Form
    {
        public ReceiptForm(ParkingSession session)
        {
            Text = "Квитанция";
            Width = 420;
            Height = 320;
            StartPosition = FormStartPosition.CenterParent;

            var table = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                RowCount = 2,
                ColumnCount = 1
            };
            table.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            table.RowStyles.Add(new RowStyle(SizeType.Absolute, 50));

            var label = new Label
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(20),
                Font = new Font("Segoe UI", 12),
                Text =
                    $"Парковочный терминал «Городпарк»\n\n" +
                    $"Госномер: {session.Plate}\n" +
                    $"Длительность: {session.Minutes} мин\n" +
                    $"Сумма: {session.Amount:0.00} ₽\n" +
                    $"Оплачено: {session.PaidAt:dd.MM.yyyy HH:mm}\n\n" +
                    "Спасибо за оплату!"
            };

            var btn = new Button { Text = "Закрыть", Dock = DockStyle.Fill };
            btn.Click += (s, e) => Close();

            table.Controls.Add(label, 0, 0);
            table.Controls.Add(btn, 0, 1);
            Controls.Add(table);
        }
    }
}