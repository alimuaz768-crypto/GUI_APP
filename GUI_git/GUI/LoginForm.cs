using System;
using System.Drawing;
using System.Windows.Forms;

namespace HotelManagement
{
    public class LoginForm : Form
    {
        private TextBox txtEmail, txtPassword;

        public LoginForm()
        {
            this.Text            = "Customer Login";
            this.Size            = new Size(440, 330);
            this.StartPosition   = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox     = false;
            this.BackColor       = Color.White;

            Panel header = MakeHeader("Customer Login", "🔑", Color.FromArgb(0, 130, 90));
            this.Controls.Add(header);

            int y = 125;
            AddLabel("Email",    y);      txtEmail    = AddTextBox(y + 22, false);
            AddLabel("Password", y + 70); txtPassword = AddTextBox(y + 92, true);

            Button btnLogin = MakeButton("Login", Color.FromArgb(0, 130, 90), 252, 30);
            btnLogin.Click += (s, e) => DoLogin();
            this.Controls.Add(btnLogin);

            Button btnBack = MakeButton("Back", Color.Gray, 252, 245);
            btnBack.Click += (s, e) => this.Close();
            this.Controls.Add(btnBack);
        }

        private void DoLogin()
        {
            string email = txtEmail.Text.Trim();
            string pass  = txtPassword.Text.Trim();

            if (email == "" || pass == "")
            { MessageBox.Show("Please fill in all fields.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }

            Customer c = CustomerDL.login(email, pass);

            if (c != null)
            {
                this.Hide();
                new CustomerDashboard(c).ShowDialog();
                this.Close();
            }
            else
            {
                MessageBox.Show("Wrong email or password. Try again.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private Panel MakeHeader(string title, string icon, Color color)
        {
            Panel p = new Panel { Size = new Size(440, 110), Location = new Point(0, 0), BackColor = color };
            p.Controls.Add(new Label { Text = icon, Font = new Font("Segoe UI", 24), ForeColor = Color.White, Location = new Point(25, 30), AutoSize = true });
            p.Controls.Add(new Label { Text = title, Font = new Font("Segoe UI", 15, FontStyle.Bold), ForeColor = Color.White, Location = new Point(75, 38), AutoSize = true });
            return p;
        }

        private void AddLabel(string text, int y)
        {
            this.Controls.Add(new Label { Text = text, Font = new Font("Segoe UI", 9), Location = new Point(30, y), AutoSize = true });
        }

        private TextBox AddTextBox(int y, bool isPass)
        {
            TextBox t = new TextBox { Size = new Size(370, 28), Location = new Point(30, y), Font = new Font("Segoe UI", 10) };
            if (isPass) t.PasswordChar = '●';
            this.Controls.Add(t);
            return t;
        }

        private Button MakeButton(string text, Color color, int y, int x)
        {
            Button b = new Button { Text = text, Size = new Size(155, 40), Location = new Point(x, y), BackColor = color, ForeColor = Color.White, Font = new Font("Segoe UI", 10, FontStyle.Bold), FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };
            b.FlatAppearance.BorderSize = 0;
            return b;
        }
    }
}
