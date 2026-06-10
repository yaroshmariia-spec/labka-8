namespace labka_8;

public partial class Form1 : Form
{
    private Button btnRunaway;
    private System.Windows.Forms.Timer timer;
    private double velocityX, velocityY;
    private const double Acceleration = 0.6;
    private const double Friction = 0.92;
    private const double TriggerDistance = 150;
    private const double MaxSpeed = 18;

    public Form1()
    {
        Text = "Лаб. раб. №8. Варіант 8. Кнопка-утікачка";
        Size = new Size(800, 600);
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Color.LightSteelBlue;
        Font = new Font("Segoe UI", 10);

        btnRunaway = new Button
        {
            Text = "Спіймай мене!",
            Size = new Size(140, 50),
            Location = new Point(330, 250),
            Font = new Font("Segoe UI", 11, FontStyle.Bold),
            BackColor = Color.IndianRed,
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
        };
        btnRunaway.FlatAppearance.BorderSize = 0;
        btnRunaway.Click += (s, e) =>
            MessageBox.Show("Ти спіймав мене! Молодець!", "Перемога!",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

        Controls.Add(btnRunaway);

        timer = new System.Windows.Forms.Timer { Interval = 16 };
        timer.Tick += Timer_Tick;
        timer.Start();
    }

    private void Timer_Tick(object? sender, EventArgs e)
    {
        Point cursorPos = PointToClient(Cursor.Position);
        Point btnCenter = new(
            btnRunaway.Left + btnRunaway.Width / 2,
            btnRunaway.Top + btnRunaway.Height / 2
        );

        double dx = cursorPos.X - btnCenter.X;
        double dy = cursorPos.Y - btnCenter.Y;
        double distance = Math.Sqrt(dx * dx + dy * dy);

        if (distance < TriggerDistance && distance > 1)
        {
            double dirX = -dx / distance;
            double dirY = -dy / distance;
            double force = (TriggerDistance - distance) / TriggerDistance * Acceleration;

            velocityX += dirX * force;
            velocityY += dirY * force;

            double speed = Math.Sqrt(velocityX * velocityX + velocityY * velocityY);
            if (speed > MaxSpeed)
            {
                velocityX = velocityX / speed * MaxSpeed;
                velocityY = velocityY / speed * MaxSpeed;
            }
        }
        else
        {
            velocityX *= Friction;
            velocityY *= Friction;
        }

        int newX = btnRunaway.Left + (int)velocityX;
        int newY = btnRunaway.Top + (int)velocityY;
        newX = Math.Max(0, Math.Min(ClientSize.Width - btnRunaway.Width, newX));
        newY = Math.Max(0, Math.Min(ClientSize.Height - btnRunaway.Height, newY));
        btnRunaway.Location = new Point(newX, newY);

        if (Math.Abs(velocityX) < 0.1 && Math.Abs(velocityY) < 0.1)
        {
            velocityX = 0;
            velocityY = 0;
        }
    }
}
