using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace HotelManagement
{
    public class AdminDashboard : Form
    {
        // Tab pages
        private TabControl tabs;
        private TabPage tabCustomers, tabAssign, tabPayments, tabBookings;

        // Customers tab
        private DataGridView dgvCustomers;
        private TextBox txtDeleteID;

        // Assign Room tab
        private DataGridView dgvUnassigned;
        private DataGridView dgvRooms;
        private TextBox txtAssignCustID, txtAssignRoomID;

        // Payments tab
        private DataGridView dgvPayments;
        private TextBox txtApproveID;
        private Label lblDiscountStatus;

        // Bookings tab
        private DataGridView dgvBookings;

        public AdminDashboard()
        {
            this.Text            = "Admin Dashboard";
            this.Size            = new Size(780, 620);
            this.StartPosition   = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox     = false;
            this.BackColor       = Color.FromArgb(245, 247, 250);

            BuildHeader();
            BuildTabs();
            LoadAll();
        }

        // ── Header ────────────────────────────────────────────────────────
        private void BuildHeader()
        {
            Panel header = new Panel { Size = new Size(780, 70), Location = new Point(0, 0), BackColor = Color.FromArgb(160, 50, 30) };
            this.Controls.Add(header);

            header.Controls.Add(new Label { Text = "🛡  Admin Panel — Hotel Management System", Font = new Font("Segoe UI", 13, FontStyle.Bold), ForeColor = Color.White, Location = new Point(20, 22), AutoSize = true });

            Button btnLogout = new Button { Text = "Logout", Size = new Size(80, 32), Location = new Point(678, 18), BackColor = Color.FromArgb(110, 30, 20), ForeColor = Color.White, Font = new Font("Segoe UI", 9), FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.Click += (s, e) => this.Close();
            header.Controls.Add(btnLogout);
        }

        // ── Tabs ──────────────────────────────────────────────────────────
        private void BuildTabs()
        {
            tabs = new TabControl { Size = new Size(750, 520), Location = new Point(15, 80), Font = new Font("Segoe UI", 10) };
            this.Controls.Add(tabs);

            tabCustomers = new TabPage("👥  Customers");
            tabAssign    = new TabPage("🛏  Assign Room");
            tabPayments  = new TabPage("💳  Payments");
            tabBookings  = new TabPage("📋  Bookings");

            tabs.TabPages.AddRange(new TabPage[] { tabCustomers, tabAssign, tabPayments, tabBookings });

            BuildCustomersTab();
            BuildAssignTab();
            BuildPaymentsTab();
            BuildBookingsTab();
        }

        // ═══════════════════════════════════════════════════════════════════
        // TAB 1 — Customers
        // ═══════════════════════════════════════════════════════════════════
        private void BuildCustomersTab()
        {
            tabCustomers.BackColor = Color.White;

            dgvCustomers = MakeGrid(tabCustomers, 10, 10, 720, 360);

            // Refresh button
            MakeTabBtn(tabCustomers, "🔄 Refresh", Color.SteelBlue, 380, 10)
                .Click += (s, e) => LoadCustomers();

            // Delete row
            tabCustomers.Controls.Add(new Label { Text = "Customer ID to delete:", Font = new Font("Segoe UI", 9), Location = new Point(10, 390), AutoSize = true });

            txtDeleteID = new TextBox { Size = new Size(80, 28), Location = new Point(195, 387), Font = new Font("Segoe UI", 10) };
            tabCustomers.Controls.Add(txtDeleteID);

            MakeTabBtn(tabCustomers, "🗑 Delete Customer", Color.FromArgb(180, 40, 40), 380, 290)
                .Click += (s, e) => DeleteCustomer();
        }

        private void LoadCustomers()
        {
            List<Customer> list = CustomerDL.getAllCustomers();
            dgvCustomers.Rows.Clear();
            dgvCustomers.Columns.Clear();
            foreach (string col in new[] { "ID", "Name", "Email", "Room", "Payment Status" })
                dgvCustomers.Columns.Add(col, col);
            dgvCustomers.Columns[0].Width = 60;

            foreach (Customer c in list)
                dgvCustomers.Rows.Add(
                    c.getCustomerID(), c.getName(), c.getEmail(),
                    c.getRoomNumber() == 0 ? "Not assigned" : c.getRoomNumber().ToString(),
                    c.getPaymentStatus().ToUpper());
        }

        private void DeleteCustomer()
        {
            if (!int.TryParse(txtDeleteID.Text.Trim(), out int id))
            { MessageBox.Show("Enter a valid numeric ID.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }

            if (MessageBox.Show("Delete customer with ID " + id + "?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                if (CustomerDL.deleteCustomer(id))
                { MessageBox.Show("Customer deleted.", "Done", MessageBoxButtons.OK, MessageBoxIcon.Information); txtDeleteID.Clear(); LoadCustomers(); }
                else
                    MessageBox.Show("No customer found with that ID.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ═══════════════════════════════════════════════════════════════════
        // TAB 2 — Assign Room
        // ═══════════════════════════════════════════════════════════════════
        private void BuildAssignTab()
        {
            tabAssign.BackColor = Color.White;

            tabAssign.Controls.Add(new Label { Text = "Customers Without a Room:", Font = new Font("Segoe UI", 9, FontStyle.Bold), Location = new Point(10, 10), AutoSize = true });
            dgvUnassigned = MakeGrid(tabAssign, 10, 30, 350, 200);

            tabAssign.Controls.Add(new Label { Text = "Available Rooms:", Font = new Font("Segoe UI", 9, FontStyle.Bold), Location = new Point(375, 10), AutoSize = true });
            dgvRooms = MakeGrid(tabAssign, 375, 30, 360, 200);

            MakeTabBtn(tabAssign, "🔄 Refresh", Color.SteelBlue, 330, 10)
    .Click += (s, e) => { LoadUnassigned(); LoadAvailableRooms(); };

            // Inputs
            tabAssign.Controls.Add(new Label { Text = "Customer ID:", Font = new Font("Segoe UI", 9), Location = new Point(10, 248), AutoSize = true });
            txtAssignCustID = new TextBox { Size = new Size(100, 28), Location = new Point(110, 245), Font = new Font("Segoe UI", 10) };
            tabAssign.Controls.Add(txtAssignCustID);

            tabAssign.Controls.Add(new Label { Text = "Room ID:", Font = new Font("Segoe UI", 9), Location = new Point(230, 248), AutoSize = true });
            txtAssignRoomID = new TextBox { Size = new Size(100, 28), Location = new Point(300, 245), Font = new Font("Segoe UI", 10) };
            tabAssign.Controls.Add(txtAssignRoomID);

            MakeTabBtn(tabAssign, "✅ Assign Room", Color.FromArgb(0, 130, 90), 330, 190)
    .Click += (s, e) => AssignRoom();
        }

        private void LoadUnassigned()
        {
            List<Customer> list = CustomerDL.getCustomersWithoutBooking();
            dgvUnassigned.Rows.Clear();
            dgvUnassigned.Columns.Clear();
            dgvUnassigned.Columns.Add("ID",   "ID");
            dgvUnassigned.Columns.Add("Name", "Name");
            dgvUnassigned.Columns[0].Width = 50;
            foreach (Customer c in list)
                dgvUnassigned.Rows.Add(c.getCustomerID(), c.getName());
        }

        private void LoadAvailableRooms()
        {
            List<Room> rooms = RoomDL.getAvailableRooms();
            dgvRooms.Rows.Clear();
            dgvRooms.Columns.Clear();
            dgvRooms.Columns.Add("RoomID",   "Room ID");
            dgvRooms.Columns.Add("RoomNum",  "Room No.");
            dgvRooms.Columns.Add("RoomType", "Type");
            dgvRooms.Columns[0].Width = 65;
            dgvRooms.Columns[1].Width = 75;
            foreach (Room r in rooms)
                dgvRooms.Rows.Add(r.getRoomID(), r.getRoomNumber(), r.getRoomType());
        }

        private void AssignRoom()
        {
            if (!int.TryParse(txtAssignCustID.Text.Trim(), out int custID) ||
                !int.TryParse(txtAssignRoomID.Text.Trim(), out int roomID))
            { MessageBox.Show("Enter valid numeric IDs.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }

            if (CustomerDL.assignRoom(custID, roomID))
            {
                MessageBox.Show("Room assigned successfully!", "Done", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtAssignCustID.Clear(); txtAssignRoomID.Clear();
                LoadUnassigned(); LoadAvailableRooms();
            }
            else
                MessageBox.Show("Assignment failed. Check IDs and try again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        // ═══════════════════════════════════════════════════════════════════
        // TAB 3 — Payments
        // ═══════════════════════════════════════════════════════════════════
        private void BuildPaymentsTab()
        {
            tabPayments.BackColor = Color.White;

            dgvPayments = MakeGrid(tabPayments, 10, 10, 720, 300);

            MakeTabBtn(tabPayments, "🔄 Refresh", Color.SteelBlue, 320, 10)
                .Click += (s, e) => LoadPayments();

            // Approve
            tabPayments.Controls.Add(new Label { Text = "Customer ID to approve:", Font = new Font("Segoe UI", 9), Location = new Point(10, 358), AutoSize = true });
            txtApproveID = new TextBox { Size = new Size(90, 28), Location = new Point(210, 355), Font = new Font("Segoe UI", 10) };
            tabPayments.Controls.Add(txtApproveID);

            MakeTabBtn(tabPayments, "✅ Approve Payment", Color.FromArgb(0, 130, 90), 320, 320)
                .Click += (s, e) => ApprovePayment();

            // Discount
            Panel discCard = new Panel { Size = new Size(720, 55), Location = new Point(10, 400), BackColor = Color.FromArgb(255, 248, 230) };
            discCard.Paint += (s, e) => e.Graphics.DrawRectangle(new Pen(Color.Orange), 0, 0, discCard.Width - 1, discCard.Height - 1);
            tabPayments.Controls.Add(discCard);

            lblDiscountStatus = new Label { Font = new Font("Segoe UI", 10, FontStyle.Bold), Location = new Point(15, 15), AutoSize = true };
            discCard.Controls.Add(lblDiscountStatus);

            Button btnToggle = new Button { Text = "Toggle Discount", Size = new Size(145, 32), Location = new Point(560, 12), BackColor = Color.FromArgb(200, 130, 0), ForeColor = Color.White, Font = new Font("Segoe UI", 9, FontStyle.Bold), FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };
            btnToggle.FlatAppearance.BorderSize = 0;
            btnToggle.Click += (s, e) => ToggleDiscount();
            discCard.Controls.Add(btnToggle);

            UpdateDiscountLabel();
        }

        private void LoadPayments()
        {
            List<Customer> list = CustomerDL.getAllCustomers();
            dgvPayments.Rows.Clear();
            dgvPayments.Columns.Clear();
            foreach (string col in new[] { "ID", "Name", "Email", "Payment Status" })
                dgvPayments.Columns.Add(col, col);
            dgvPayments.Columns[0].Width = 55;

            foreach (Customer c in list)
                dgvPayments.Rows.Add(c.getCustomerID(), c.getName(), c.getEmail(), c.getPaymentStatus().ToUpper());

            // Highlight pending rows
            foreach (DataGridViewRow row in dgvPayments.Rows)
            {
                if (row.Cells[3].Value != null && row.Cells[3].Value.ToString() == "PENDING")
                    row.DefaultCellStyle.BackColor = Color.FromArgb(255, 250, 200);
            }
        }

        private void ApprovePayment()
        {
            if (!int.TryParse(txtApproveID.Text.Trim(), out int id))
            { MessageBox.Show("Enter a valid numeric ID.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }

            if (CustomerDL.approvePayment(id))
            { MessageBox.Show("Payment approved!", "Done", MessageBoxButtons.OK, MessageBoxIcon.Information); txtApproveID.Clear(); LoadPayments(); }
            else
                MessageBox.Show("No customer found with that ID.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void ToggleDiscount()
        {
            CustomerDL.toggleDiscount();
            UpdateDiscountLabel();
            bool active = CustomerDL.getDiscountStatus();
            MessageBox.Show(active ? "Discount is now ENABLED (20% OFF)." : "Discount is now DISABLED.", "Discount", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void UpdateDiscountLabel()
        {
            bool active = CustomerDL.getDiscountStatus();
            lblDiscountStatus.Text      = active ? "⭐  Monday Discount: ACTIVE — 20% OFF all rooms!" : "Monday Discount:  Inactive";
            lblDiscountStatus.ForeColor = active ? Color.DarkOrange : Color.Gray;
        }

        // ═══════════════════════════════════════════════════════════════════
        // TAB 4 — Bookings
        // ═══════════════════════════════════════════════════════════════════
        private void BuildBookingsTab()
        {
            tabBookings.BackColor = Color.White;

            dgvBookings = MakeGrid(tabBookings, 10, 10, 720, 420);

            MakeTabBtn(tabBookings, "🔄 Refresh", Color.SteelBlue, 440, 10)
                .Click += (s, e) => LoadBookings();
        }

        private void LoadBookings()
        {
            dgvBookings.Rows.Clear();
            dgvBookings.Columns.Clear();
            foreach (string col in new[] { "Booking ID", "Customer ID", "Room ID", "Payment Status" })
                dgvBookings.Columns.Add(col, col);

            var reader = BookingDL.getBookings();
            while (reader.Read())
                dgvBookings.Rows.Add(reader["BookingID"], reader["CustomerID"], reader["RoomID"], reader["PaymentStatus"].ToString().ToUpper());
            reader.Close();
        }

        // ── Load everything on open ───────────────────────────────────────
        private void LoadAll()
        {
            LoadCustomers();
            LoadUnassigned();
            LoadAvailableRooms();
            LoadPayments();
            LoadBookings();
        }

        // ── Reusable helpers ──────────────────────────────────────────────
        private DataGridView MakeGrid(Control parent, int x, int y, int w, int h)
        {
            DataGridView g = new DataGridView
            {
                Location = new Point(x, y), Size = new Size(w, h),
                ReadOnly = true, AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White, BorderStyle = BorderStyle.None,
                Font = new Font("Segoe UI", 9),
                RowHeadersVisible = false
            };
            g.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(25, 70, 140);
            g.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            g.ColumnHeadersDefaultCellStyle.Font      = new Font("Segoe UI", 9, FontStyle.Bold);
            g.EnableHeadersVisualStyles = false;
            parent.Controls.Add(g);
            return g;
        }

        private Button MakeTabBtn(Control parent, string text, Color color, int y, int x)
        {
            Button b = new Button { Text = text, Size = new Size(170, 35), Location = new Point(x, y), BackColor = color, ForeColor = Color.White, Font = new Font("Segoe UI", 9, FontStyle.Bold), FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };
            b.FlatAppearance.BorderSize = 0;
            parent.Controls.Add(b);
            return b;
        }
    }
}
