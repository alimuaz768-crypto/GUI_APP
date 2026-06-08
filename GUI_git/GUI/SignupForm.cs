using System;
using System.Drawing;
using System.Windows.Forms;

namespace HotelManagement
{
    public class SignupForm : Form
    {
        private TextBox txtName, txtEmail, txtPassword;

        public SignupForm()
        {
            this.Text            = "Customer Signup";
            this.Size            = new Size(440, 400);
            this.StartPosition   = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox     = false;
            this.BackColor       = Color.White;

            // Header
            Panel header = MakeHeader("Customer Signup", "👤", Color.FromArgb(25, 70, 140));
            this.Controls.Add(header);

            // Fields
            int y = 125;
            AddLabel("Full Name",  y);       txtName     = AddTextBox(y + 22, false);
            AddLabel("Email",      y + 70);  txtEmail    = AddTextBox(y + 92, false);
            AddLabel("Password",   y + 140); txtPassword = AddTextBox(y + 162, true);

            // Buttons
            Button btnSignup = MakeButton("Sign Up", Color.FromArgb(25, 70, 140), 320, 35);
            btnSignup.Click += (s, e) => DoSignup();
            this.Controls.Add(btnSignup);

            Button btnBack = MakeButton("Back", Color.Gray, 320, 240);
            btnBack.Click += (s, e) => this.Close();
            this.Controls.Add(btnBack);
        }

        private void DoSignup()
        {
            string name  = txtName.Text.Trim();
            string email = txtEmail.Text.Trim();
            string pass  = txtPassword.Text.Trim();

            if (name == "" || email == "" || pass == "")
            { Show("Please fill in all fields.", false); return; }

            Customer c = new Customer(name, email, pass);

            if (CustomerDL.signup(c))
            { Show("Signup successful! You can now login.", true); this.Close(); }
            else
            { Show("This email is already registered!", false); }
        }

        // ── Helpers ───────────────────────────────────────────────────────
        private Panel MakeHeader(string title, string icon, Color color)
        {
            Panel p = new Panel { Size = new Size(440, 110), Location = new Point(0, 0), BackColor = color };
            p.Controls.Add(new Label { Text = icon, Font = new Font("Segoe UI", 24), ForeColor = Color.White, Location = new Point(25, 30), AutoSize = true });
            p.Controls.Add(new Label { Text = title, Font = new Font("Segoe UI", 15, FontStyle.Bold), ForeColor = Color.White, Location = new Point(75, 38), AutoSize = true });
            return p;
        }

        private void AddLabel(string text, int y)
        {
            Label l = new Label { Text = text, Font = new Font("Segoe UI", 9), Location = new Point(30, y), AutoSize = true };
            this.Controls.Add(l);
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

        private void Show(string msg, bool success)
        {
            MessageBox.Show(msg, success ? "Success" : "Error",
                MessageBoxButtons.OK,
                success ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
        }
    }
}
