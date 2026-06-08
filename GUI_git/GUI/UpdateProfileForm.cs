using System;
using System.Drawing;
using System.Windows.Forms;

namespace HotelManagement
{
    public class UpdateProfileForm : Form
    {
        private Customer customer;
        private TextBox txtName, txtPassword;

        public UpdateProfileForm(Customer c)
        {
            this.customer        = c;
            this.Text            = "Update Profile";
            this.Size            = new Size(420, 310);
            this.StartPosition   = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox     = false;
            this.BackColor       = Color.White;

            // Header
            Panel header = new Panel { Size = new Size(420, 80), Location = new Point(0, 0), BackColor = Color.FromArgb(25, 70, 140) };
            header.Controls.Add(new Label { Text = "✏️  Update Profile", Font = new Font("Segoe UI", 13, FontStyle.Bold), ForeColor = Color.White, Location = new Point(20, 25), AutoSize = true });
            this.Controls.Add(header);

            // Fields
            AddLabel("New Name", 98);
            txtName = AddTextBox(120, false);
            txtName.Text = customer.getName();

            AddLabel("New Password", 158);
            txtPassword = AddTextBox(180, true);

            // Buttons
            Button btnSave = new Button { Text = "Save Changes", Size = new Size(160, 42), Location = new Point(30, 235), BackColor = Color.FromArgb(25, 70, 140), ForeColor = Color.White, Font = new Font("Segoe UI", 10, FontStyle.Bold), FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.Click += BtnSave_Click;
            this.Controls.Add(btnSave);

            Button btnCancel = new Button { Text = "Cancel", Size = new Size(110, 42), Location = new Point(210, 235), BackColor = Color.Gray, ForeColor = Color.White, Font = new Font("Segoe UI", 10), FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.Click += (s, e) => { this.DialogResult = DialogResult.Cancel; this.Close(); };
            this.Controls.Add(btnCancel);
        }

        private void AddLabel(string text, int y)
        {
            this.Controls.Add(new Label { Text = text, Font = new Font("Segoe UI", 9), Location = new Point(30, y), AutoSize = true });
        }

        private TextBox AddTextBox(int y, bool isPass)
        {
            TextBox t = new TextBox { Size = new Size(350, 28), Location = new Point(30, y), Font = new Font("Segoe UI", 10) };
            if (isPass) t.PasswordChar = '●';
            this.Controls.Add(t);
            return t;
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            string name = txtName.Text.Trim();
            string pass = txtPassword.Text.Trim();

            if (name == "" || pass == "")
            { MessageBox.Show("Please fill in all fields.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }

            if (CustomerDL.updateCustomerProfile(customer.getCustomerID(), name, pass))
            {
                customer.setName(name);
                customer.setPassword(pass);
                MessageBox.Show("Profile updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
                MessageBox.Show("Update failed. Please try again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
