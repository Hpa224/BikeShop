using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using BikeShop.Entities;
using BikeShop.Helpers;
using Microsoft.EntityFrameworkCore;

namespace BikeShop.Forms
{
    public partial class frmCustomerMaintenance : Form
    {
        [System.Runtime.InteropServices.DllImport("gdi32.dll")]
        private static extern IntPtr CreateRoundRectRgn(
            int nLeftRect,
            int nTopRect,
            int nRightRect,
            int nBottomRect,
            int nWidthEllipse,
            int nHeightEllipse
        );

        private const string PhoneMask = "000-000-0000";
        private const string ZipMask = "00000";

        private int? selectedCustomerId;
        private int? selectedAddressId;
        private bool loadingGrid;

        public frmCustomerMaintenance()
        {
            InitializeComponent();
            FormCaptionBackColor = Color.FromArgb(31, 78, 121);
            FormCaptionTextColor = Color.White;

            btnFind.Region = System.Drawing.Region.FromHrgn(
                CreateRoundRectRgn(0, 0, btnFind.Width, btnFind.Height, 15, 15)
            );

            btnAdd.Region = System.Drawing.Region.FromHrgn(
                CreateRoundRectRgn(0, 0, btnAdd.Width, btnAdd.Height, 15, 15)
            );

            btnSave.Region = System.Drawing.Region.FromHrgn(
                CreateRoundRectRgn(0, 0, btnSave.Width, btnSave.Height, 15, 15)
            );

            btnDelete.Region = System.Drawing.Region.FromHrgn(
                CreateRoundRectRgn(0, 0, btnDelete.Width, btnDelete.Height, 15, 15)
            );

            btnClear.Region = System.Drawing.Region.FromHrgn(
                CreateRoundRectRgn(0, 0, btnClear.Width, btnClear.Height, 15, 15)
            );

            btnPurchaseHistory.Region = System.Drawing.Region.FromHrgn(
                CreateRoundRectRgn(0, 0, btnPurchaseHistory.Width, btnPurchaseHistory.Height, 15, 15)
            );

            btnBack.Region = System.Drawing.Region.FromHrgn(
                CreateRoundRectRgn(0, 0, btnBack.Width, btnBack.Height, 15, 15)
            );
        }

        private void frmCustomerMaintenance_Load(object sender, EventArgs e)
        {
            ValidationHelper.Title = "Customer Entry Error";
            ClearScreen();
            LoadCustomers();
        }

        // ---------------- Grid ----------------

        /// <summary>
        /// Loads customers into the grid. Blank search values are ignored,
        /// so calling this with no arguments lists every customer.
        /// </summary>
        private void LoadCustomers(string firstName = "", string lastName = "", string email = "", string phone = "")
        {
            try
            {
                using var db = DatabaseHelper.CreateContext();
                var query = db.Customers.AsNoTracking().AsQueryable();

                if (firstName != "") query = query.Where(c => c.FirstName.Contains(firstName));
                if (lastName != "") query = query.Where(c => c.LastName.Contains(lastName));
                if (email != "") query = query.Where(c => c.EmailAddress != null && c.EmailAddress.Contains(email));
                if (phone != "") query = query.Where(c => c.Phone != null && c.Phone.Contains(phone));

                var customers = query
                    .OrderBy(c => c.LastName)
                    .ThenBy(c => c.FirstName)
                    .Select(c => new
                    {
                        c.CustomerId,
                        c.FirstName,
                        c.LastName,
                        c.Phone,
                        c.EmailAddress,
                        Purchases = c.SalesOrderHeaders.Count()
                    })
                    .ToList();

                loadingGrid = true;
                dgvCustomers.Rows.Clear();
                foreach (var c in customers)
                {
                    int row = dgvCustomers.Rows.Add(c.CustomerId, $"{c.LastName}, {c.FirstName}",
                        c.Phone ?? "", c.EmailAddress ?? "", c.Purchases);
                    dgvCustomers.Rows[row].Tag = c.CustomerId;
                }
                dgvCustomers.ClearSelection();
                loadingGrid = false;
            }
            catch (Exception ex)
            {
                loadingGrid = false;
                ErrorLogger.Log(ex);
                MessageBox.Show(ex.GetBaseException().Message);
            }
        }

        private void dgvCustomers_SelectionChanged(object sender, EventArgs e)
        {
            if (loadingGrid || dgvCustomers.SelectedRows.Count == 0) return;

            if (dgvCustomers.SelectedRows[0].Tag is int customerId)
            {
                DisplayCustomer(customerId);
            }
        }

        /// <summary>Reads one customer and their main address from the database into the fields.</summary>
        private void DisplayCustomer(int customerId)
        {
            try
            {
                using var db = DatabaseHelper.CreateContext();
                Customer? c = db.Customers
                    .AsNoTracking()
                    .Include(x => x.CustomerAddresses)
                        .ThenInclude(ca => ca.Address)
                    .FirstOrDefault(x => x.CustomerId == customerId);

                if (c == null)
                {
                    MessageBox.Show(this, "That customer no longer exists.", "Customers");
                    LoadCustomers();
                    return;
                }

                selectedCustomerId = c.CustomerId;

                txtFirstName.Text = c.FirstName;
                txtLastName.Text = c.LastName;
                SetPhone(c.Phone);
                txtMiddleName.Text = c.MiddleName;
                SelectOrAdd(cboTitle, c.Title);
                txtSuffix.Text = c.Suffix;
                txtEmail.Text = c.EmailAddress;
                txtCompanyName.Text = c.CompanyName;

                // Use the Main Office address if there is one, otherwise the first address on file
                CustomerAddress? link = c.CustomerAddresses.FirstOrDefault(ca => ca.AddressType == "Main Office")
                                        ?? c.CustomerAddresses.FirstOrDefault();

                if (link == null)
                {
                    selectedAddressId = null;
                    cboAddressType.SelectedIndex = cboAddressType.FindStringExact("Main Office");
                    txtAddressLine1.Clear();
                    txtAddressLine2.Clear();
                    cboCountryRegion.SelectedIndex = cboCountryRegion.FindStringExact("United States");
                    txtCity.Clear();
                    txtStateProvince.Clear();
                    mskPostalCode.Clear();
                }
                else
                {
                    Address a = link.Address;
                    selectedAddressId = a.AddressId;
                    SelectOrAdd(cboAddressType, link.AddressType);
                    txtAddressLine1.Text = a.AddressLine1;
                    txtAddressLine2.Text = a.AddressLine2;
                    SelectOrAdd(cboCountryRegion, a.CountryRegion);   // sets the zip mask for the country
                    txtCity.Text = a.City;
                    txtStateProvince.Text = a.StateProvince;
                    SetPostalCode(a.PostalCode);
                }
            }
            catch (Exception ex)
            {
                ErrorLogger.Log(ex);
                MessageBox.Show(ex.GetBaseException().Message);
            }
        }

        // ---------------- Buttons ----------------

        /// <summary>
        /// Finds customers that match whatever is typed in First Name, Last Name,
        /// Email or Phone (partial matches).
        /// </summary>
        private void btnFind_Click(object sender, EventArgs e)
        {
            string first = txtFirstName.Text.Trim();
            string last = txtLastName.Text.Trim();
            string email = txtEmail.Text.Trim();
            string phone = PhoneSearchText();

            if (first == "" && last == "" && email == "" && phone == "")
            {
                MessageBox.Show(this, "Type part of a first name, last name, email or phone number, then click Find.",
                    "Find Customer");
                txtFirstName.Focus();
                return;
            }

            LoadCustomers(first, last, email, phone);

            if (dgvCustomers.Rows.Count == 0)
            {
                MessageBox.Show(this, "No customers match what you entered.", "Find Customer");
                txtFirstName.Focus();
                return;
            }

            dgvCustomers.Rows[0].Selected = true;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!IsValidData(null)) return;

            try
            {
                using var db = DatabaseHelper.CreateContext();
                DateTime now = DateTime.Now;

                var customer = new Customer
                {
                    NameStyle = false,
                    // Customers do not log in to this application, but the columns are required
                    PasswordHash = "",
                    PasswordSalt = "",
                    Rowguid = Guid.NewGuid(),
                    ModifiedDate = now
                };
                PutCustomerData(customer);

                var address = new Address { Rowguid = Guid.NewGuid(), ModifiedDate = now };
                PutAddressData(address);

                customer.CustomerAddresses.Add(new CustomerAddress
                {
                    Address = address,
                    AddressType = cboAddressType.Text,
                    Rowguid = Guid.NewGuid(),
                    ModifiedDate = now
                });

                db.Customers.Add(customer);
                db.SaveChanges();

                MessageBox.Show(this, $"Customer {customer.LastName}, {customer.FirstName} was added (ID {customer.CustomerId}).",
                    "Customer Added");
                LoadCustomers();
                SelectCustomerRow(customer.CustomerId);
            }
            catch (Exception ex)
            {
                ErrorLogger.Log(ex);
                MessageBox.Show(ex.GetBaseException().Message);
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (selectedCustomerId == null)
            {
                MessageBox.Show(this, "Select a customer in the list before saving changes.\n" +
                    "To create a new customer, fill in the fields and click Add.", "Save Customer");
                return;
            }
            if (!IsValidData(selectedCustomerId)) return;

            try
            {
                using var db = DatabaseHelper.CreateContext();
                DateTime now = DateTime.Now;

                Customer? customer = db.Customers
                    .Include(c => c.CustomerAddresses)
                        .ThenInclude(ca => ca.Address)
                    .FirstOrDefault(c => c.CustomerId == selectedCustomerId);

                if (customer == null)
                {
                    MessageBox.Show(this, "That customer no longer exists.", "Save Customer");
                    LoadCustomers();
                    ClearScreen();
                    return;
                }

                PutCustomerData(customer);
                customer.ModifiedDate = now;

                CustomerAddress? link = customer.CustomerAddresses.FirstOrDefault(ca => ca.AddressId == selectedAddressId);
                if (link == null)
                {
                    // Customer had no address on file yet
                    var address = new Address { Rowguid = Guid.NewGuid(), ModifiedDate = now };
                    PutAddressData(address);
                    customer.CustomerAddresses.Add(new CustomerAddress
                    {
                        Address = address,
                        AddressType = cboAddressType.Text,
                        Rowguid = Guid.NewGuid(),
                        ModifiedDate = now
                    });
                }
                else
                {
                    PutAddressData(link.Address);
                    link.Address.ModifiedDate = now;
                    link.AddressType = cboAddressType.Text;
                    link.ModifiedDate = now;
                }

                db.SaveChanges();

                MessageBox.Show(this, $"Changes to {customer.LastName}, {customer.FirstName} were saved.", "Customer Saved");
                int savedId = customer.CustomerId;
                LoadCustomers();
                SelectCustomerRow(savedId);
            }
            catch (Exception ex)
            {
                ErrorLogger.Log(ex);
                MessageBox.Show(ex.GetBaseException().Message);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedCustomerId == null)
            {
                MessageBox.Show(this, "Select a customer in the list to delete.", "Delete Customer");
                return;
            }

            try
            {
                using var db = DatabaseHelper.CreateContext();

                Customer? customer = db.Customers
                    .Include(c => c.CustomerAddresses)
                        .ThenInclude(ca => ca.Address)
                    .FirstOrDefault(c => c.CustomerId == selectedCustomerId);

                if (customer == null)
                {
                    LoadCustomers();
                    ClearScreen();
                    return;
                }

                string name = $"{customer.LastName}, {customer.FirstName}";

                // Sales orders must keep their customer, so customers with purchases cannot be deleted
                if (db.SalesOrderHeaders.Any(o => o.CustomerId == customer.CustomerId))
                {
                    MessageBox.Show(this, $"{name} has purchases and cannot be deleted.", "Delete Customer");
                    return;
                }

                DialogResult answer = MessageBox.Show(this, $"Delete customer {name}?", "Confirm Delete",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
                if (answer != DialogResult.Yes) return;

                foreach (CustomerAddress link in customer.CustomerAddresses.ToList())
                {
                    int addressId = link.AddressId;
                    db.CustomerAddresses.Remove(link);

                    // Remove the address too unless another customer or an order still uses it
                    bool addressInUse =
                        db.CustomerAddresses.Any(ca => ca.AddressId == addressId && ca.CustomerId != customer.CustomerId) ||
                        db.SalesOrderHeaders.Any(o => o.BillToAddressId == addressId || o.ShipToAddressId == addressId);
                    if (!addressInUse)
                    {
                        db.Addresses.Remove(link.Address);
                    }
                }

                db.Customers.Remove(customer);
                db.SaveChanges();

                MessageBox.Show(this, $"Customer {name} was deleted.", "Customer Deleted");
                LoadCustomers();
                ClearScreen();
            }
            catch (Exception ex)
            {
                ErrorLogger.Log(ex);
                MessageBox.Show(ex.GetBaseException().Message);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            LoadCustomers();
            ClearScreen();
        }

        private void btnPurchaseHistory_Click(object sender, EventArgs e)
        {
            if (selectedCustomerId == null)
            {
                MessageBox.Show(this, "Select a customer to view purchase history.", "Purchase History");
                return;
            }

            try
            {
                using var db = DatabaseHelper.CreateContext();

                var orders = db.SalesOrderHeaders
                    .AsNoTracking()
                    .Where(o => o.CustomerId == selectedCustomerId)
                    .OrderByDescending(o => o.OrderDate)
                    .Select(o => new
                    {
                        o.SalesOrderNumber,
                        o.OrderDate,
                        Items = o.SalesOrderDetails.Sum(d => (int?)d.OrderQty) ?? 0,
                        o.TotalDue
                    })
                    .ToList();

                string name = $"{txtLastName.Text.Trim()}, {txtFirstName.Text.Trim()}";

                if (orders.Count == 0)
                {
                    MessageBox.Show(this, $"{name} has no purchases yet.", "Purchase History");
                    return;
                }

                var sb = new StringBuilder();
                foreach (var o in orders)
                {
                    sb.AppendLine($"{o.SalesOrderNumber}   {o.OrderDate:d}   {o.Items} item(s)   {o.TotalDue:c}");
                }
                sb.AppendLine();
                sb.AppendLine($"Total purchases: {orders.Sum(o => o.TotalDue):c}");
                MessageBox.Show(this, sb.ToString(), $"Purchase History - {name}");
            }
            catch (Exception ex)
            {
                ErrorLogger.Log(ex);
                MessageBox.Show(ex.GetBaseException().Message);
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            Close();
        }

        /// <summary>US addresses use a 5-digit zip mask; other countries allow any postal code.</summary>
        private void cboCountryRegion_SelectedIndexChanged(object sender, EventArgs e)
        {
            bool unitedStates = cboCountryRegion.Text == "United States" || cboCountryRegion.SelectedIndex == -1;
            string keep = mskPostalCode.Text;
            mskPostalCode.Mask = unitedStates ? ZipMask : "";
            mskPostalCode.MaxLength = 15;
            if (!unitedStates) mskPostalCode.Text = keep.Trim();
        }

        // ---------------- Validation ----------------

        private bool IsValidData(int? customerId)
        {
            return
                ValidationHelper.IsPresent(txtFirstName, "First Name") &&
                ValidationHelper.IsPresent(txtLastName, "Last Name") &&
                IsValidPhone() &&
                ValidationHelper.IsPresent(txtEmail, "Email") &&
                ValidationHelper.IsValidEmail(txtEmail, "Email") &&
                IsUniqueEmail(customerId) &&
                ValidationHelper.IsSelected(cboAddressType, "Address Type") &&
                ValidationHelper.IsPresent(txtAddressLine1, "Address") &&
                ValidationHelper.IsSelected(cboCountryRegion, "Country") &&
                ValidationHelper.IsPresent(txtCity, "City") &&
                ValidationHelper.IsPresent(txtStateProvince, "State") &&
                IsValidPostalCode();
        }

        private bool IsValidPhone()
        {
            return mskPhone.Mask == ""
                ? ValidationHelper.IsPresent(mskPhone, "Phone")
                : ValidationHelper.IsValidPhone(mskPhone, "Phone");
        }

        private bool IsValidPostalCode()
        {
            return mskPostalCode.Mask == ""
                ? ValidationHelper.IsPresent(mskPostalCode, "Zip Code")
                : ValidationHelper.IsMaskCompleted(mskPostalCode, "Zip Code");
        }

        private bool IsUniqueEmail(int? customerId)
        {
            try
            {
                string email = txtEmail.Text.Trim();
                using var db = DatabaseHelper.CreateContext();
                bool taken = db.Customers.Any(c => c.EmailAddress == email &&
                                                   (customerId == null || c.CustomerId != customerId));
                if (taken)
                {
                    MessageBox.Show(this, "Another customer already uses this email address.", ValidationHelper.Title);
                    txtEmail.Focus();
                    return false;
                }
                return true;
            }
            catch (Exception ex)
            {
                ErrorLogger.Log(ex);
                MessageBox.Show(ex.GetBaseException().Message);
                return false;
            }
        }

        // ---------------- Helpers ----------------

        private void PutCustomerData(Customer c)
        {
            c.FirstName = txtFirstName.Text.Trim();
            c.LastName = txtLastName.Text.Trim();
            c.Phone = mskPhone.Text.Trim();
            c.MiddleName = NullIfBlank(txtMiddleName.Text);
            c.Title = cboTitle.SelectedIndex == -1 ? null : cboTitle.Text;
            c.Suffix = NullIfBlank(txtSuffix.Text);
            c.EmailAddress = txtEmail.Text.Trim();
            c.CompanyName = NullIfBlank(txtCompanyName.Text);
        }

        private void PutAddressData(Address a)
        {
            a.AddressLine1 = txtAddressLine1.Text.Trim();
            a.AddressLine2 = NullIfBlank(txtAddressLine2.Text);
            a.CountryRegion = cboCountryRegion.Text;
            a.City = txtCity.Text.Trim();
            a.StateProvince = txtStateProvince.Text.Trim();
            a.PostalCode = mskPostalCode.Text.Trim();
        }

        private static string? NullIfBlank(string text) =>
            string.IsNullOrWhiteSpace(text) ? null : text.Trim();

        /// <summary>Selects a value in a combo box, adding it first if the database has a value the list doesn't.</summary>
        private static void SelectOrAdd(ComboBox combo, string? value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                combo.SelectedIndex = -1;
                return;
            }
            int index = combo.FindStringExact(value);
            if (index == -1) index = combo.Items.Add(value);
            combo.SelectedIndex = index;
        }

        /// <summary>
        /// Phone numbers saved as ###-###-#### use the phone mask. Other formats already in the
        /// database (e.g. international numbers) are shown as they are, without the mask.
        /// </summary>
        private void SetPhone(string? phone)
        {
            phone = (phone ?? "").Trim();
            if (phone == "" || Regex.IsMatch(phone, @"^\d{3}-\d{3}-\d{4}$"))
            {
                mskPhone.Mask = PhoneMask;
            }
            else
            {
                mskPhone.Mask = "";
                mskPhone.MaxLength = 25;
            }
            mskPhone.Text = phone;
        }

        private void SetPostalCode(string? postalCode)
        {
            postalCode = (postalCode ?? "").Trim();
            if (mskPostalCode.Mask != "" && !Regex.IsMatch(postalCode, @"^\d{5}$"))
            {
                mskPostalCode.Mask = "";
                mskPostalCode.MaxLength = 15;
            }
            mskPostalCode.Text = postalCode;
        }

        /// <summary>The phone digits typed so far, for a partial search (e.g. "305" or "305-555").</summary>
        private string PhoneSearchText()
        {
            if (mskPhone.Mask == "") return mskPhone.Text.Trim();

            mskPhone.TextMaskFormat = MaskFormat.IncludeLiterals;
            string text = mskPhone.Text.Replace(" ", "").TrimEnd('-', '_');
            return text.Trim('-');
        }

        private void SelectCustomerRow(int customerId)
        {
            foreach (DataGridViewRow row in dgvCustomers.Rows)
            {
                if (row.Tag is int id && id == customerId)
                {
                    row.Selected = true;
                    dgvCustomers.FirstDisplayedScrollingRowIndex = row.Index;
                    break;
                }
            }
        }

        private void ClearScreen()
        {
            ValidationHelper.ClearControls(Controls);
            mskPhone.Mask = PhoneMask;
            cboAddressType.SelectedIndex = cboAddressType.FindStringExact("Main Office");
            cboCountryRegion.SelectedIndex = cboCountryRegion.FindStringExact("United States");
            selectedCustomerId = null;
            selectedAddressId = null;
            dgvCustomers.ClearSelection();
            txtFirstName.Focus();
        }
    }
}
