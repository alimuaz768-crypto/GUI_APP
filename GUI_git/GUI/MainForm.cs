using System;
using System.Drawing;
using System.Windows.Forms;

namespace HotelManagement
{
    public class MainForm : Form
    {
        public MainForm()
        {
            // ── Window setup ──────────────────────────────────────────────
            this.Text            = "Hotel Management System";
            this.Size            = new Size(500, 450);
            this.StartPosition   = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox     = false;
            this.BackColor       = Color.FromArgb(245, 247, 250);

            // ── Blue header panel ─────────────────────────────────────────
            Panel header = new Panel();
            header.Size      = new Size(500, 130);
            header.Location  = new Point(0, 0);
            header.BackColor = Color.FromArgb(25, 70, 140);
            this.Controls.Add(header);

            Label lblIcon = new Label();
            lblIcon.Text      = "🏨";
            lblIcon.Font      = new Font("Segoe UI", 28);
            lblIcon.Location  = new Point(30, 20);
            lblIcon.AutoSize  = true;
            header.Controls.Add(lblIcon);

            Label lblTitle = new Label();
            lblTitle.Text      = "Hotel Management System";
            lblTitle.Font      = new Font("Segoe UI", 16, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location  = new Point(90, 25);
            lblTitle.AutoSize  = true;
            header.Controls.Add(lblTitle);

            Label lblSub = new Label();
            lblSub.Text      = "Select an option to continue";
            lblSub.Font      = new Font("Segoe UI", 10);
            lblSub.ForeColor = Color.FromArgb(180, 210, 255);
            lblSub.Location  = new Point(92, 65);
            lblSub.AutoSize  = true;
            header.Controls.Add(lblSub);

            // ── 3 big buttons ─────────────────────────────────────────────
            AddMainButton("👤  Customer Signup",
                          "Create a new customer account",
                          Color.FromArgb(25, 70, 140), 155, (s, e) => new SignupForm().ShowDialog());

            AddMainButton("🔑  Customer Login",
                          "Login with your existing account",
                          Color.FromArgb(0, 130, 90),  235, (s, e) => new LoginForm().ShowDialog());

            AddMainButton("🛡  Admin Login",
                          "Login as hotel administrator",
                          Color.FromArgb(160, 50, 30), 315, (s, e) => new AdminLoginForm().ShowDialog());
        }

        private void AddMainButton(string title, string subtitle, Color color, int y,
                                   EventHandler onClick)
        {
            Panel card = new Panel();
            card.Size      = new Size(430, 65);
            card.Location  = new Point(35, y);
            card.BackColor = color;
            card.Cursor    = Cursors.Hand;
            card.Click    += onClick;
            this.Controls.Add(card);

            Label lblT = new Label();
            lblT.Text      = title;
            lblT.Font      = new Font("Segoe UI", 12, FontStyle.Bold);
            lblT.ForeColor = Color.White;
            lblT.Location  = new Point(20, 10);
            lblT.AutoSize  = true;
            lblT.Click    += onClick;
            lblT.Cursor    = Cursors.Hand;
            card.Controls.Add(lblT);

            Label lblS = new Label();
            lblS.Text      = subtitle;
            lblS.Font      = new Font("Segoe UI", 8);
            lblS.ForeColor = Color.FromArgb(210, 230, 255);
            lblS.Location  = new Point(22, 35);
            lblS.AutoSize  = true;
            lblS.Click    += onClick;
            lblS.Cursor    = Cursors.Hand;
            card.Controls.Add(lblS);

            // Arrow
            Label arrow = new Label();
            arrow.Text      = "›";
            arrow.Font      = new Font("Segoe UI", 22, FontStyle.Bold);
            arrow.ForeColor = Color.White;
            arrow.Location  = new Point(395, 10);
            arrow.AutoSize  = true;
            arrow.Click    += onClick;
            arrow.Cursor    = Cursors.Hand;
            card.Controls.Add(arrow);
        }
    }
}
