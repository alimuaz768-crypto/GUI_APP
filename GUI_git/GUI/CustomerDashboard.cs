using System;
using System.Drawing;
using System.Windows.Forms;

namespace HotelManagement
{
    public class CustomerDashboard : Form
    {
        private Customer customer;

        // Detail labels
        private Label lblID, lblName, lblEmail, lblRoom, lblPayment, lblDiscount;

        public CustomerDashboard(Customer c)
        {
            this.customer = c;

            this.Text = "Customer Dashboard";
            this.Size = new Size(500, 560);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.BackColor = Color.FromArgb(245, 247, 250);

            BuildHeader();
            BuildDetailsCard();
            BuildActionButtons();
            RefreshDetails();
        }

        // ── Header ────────────────────────────────────────────────────────
        private void BuildHeader()
        {
            Panel header = new Panel { Size = new Size(500, 80), Location = new Point(0, 0), BackColor = Color.FromArgb(0, 130, 90) };
            this.Controls.Add(header);

            Label lbl = new Label { Text = "🏠  Customer Dashboard", Font = new Font("Segoe UI", 14, FontStyle.Bold), ForeColor = Color.White, Location = new Point(20, 25), AutoSize = true };
            header.Controls.Add(lbl);

            Button btnLogout = new Button { Text = "Logout", Size = new Size(80, 30), Location = new Point(400, 25), BackColor = Color.FromArgb(0, 90, 60), ForeColor = Color.White, Font = new Font("Segoe UI", 9), FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.Click += (s, e) => this.Close();
            header.Controls.Add(btnLogout);
        }

        // ── Details Card ──────────────────────────────────────────────────
        private void BuildDetailsCard()
        {
            Panel card = new Panel { Size = new Size(450, 185), Location = new Point(25, 100), BackColor = Color.White };
            card.Paint += (s, e) => e.Graphics.DrawRectangle(new Pen(Color.FromArgb(220, 220, 220)), 0, 0, card.Width - 1, card.Height - 1);
            this.Controls.Add(card);

            Label title = new Label { Text = "Your Account Details", Font = new Font("Segoe UI", 10, FontStyle.Bold), ForeColor = Color.FromArgb(25, 70, 140), Location = new Point(15, 12), AutoSize = true };
            card.Controls.Add(title);

            // Divider
            Panel div = new Panel { Size = new Size(420, 1), Location = new Point(15, 33), BackColor = Color.FromArgb(230, 230, 230) };
            card.Controls.Add(div);

            lblID = AddDetailRow(card, 45);
            lblName = AddDetailRow(card, 72);
            lblEmail = AddDetailRow(card, 99);
            lblRoom = AddDetailRow(card, 126);
            lblPayment = AddDetailRow(card, 153);

            // Discount label (sits outside card)
            lblDiscount = new Label { Font = new Font("Segoe UI", 9, FontStyle.Bold), ForeColor = Color.DarkOrange, Location = new Point(25, 295), AutoSize = true };
            this.Controls.Add(lblDiscount);
        }

        private Label AddDetailRow(Panel card, int y)
        {
            Label l = new Label { Font = new Font("Segoe UI", 9), ForeColor = Color.FromArgb(50, 50, 50), Location = new Point(15, y), AutoSize = true };
            card.Controls.Add(l);
            return l;
        }

        // ── Action Buttons ────────────────────────────────────────────────
        private void BuildActionButtons()
        {
            int y = 310;
            AddActionBtn("✏️   Update Profile", y, Color.FromArgb(25, 70, 140), BtnUpdate_Click);
            AddActionBtn("💳   Pay for Room", y + 60, Color.FromArgb(0, 130, 90), BtnPay_Click);
            AddActionBtn("🚪   Checkout", y + 120, Color.FromArgb(160, 80, 0), BtnCheckout_Click);
        }

        private void AddActionBtn(string text, int y, Color color, EventHandler click)
        {
            Button btn = new Button { Text = text, Size = new Size(450, 48), Location = new Point(25, y), BackColor = color, ForeColor = Color.White, Font = new Font("Segoe UI", 11, FontStyle.Bold), FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand, TextAlign = ContentAlignment.MiddleLeft, Padding = new Padding(15, 0, 0, 0) };
            btn.FlatAppearance.BorderSize = 0;
            btn.Click += click;
            this.Controls.Add(btn);
        }

        // ── Refresh ───────────────────────────────────────────────────────
        private void RefreshDetails()
        {
            lblID.Text = "🆔  Customer ID  :  " + customer.getCustomerID();
            lblName.Text = "👤  Name         :  " + customer.getName();
            lblEmail.Text = "📧  Email        :  " + customer.getEmail();
            lblRoom.Text = "🛏️  Room         :  " + (customer.getRoomNumber() == 0 ? "Not assigned yet" : customer.getRoomNumber().ToString());
            lblPayment.Text = "💰  Payment      :  " + customer.getPaymentStatus().ToUpper();

            bool disc = CustomerDL.getDiscountStatus();
            lblDiscount.Text = disc ? "⭐  Monday Discount is ACTIVE — 20% OFF!" : "";
        }

        // ── Button Events ─────────────────────────────────────────────────
        private void BtnUpdate_Click(object sender, EventArgs e)
        {
            using (var f = new UpdateProfileForm(customer))
            {
                if (f.ShowDialog() == DialogResult.OK)
                    RefreshDetails();
            }
        }

        private void BtnPay_Click(object sender, EventArgs e)
        {
            if (CustomerDL.requestPayment(customer.getCustomerID()))
            {
                customer.setPaymentStatus("pending");
                MessageBox.Show("Payment request submitted!\nWaiting for admin approval.", "Payment Sent", MessageBoxButtons.OK, MessageBoxIcon.Information);
                RefreshDetails();
            }
            else
                MessageBox.Show("Payment is already pending or has been completed.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void InitializeComponent()
        {

        }

        private void BtnCheckout_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to checkout?", "Confirm Checkout", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                if (CustomerDL.checkout(customer.getCustomerID()))
                {
                    MessageBox.Show("You have checked out successfully. Goodbye!", "Checkout", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Close();
                }
                else
                    MessageBox.Show("Checkout failed. Please try again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
