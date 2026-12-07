using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using BikeShop.Entities;
using BikeShop.Helpers;
using Microsoft.EntityFrameworkCore;

namespace BikeShop.Forms
{
    public partial class frmNewSale : Form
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

        private const decimal TaxRate = 0.07m;
        private const int MinQuantity = 1;
        private const int MaxQuantity = 999;      // OrderQty is a smallint
        private const string ShipMethodInStore = "IN STORE";
        private const byte StatusShipped = 5;     // 5 = Shipped (the customer leaves with the items)

        /// <summary>A customer in the Customer combo box.</summary>
        private sealed record CustomerChoice(int CustomerId, string Display)
        {
            public override string ToString() => Display;
        }

        /// <summary>A product found by the search.</summary>
        private sealed record ProductChoice(int ProductId, string ProductNumber, string Name, decimal ListPrice);

        /// <summary>One product line in the cart (memory only until the sale is completed).</summary>
        private sealed class CartLine
        {
            public CartLine(ProductChoice product, int quantity)
            {
                Product = product;
                UnitPrice = product.ListPrice;
                Quantity = quantity;
            }

            public ProductChoice Product { get; }
            public decimal UnitPrice { get; }
            public int Quantity { get; set; }
            public decimal LineTotal => UnitPrice * Quantity;
        }

        private readonly List<CartLine> cart = new List<CartLine>();

        private decimal Subtotal => cart.Sum(l => l.LineTotal);
        private decimal Tax => Math.Round(Subtotal * TaxRate, 2);
        private decimal Total => Subtotal + Tax;

        public frmNewSale()
        {
            InitializeComponent();
            FormCaptionBackColor = Color.FromArgb(31, 78, 121);
            FormCaptionTextColor = Color.White;

            btnSearch.Region = System.Drawing.Region.FromHrgn(
                CreateRoundRectRgn(0, 0, btnSearch.Width, btnSearch.Height, 15, 15)
            );

            btnAddToCart.Region = System.Drawing.Region.FromHrgn(
                CreateRoundRectRgn(0, 0, btnAddToCart.Width, btnAddToCart.Height, 15, 15)
            );

            btnUpdateQty.Region = System.Drawing.Region.FromHrgn(
                CreateRoundRectRgn(0, 0, btnUpdateQty.Width, btnUpdateQty.Height, 15, 15)
            );

            btnRemove.Region = System.Drawing.Region.FromHrgn(
                CreateRoundRectRgn(0, 0, btnRemove.Width, btnRemove.Height, 15, 15)
            );

            btnCompleteSale.Region = System.Drawing.Region.FromHrgn(
                CreateRoundRectRgn(0, 0, btnCompleteSale.Width, btnCompleteSale.Height, 15, 15)
            );

            btnCancel.Region = System.Drawing.Region.FromHrgn(
                CreateRoundRectRgn(0, 0, btnCancel.Width, btnCancel.Height, 15, 15)
            );

            btnBack.Region = System.Drawing.Region.FromHrgn(
                CreateRoundRectRgn(0, 0, btnBack.Width, btnBack.Height, 15, 15)
            );
        }

        private void frmNewSale_Load(object sender, EventArgs e)
        {
            ValidationHelper.Title = "Sale Entry Error";

            // Sales are entered for today or up to 30 days back, never in the future
            dtpOrderDate.Value = DateTime.Today;
            dtpOrderDate.MaxDate = DateTime.Today;
            dtpOrderDate.MinDate = DateTime.Today.AddDays(-30);

            LoadCustomers();
            StartNewSale();
        }

        private void LoadCustomers()
        {
            try
            {
                using var db = DatabaseHelper.CreateContext();
                var customers = db.Customers
                    .AsNoTracking()
                    .OrderBy(c => c.LastName)
                    .ThenBy(c => c.FirstName)
                    .Select(c => new { c.CustomerId, c.FirstName, c.LastName, c.CompanyName })
                    .ToList();

                cboCustomer.Items.Clear();
                foreach (var c in customers)
                {
                    string display = string.IsNullOrWhiteSpace(c.CompanyName)
                        ? $"{c.LastName}, {c.FirstName}"
                        : $"{c.LastName}, {c.FirstName} – {c.CompanyName}";
                    cboCustomer.Items.Add(new CustomerChoice(c.CustomerId, display));
                }
            }
            catch (Exception ex)
            {
                ErrorLogger.Log(ex);
                MessageBox.Show(ex.GetBaseException().Message);
            }
        }

        private void StartNewSale()
        {
            cart.Clear();
            txtOrderNumber.Text = "Assigned on save";
            cboCustomer.SelectedIndex = -1;
            dtpOrderDate.Value = DateTime.Today;
            txtProductSearch.Clear();
            dgvProducts.Rows.Clear();
            nudQuantity.Value = 1;
            RefreshCart();
            cboCustomer.Focus();
        }

        // ---------------- Find Product ----------------

        /// <summary>Searches the Product table by partial name or product number.</summary>
        private void btnSearch_Click(object sender, EventArgs e)
        {
            if (!ValidationHelper.IsPresent(txtProductSearch, "Product name")) return;

            string text = txtProductSearch.Text.Trim();
            try
            {
                using var db = DatabaseHelper.CreateContext();
                List<ProductChoice> matches = db.Products
                    .AsNoTracking()
                    .Where(p => p.Name.Contains(text) || p.ProductNumber.Contains(text))
                    // only products that are still being sold
                    .Where(p => p.SellEndDate == null && p.DiscontinuedDate == null)
                    .OrderBy(p => p.Name)
                    .Select(p => new ProductChoice(p.ProductId, p.ProductNumber, p.Name, p.ListPrice))
                    .ToList();

                dgvProducts.Rows.Clear();
                if (matches.Count == 0)
                {
                    MessageBox.Show(this, $"No products found matching \"{text}\".", "Find Product");
                    txtProductSearch.Focus();
                    return;
                }

                foreach (ProductChoice p in matches)
                {
                    int row = dgvProducts.Rows.Add(p.ProductNumber, p.Name, p.ListPrice);
                    dgvProducts.Rows[row].Tag = p;
                }
                dgvProducts.Rows[0].Selected = true;
                nudQuantity.Focus();
            }
            catch (Exception ex)
            {
                ErrorLogger.Log(ex);
                MessageBox.Show(ex.GetBaseException().Message);
            }
        }

        private void dgvProducts_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) btnAddToCart.PerformClick();
        }

        private void btnAddToCart_Click(object sender, EventArgs e)
        {
            if (dgvProducts.SelectedRows.Count == 0 || dgvProducts.SelectedRows[0].Tag is not ProductChoice product)
            {
                MessageBox.Show(this, "Search for a product and select it in the list first.", ValidationHelper.Title);
                txtProductSearch.Focus();
                return;
            }
            if (!ValidationHelper.IsWithinRange(nudQuantity, "Quantity", MinQuantity, MaxQuantity)) return;

            int quantity = (int)nudQuantity.Value;
            CartLine? existing = cart.FirstOrDefault(l => l.Product.ProductId == product.ProductId);

            if (existing == null)
            {
                cart.Add(new CartLine(product, quantity));
            }
            else if (existing.Quantity + quantity > MaxQuantity)
            {
                MessageBox.Show(this, $"The cart already has {existing.Quantity} of this product. " +
                    $"The total quantity cannot be more than {MaxQuantity}.", ValidationHelper.Title);
                nudQuantity.Focus();
                return;
            }
            else
            {
                existing.Quantity += quantity;
            }

            RefreshCart(product.ProductId);
            nudQuantity.Value = 1;
        }

        // ---------------- Cart ----------------

        private void btnUpdateQty_Click(object sender, EventArgs e)
        {
            if (dgvCart.SelectedRows.Count == 0 || dgvCart.SelectedRows[0].Tag is not CartLine line)
            {
                MessageBox.Show(this, "Select an item in the cart and change its Qty first.", ValidationHelper.Title);
                return;
            }

            dgvCart.EndEdit();
            object? value = dgvCart.SelectedRows[0].Cells[colCartQty.Index].Value;
            if (!ValidationHelper.IsInt32WithinRange(value?.ToString(), "Quantity", MinQuantity, MaxQuantity, dgvCart))
            {
                dgvCart.CurrentCell = dgvCart.SelectedRows[0].Cells[colCartQty.Index];
                return;
            }

            line.Quantity = Convert.ToInt32(value);
            RefreshCart(line.Product.ProductId);
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            if (dgvCart.SelectedRows.Count == 0 || dgvCart.SelectedRows[0].Tag is not CartLine line)
            {
                MessageBox.Show(this, "Select an item in the cart to remove.", ValidationHelper.Title);
                return;
            }

            cart.Remove(line);
            RefreshCart();
        }

        /// <summary>Redraws the cart and the subtotal, tax and total after every change.</summary>
        private void RefreshCart(int? selectProductId = null)
        {
            dgvCart.Rows.Clear();
            foreach (CartLine line in cart)
            {
                int row = dgvCart.Rows.Add(line.Product.ProductNumber, line.Product.Name,
                                           line.Quantity, line.UnitPrice, line.LineTotal);
                dgvCart.Rows[row].Tag = line;
                if (line.Product.ProductId == selectProductId) dgvCart.Rows[row].Selected = true;
            }
            if (selectProductId == null) dgvCart.ClearSelection();

            txtSubtotal.Text = Subtotal.ToString("c");
            txtTax.Text = Tax.ToString("c");
            txtTotal.Text = Total.ToString("c");
        }

        // ---------------- Complete / Cancel / Back ----------------

        /// <summary>
        /// Saves the sale to SalesOrderHeader and SalesOrderDetail in one transaction,
        /// then opens the receipt.
        /// </summary>
        private void btnCompleteSale_Click(object sender, EventArgs e)
        {
            if (!IsValidData()) return;

            var choice = (CustomerChoice)cboCustomer.SelectedItem!;

            try
            {
                using var db = DatabaseHelper.CreateContext();
                using var transaction = db.Database.BeginTransaction();

                Customer? customer = db.Customers
                    .Include(c => c.CustomerAddresses)
                        .ThenInclude(ca => ca.Address)
                    .FirstOrDefault(c => c.CustomerId == choice.CustomerId);

                if (customer == null)
                {
                    MessageBox.Show(this, "That customer no longer exists. Please select another customer.", "New Sale");
                    LoadCustomers();
                    return;
                }

                Address? address = (customer.CustomerAddresses.FirstOrDefault(ca => ca.AddressType == "Main Office")
                                    ?? customer.CustomerAddresses.FirstOrDefault())?.Address;

                DateTime now = DateTime.Now;
                DateTime orderDate = dtpOrderDate.Value.Date + now.TimeOfDay;

                var header = new SalesOrderHeader
                {
                    RevisionNumber = 0,
                    OrderDate = orderDate,
                    DueDate = orderDate.AddDays(7),
                    ShipDate = orderDate,
                    Status = StatusShipped,
                    OnlineOrderFlag = false,
                    CustomerId = customer.CustomerId,
                    BillToAddressId = address?.AddressId,
                    ShipToAddressId = address?.AddressId,
                    ShipMethod = ShipMethodInStore,
                    SubTotal = Subtotal,
                    TaxAmt = Tax,
                    Freight = 0m,
                    Rowguid = Guid.NewGuid(),
                    ModifiedDate = now
                };

                foreach (CartLine line in cart)
                {
                    header.SalesOrderDetails.Add(new SalesOrderDetail
                    {
                        ProductId = line.Product.ProductId,
                        OrderQty = (short)line.Quantity,
                        UnitPrice = line.UnitPrice,
                        UnitPriceDiscount = 0m,
                        Rowguid = Guid.NewGuid(),
                        ModifiedDate = now
                    });
                }

                db.SalesOrderHeaders.Add(header);
                db.SaveChanges();

                // OnlineOrderFlag has a database default of 1 (online), and EF does not send
                // false on insert, so mark this in-store sale as not online after it is saved.
                header.OnlineOrderFlag = false;
                db.Entry(header).Property(h => h.OnlineOrderFlag).IsModified = true;
                db.SaveChanges();

                transaction.Commit();

                Models.SalesOrder receiptOrder = CreateReceiptOrder(header, customer, address);

                using (var receipt = new frmReceipt(receiptOrder))
                {
                    receipt.ShowDialog(this);
                }
                StartNewSale();
            }
            catch (Exception ex)
            {
                ErrorLogger.Log(ex);
                MessageBox.Show(ex.GetBaseException().Message);
            }
        }

        /// <summary>
        /// The receipt form displays a Models.SalesOrder, so the saved order is copied into one.
        /// </summary>
        private Models.SalesOrder CreateReceiptOrder(SalesOrderHeader header, Customer customer, Address? address)
        {
            var receiptCustomer = new Models.Customer
            {
                CustomerID = customer.CustomerId,
                Title = customer.Title,
                FirstName = customer.FirstName,
                MiddleName = customer.MiddleName,
                LastName = customer.LastName,
                Suffix = customer.Suffix,
                CompanyName = customer.CompanyName,
                EmailAddress = customer.EmailAddress,
                Phone = customer.Phone
            };

            if (address != null)
            {
                receiptCustomer.Address = new Models.Address
                {
                    AddressID = address.AddressId,
                    AddressLine1 = address.AddressLine1,
                    AddressLine2 = address.AddressLine2,
                    City = address.City,
                    StateProvince = address.StateProvince,
                    CountryRegion = address.CountryRegion,
                    PostalCode = address.PostalCode
                };
            }

            var order = new Models.SalesOrder
            {
                SalesOrderID = header.SalesOrderId,
                Customer = receiptCustomer,
                OrderDate = header.OrderDate,
                DueDate = header.DueDate,
                ShipMethod = header.ShipMethod,
                Freight = header.Freight
            };

            int lineNumber = 1;
            foreach (CartLine line in cart)
            {
                order.Details.Add(new Models.SalesOrderDetail
                {
                    SalesOrderID = header.SalesOrderId,
                    SalesOrderDetailID = lineNumber++,
                    ProductID = line.Product.ProductId,
                    ProductNumber = line.Product.ProductNumber,
                    ProductName = line.Product.Name,
                    OrderQty = (short)line.Quantity,
                    UnitPrice = line.UnitPrice
                });
            }
            return order;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            if (cart.Count > 0)
            {
                DialogResult answer = MessageBox.Show(this, "Cancel this sale and empty the cart?", "Cancel Sale",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
                if (answer != DialogResult.Yes) return;
            }
            StartNewSale();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            if (cart.Count > 0)
            {
                DialogResult answer = MessageBox.Show(this, "The cart has items that have not been sold. Leave anyway?",
                    "New Sale", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
                if (answer != DialogResult.Yes) return;
            }
            Close();
        }

        // ---------------- Validation ----------------

        private bool IsValidData()
        {
            if (!ValidationHelper.IsSelected(cboCustomer, "customer")) return false;
            if (!ValidationHelper.IsDateWithinRange(dtpOrderDate, "Date",
                    DateTime.Today.AddDays(-30), DateTime.Today)) return false;

            if (cart.Count == 0)
            {
                MessageBox.Show(this, "The cart is empty. Add at least one product before completing the sale.",
                    ValidationHelper.Title);
                txtProductSearch.Focus();
                return false;
            }
            return true;
        }
    }
}
