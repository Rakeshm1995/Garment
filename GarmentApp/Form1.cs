using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GarmentApp
{
    public partial class Form1 : Form
    {
        // Define this at class level
        private Panel pnlSubModules;
        private bool isExpanded = false;

        private readonly Dictionary<string, Form> openPages = new Dictionary<string, Form>();
        private readonly Dictionary<string, Panel> pageTabs = new Dictionary<string, Panel>();
        private readonly List<string> pageOrder = new List<string>();
        private Panel pnlDocTabs;
        private Panel pnlDocContent;
        private string activePageKey;
        private const int DocTabsBaseHeight = 34;

        public Form1()
        {
            InitializeComponent();
            InitializeDocumentHost();
            CreateSidebar();
        }

        private void InitializeDocumentHost()
        {
            pnlDocContent = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.Transparent
            };
            panelMain.Controls.Add(pnlDocContent);

            pnlDocTabs = new Panel
            {
                Dock = DockStyle.Top,
                Height = DocTabsBaseHeight,
                BackColor = Color.FromArgb(26, 40, 60),
                AutoScroll = true,
                Visible = false
            };
            pnlDocTabs.MouseWheel += (s, e) =>
            {
                int step = e.Delta > 0 ? -40 : 40;
                int newValue = pnlDocTabs.HorizontalScroll.Value + step;
                newValue = Math.Max(pnlDocTabs.HorizontalScroll.Minimum, Math.Min(pnlDocTabs.HorizontalScroll.Maximum, newValue));
                pnlDocTabs.HorizontalScroll.Value = newValue;
                pnlDocTabs.PerformLayout();
            };
            panelMain.Controls.Add(pnlDocTabs);
        }

        public T GetOpenPage<T>(string pageKey) where T : Form
        {
            Form page;
            return openPages.TryGetValue(pageKey, out page) ? page as T : null;
        }

        private Form OpenOrActivate(string pageKey, Func<Form> pageFactory)
        {
            Form page;
            if (openPages.TryGetValue(pageKey, out page) && page != null && !page.IsDisposed)
            {
                ActivatePage(pageKey);
                return page;
            }

            if (page != null)
            {
                ClosePage(pageKey);
            }

            page = pageFactory();
            page.TopLevel = false;
            page.FormBorderStyle = FormBorderStyle.None;
            page.Dock = DockStyle.Fill;
            page.FormClosing += Page_FormClosing;

            pnlDocContent.Controls.Add(page);
            openPages[pageKey] = page;

            pageOrder.Remove(pageKey);
            pageOrder.Add(pageKey);
            AddPageTab(pageKey, page);
            pnlDocTabs.Visible = true;
            page.Show();
            ActivatePage(pageKey);
            return page;
        }

        private void AddPageTab(string pageKey, Form page)
        {
            string title = string.IsNullOrWhiteSpace(page.Text) ? pageKey : page.Text;
            if (title.Length > 20)
            {
                title = title.Substring(0, 17) + "...";
            }

            Panel tab = new Panel
            {
                Width = 155,
                Height = 28,
                Location = new Point(4, 3),
                BackColor = Color.FromArgb(44, 62, 80),
                Cursor = Cursors.Hand
            };

            Label lblTitle = new Label
            {
                Text = title,
                Dock = DockStyle.Fill,
                Padding = new Padding(6, 0, 25, 0),
                ForeColor = Color.White,
                Font = new Font("Calibri", 9, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft
            };

            Button btnClose = new Button
            {
                Text = "x",
                Dock = DockStyle.Right,
                Width = 22,
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(44, 62, 80),
                ForeColor = Color.White,
                Font = new Font("Calibri", 9, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnClose.FlatAppearance.BorderSize = 0;

            lblTitle.Click += (s, e) => ActivatePage(pageKey);
            tab.Click += (s, e) => ActivatePage(pageKey);
            btnClose.Click += (s, e) => ClosePage(pageKey);

            tab.Controls.Add(lblTitle);
            tab.Controls.Add(btnClose);
            pageTabs[pageKey] = tab;
            pnlDocTabs.Controls.Add(tab);
            RepositionPageTabs();
        }

        private void ActivatePage(string pageKey)
        {
            Form page;
            if (!openPages.TryGetValue(pageKey, out page) || page == null || page.IsDisposed)
            {
                return;
            }

            activePageKey = pageKey;
            foreach (KeyValuePair<string, Form> item in openPages)
            {
                bool active = item.Key == pageKey;
                item.Value.Visible = active;
                if (active)
                {
                    item.Value.BringToFront();
                }
            }

            UpdatePageTabStyles();

            Panel activeTab;
            if (pageTabs.TryGetValue(pageKey, out activeTab))
            {
                pnlDocTabs.ScrollControlIntoView(activeTab);
            }
        }

        private void UpdatePageTabStyles()
        {
            foreach (KeyValuePair<string, Panel> item in pageTabs)
            {
                bool active = item.Key == activePageKey;
                item.Value.BackColor = active ? Color.FromArgb(52, 73, 94) : Color.FromArgb(44, 62, 80);

                foreach (Control control in item.Value.Controls)
                {
                    Label label = control as Label;
                    Button closeButton = control as Button;
                    if (label != null)
                    {
                        label.BackColor = active ? Color.FromArgb(52, 73, 94) : Color.FromArgb(44, 62, 80);
                        label.ForeColor = Color.White;
                    }
                    if (closeButton != null)
                    {
                        closeButton.BackColor = active ? Color.FromArgb(52, 73, 94) : Color.FromArgb(44, 62, 80);
                    }
                }
            }
        }

        private void RepositionPageTabs()
        {
            int x = 4;
            foreach (string pageKey in pageOrder)
            {
                Panel tab;
                if (!pageTabs.TryGetValue(pageKey, out tab))
                {
                    continue;
                }

                tab.Location = new Point(x, 3);
                x += tab.Width + 4;
            }

            // Reserve dedicated space for the horizontal scrollbar only when the strip
            // actually overflows, so it never overlaps/clips the tabs above it.
            bool overflowing = x > pnlDocTabs.ClientSize.Width;
            pnlDocTabs.Height = overflowing ? DocTabsBaseHeight + SystemInformation.HorizontalScrollBarHeight : DocTabsBaseHeight;
            pnlDocTabs.AutoScrollMinSize = new System.Drawing.Size(x, 0);
        }

        private void ClosePage(string pageKey)
        {
            Form page;
            if (openPages.TryGetValue(pageKey, out page))
            {
                openPages.Remove(pageKey);
                page.FormClosing -= Page_FormClosing;
                if (pnlDocContent.Controls.Contains(page))
                {
                    pnlDocContent.Controls.Remove(page);
                }
                page.Dispose();
            }

            Panel tab;
            if (pageTabs.TryGetValue(pageKey, out tab))
            {
                pnlDocTabs.Controls.Remove(tab);
                tab.Dispose();
                pageTabs.Remove(pageKey);
            }

            pageOrder.Remove(pageKey);
            RepositionPageTabs();

            if (pageOrder.Count == 0)
            {
                pnlDocTabs.Visible = false;
            }

            if (activePageKey == pageKey)
            {
                activePageKey = null;
                string nextPageKey = pageOrder.Count > 0 ? pageOrder[pageOrder.Count - 1] : null;
                if (!string.IsNullOrEmpty(nextPageKey))
                {
                    ActivatePage(nextPageKey);
                }
            }
        }

        private void CloseAllPages()
        {
            while (pageOrder.Count > 0)
            {
                ClosePage(pageOrder[pageOrder.Count - 1]);
            }
        }

        private void Page_FormClosing(object sender, FormClosingEventArgs e)
        {
            KeyValuePair<string, Form> item = openPages.FirstOrDefault(kv => kv.Value == sender);
            if (string.IsNullOrEmpty(item.Key))
            {
                return;
            }

            if (IsHandleCreated && !IsDisposed)
            {
                BeginInvoke(new Action(() => ClosePage(item.Key)));
            }
            else
            {
                ClosePage(item.Key);
            }
        }

        private void CreateSidebar()
        {
            // Sidebar Panel
            Panel sidebarPanel = new Panel
            {
                Width = 214,
                Dock = DockStyle.Left,
                BackColor = Color.FromArgb(32, 47, 66),
                AutoScroll = false
            };
            this.Controls.Add(sidebarPanel);

            Panel headerPanel = new Panel
            {
                Name = "headerPanel", // <-- ADD THIS
                Dock = DockStyle.Top,
                Height = 60,
                BackColor = Color.FromArgb(26, 40, 60),
                Padding = new Padding(10, 10, 10, 10)
            };

            //// Shop Name Label (Centered)
            //Label lblShopName = new Label
            //{
            //    Text = "GarmentPro",
            //    ForeColor = Color.White,
            //    Font = new Font("Algerian", 16, FontStyle.Bold),
            //    Dock = DockStyle.Fill,
            //    TextAlign = ContentAlignment.MiddleCenter
            //};

            //// ✅ NEW: Current Year ComboBox
            //ComboBox cmbCurrentYear = new ComboBox
            //{
            //    Name = "cmbCurrentYear",
            //    Dock = DockStyle.Bottom,
            //    Height = 25,
            //    DropDownStyle = ComboBoxStyle.DropDownList,
            //    BackColor = Color.White,
            //    ForeColor = Color.Black
            //};

            // Shop Name Label
            Label lblShopName = new Label
            {
                Text = "GarmentDesk",
                ForeColor = Color.White,
                Font = new Font("Algerian", 14, FontStyle.Bold),
                Dock = DockStyle.Top,
                Height = 30,
                TextAlign = ContentAlignment.MiddleCenter
            };

            // ✅ Financial Year Label
            Label lblYear = new Label
            {
                Name = "lblYear",
                Text = "FY: ----",
                ForeColor = Color.LightGreen,
                Font = new Font("Calibri", 10, FontStyle.Bold),
                Dock = DockStyle.Top,
                Height = 25,
                TextAlign = ContentAlignment.MiddleCenter
            };

            // 👉 IMPORTANT: Add in reverse order
            headerPanel.Controls.Add(lblYear);
            headerPanel.Controls.Add(lblShopName);
            sidebarPanel.Controls.Add(headerPanel);


            // --- Scrollable Middle Panel ---
            Panel scrollableMenuPanel = new Panel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                BackColor = Color.FromArgb(32, 47, 66)
            };
            sidebarPanel.Controls.Add(scrollableMenuPanel);


            // --- Configurations Section (Button + Sub-panel) ---
            // Create a new panel to hold the Configurations button and its sub-modules panel
            Panel pnlConfigurationsSection = new Panel
            {
                Dock = DockStyle.Top,
                AutoSize = true, // AutoSize allows it to grow with content (submodules)
                BackColor = Color.FromArgb(32, 47, 66) // Match sidebar background or choose a slightly different one
            };
            scrollableMenuPanel.Controls.Add(pnlConfigurationsSection); // Add this section to the sidebar

            // Configurations Main Button
            Button btnConfigurations = new Button
            {
                Text = "  Master ▼",
                TextAlign = ContentAlignment.MiddleLeft,
                FlatStyle = FlatStyle.Flat,
                Height = 40,
                Dock = DockStyle.Top,
                BackColor = Color.FromArgb(44, 62, 80),
                ForeColor = Color.White,
                Font = new Font("Calibri", 10, FontStyle.Bold)
            };
            btnConfigurations.FlatAppearance.BorderSize = 0;
            btnConfigurations.Click += ToggleSubModules;

            // SubModules Panel (for Configurations)
            pnlSubModules = new Panel
            {
                Dock = DockStyle.Top,
                Height = 0, // Initially collapsed
                BackColor = Color.FromArgb(52, 73, 94),
                Visible = false // Initially hidden
            };

            //// Add to section
            // Add the SubModules panel to the Configurations section first
            pnlConfigurationsSection.Controls.Add(pnlSubModules);
            // Then add the Configurations button above it within the same section
            pnlConfigurationsSection.Controls.Add(btnConfigurations);

            // Submodule items (for Configurations)
            string[] subModules = {
        "Company Master",
        "Category Master",
        "Item Master",
        "Party Master",
        "Payment Type Master",
        "Size Master",
        "Tax Master",
        "User Master",
        "Financial Year Master",
        "Switch Financial Year",   // ✅ ADD
        "Close Financial Year"     // ✅ ADD
    };

            // Add sub-buttons to pnlSubModules in reverse order for correct stacking
            foreach (string module in subModules)
            {
                Button subBtn = new Button
                {
                    Text = "    " + module,
                    TextAlign = ContentAlignment.MiddleLeft,
                    FlatStyle = FlatStyle.Flat,
                    Height = 35,
                    Dock = DockStyle.Top,
                    BackColor = Color.FromArgb(52, 73, 94),
                    ForeColor = Color.White,
                    Font = new Font("Calibri", 9, FontStyle.Regular)
                };
                subBtn.FlatAppearance.BorderSize = 0;
                string currentModule = module;
                subBtn.Click += delegate(object s, EventArgs e)
                {
                    //MessageBox.Show(currentModule + " clicked!");
                    // Handle based on module name
                    switch (currentModule)
                    {
                        case "Company Master":
                            OpenOrActivate("Company Master", () => new Company());
                            break;
                        case "Category Master":
                            OpenOrActivate("Category Master", () => new Category());
                            break;
                        case "Item Master":
                            OpenOrActivate("Item Master", () => new Item());
                            break;
                        case "Party Master":
                            OpenOrActivate("Party Master", () => new Party());
                            break;
                        case "Payment Type Master":
                            OpenOrActivate("Payment Type Master", () => new PaymentTypeMaster());
                            break;
                        case "Size Master":
                            OpenOrActivate("Size Master", () => new Size());
                            break;
                        case "Tax Master":
                            OpenOrActivate("Tax Master", () => new Tax());
                            break;
                        case "User Master":
                            OpenOrActivate("User Master", () => new User());
                            break;
                        case "Financial Year Master":
                            OpenOrActivate("Financial Year Master", () => new FinancialYear());
                            break;
                        case "Switch Financial Year":
                            OpenOrActivate(currentModule, () =>
                            {
                                var switchYearForm = new SwitchFinancialYear();
                                switchYearForm.FinancialYearSwitched += () =>
                                {
                                    LoadCurrentYearLabel();
                                    if (IsHandleCreated && !IsDisposed)
                                    {
                                        BeginInvoke(new Action(CloseAllPages));
                                    }
                                    else
                                    {
                                        CloseAllPages();
                                    }
                                };
                                return switchYearForm;
                            });
                            break;
                        case "Close Financial Year":
                            OpenOrActivate(currentModule, () =>
                            {
                                var closingYearForm = new ClosingFinancialYear();
                                closingYearForm.FinancialYearChanged += () =>
                                {
                                    LoadCurrentYearLabel();
                                    if (IsHandleCreated && !IsDisposed)
                                    {
                                        BeginInvoke(new Action(CloseAllPages));
                                    }
                                    else
                                    {
                                        CloseAllPages();
                                    }
                                };
                                return closingYearForm;
                            });
                            break;

                        default:
                            MessageBox.Show(currentModule + " clicked!");
                            break;
                    }
                };

                pnlSubModules.Controls.Add(subBtn);
                pnlSubModules.Controls.SetChildIndex(subBtn, 0); // Add in reverse order
            }

            // --- Sale Main Button ---
            Button btnSale = new Button
            {
                Text = "  Sale",
                TextAlign = ContentAlignment.MiddleLeft,
                FlatStyle = FlatStyle.Flat,
                Height = 40,
                Dock = DockStyle.Top,
                BackColor = Color.FromArgb(44, 62, 80),
                ForeColor = Color.White,
                Font = new Font("Calibri", 10, FontStyle.Bold)
            };
            btnSale.FlatAppearance.BorderSize = 0;

            //btnBarcoding.Click += (s, e) => MessageBox.Show("Barcoding module clicked!");
            btnSale.Click += (s, e) =>
            {
                OpenOrActivate("Retail Sale", () => new RetailSale());
            };
            scrollableMenuPanel.Controls.Add(btnSale);

            // --- Barcoding Main Button ---
            Button btnBarcoding = new Button
            {
                Text = "  Barcoding",
                TextAlign = ContentAlignment.MiddleLeft,
                FlatStyle = FlatStyle.Flat,
                Height = 40,
                Dock = DockStyle.Top,
                BackColor = Color.FromArgb(44, 62, 80),
                ForeColor = Color.White,
                Font = new Font("Calibri", 10, FontStyle.Bold)
            };
            btnBarcoding.FlatAppearance.BorderSize = 0;
            //btnBarcoding.Click += (s, e) => MessageBox.Show("Barcoding module clicked!");
            btnBarcoding.Click += (s, e) =>
            {
                OpenOrActivate("Barcoding", () => new GarmentApp.Barcoding.Barcoding());
            };

            scrollableMenuPanel.Controls.Add(btnBarcoding);

            // --- Reject Barcode Main Button ---
            Button btnRejectBarcode = new Button
            {
                Text = "  Reject Barcode",
                TextAlign = ContentAlignment.MiddleLeft,
                FlatStyle = FlatStyle.Flat,
                Height = 40,
                Dock = DockStyle.Top,
                BackColor = Color.FromArgb(44, 62, 80),
                ForeColor = Color.White,
                Font = new Font("Calibri", 10, FontStyle.Bold)
            };
            btnRejectBarcode.FlatAppearance.BorderSize = 0;
            btnRejectBarcode.Click += (s, e) =>
            {
                OpenOrActivate("Reject Barcode", () => new RejectBarcode());
            };

            scrollableMenuPanel.Controls.Add(btnRejectBarcode);

            // --- Item Status Main Button ---
            Button btnItemStatus = new Button
            {
                Text = "  Item Status",
                TextAlign = ContentAlignment.MiddleLeft,
                FlatStyle = FlatStyle.Flat,
                Height = 40,
                Dock = DockStyle.Top,
                BackColor = Color.FromArgb(44, 62, 80),
                ForeColor = Color.White,
                Font = new Font("Calibri", 10, FontStyle.Bold)
            };
            btnItemStatus.FlatAppearance.BorderSize = 0;
            btnItemStatus.Click += (s, e) =>
            {
                OpenOrActivate("Item Status", () => new ItemStatus());
            };

            scrollableMenuPanel.Controls.Add(btnItemStatus);

            // --- Purchase Main Button ---
            Button btnPurchase = new Button
            {
                Text = "  Purchase",
                TextAlign = ContentAlignment.MiddleLeft,
                FlatStyle = FlatStyle.Flat,
                Height = 40,
                Dock = DockStyle.Top,
                BackColor = Color.FromArgb(44, 62, 80),
                ForeColor = Color.White,
                Font = new Font("Calibri", 10, FontStyle.Bold)
            };
            btnPurchase.FlatAppearance.BorderSize = 0;
            btnPurchase.Click += (s, e) =>
            {
                OpenOrActivate("Purchase", () => new Purchase());
            };

            scrollableMenuPanel.Controls.Add(btnPurchase);

            // --- Backup Main Button ---
            Button btnBackup = new Button
            {
                Text = "  Backup",
                TextAlign = ContentAlignment.MiddleLeft,
                FlatStyle = FlatStyle.Flat,
                Height = 40,
                Dock = DockStyle.Top,
                BackColor = Color.FromArgb(44, 62, 80),
                ForeColor = Color.White,
                Font = new Font("Calibri", 10, FontStyle.Bold)
            };
            btnBackup.FlatAppearance.BorderSize = 0;
            btnBackup.Click += (s, e) =>
            {
                OpenOrActivate("Database Backup", () => new DatabaseBackup());
            };

            scrollableMenuPanel.Controls.Add(btnBackup);
            // --- Report Section (Button + Sub-panel) ---
            // Create a new panel to hold the Report button and its submodules panel
            Panel pnlReportSection = new Panel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                BackColor = Color.FromArgb(32, 47, 66)
            };
            scrollableMenuPanel.Controls.Add(pnlReportSection);

            // Report Main Button
            Button btnReport = new Button
            {
                Text = "  Report ▼",
                TextAlign = ContentAlignment.MiddleLeft,
                FlatStyle = FlatStyle.Flat,
                Height = 40,
                Dock = DockStyle.Top,
                BackColor = Color.FromArgb(44, 62, 80),
                ForeColor = Color.White,
                Font = new Font("Calibri", 10, FontStyle.Bold)
            };
            btnReport.FlatAppearance.BorderSize = 0;

            // SubModules Panel (for Report)
            Panel pnlReportSubModules = new Panel
            {
                Dock = DockStyle.Top,
                Height = 0, // Initially collapsed
                BackColor = Color.FromArgb(52, 73, 94),
                Visible = false
            };

            // Toggle logic for Report panel
            btnReport.Click += (s, e) =>
            {
                pnlReportSubModules.Visible = !pnlReportSubModules.Visible;
                pnlReportSubModules.Height = pnlReportSubModules.Visible ? pnlReportSubModules.Controls.Count * 35 : 0;
            };

            // Add the SubModules panel and main button to the report section
            pnlReportSection.Controls.Add(pnlReportSubModules);
            pnlReportSection.Controls.Add(btnReport);

            // Submodule items (for Report)
            string[] reportModules = {
    "Stock Report",
    "Sale Report",
    "Sales Return Report",
    "Sale Tax Report",
    "Purchase Report",
    "Reject Barcode Report"
};

            foreach (string report in reportModules)
            {
                Button reportSubBtn = new Button
                {
                    Text = "    " + report,
                    TextAlign = ContentAlignment.MiddleLeft,
                    FlatStyle = FlatStyle.Flat,
                    Height = 35,
                    Dock = DockStyle.Top,
                    BackColor = Color.FromArgb(52, 73, 94),
                    ForeColor = Color.White,
                    Font = new Font("Calibri", 9, FontStyle.Regular)
                };
                reportSubBtn.FlatAppearance.BorderSize = 0;
                string currentReport = report;
                reportSubBtn.Click += delegate(object s, EventArgs e)
                {
                    switch (currentReport)
                    {
                        case "Stock Report":
                            OpenOrActivate("Stock Report", () => new StockReport());
                            break;
                        case "Sale Report":
                            OpenOrActivate("Sale Report", () => new SaleReport());
                            break;
                        case "Sales Return Report":
                            OpenOrActivate("Sales Return Report", () => new SalesReturnReport());
                            break;
                        case "Sale Tax Report":
                            OpenOrActivate("Sale Tax Report", () => new SaleTaxReport());
                            break;
                        case "Purchase Report":
                            OpenOrActivate("Purchase Report", () => new PurchaseReport());
                            break;
                        case "Reject Barcode Report":
                            OpenOrActivate("Reject Barcode Report", () => new RejectBarcodeReport());
                            break;
                        default:
                            MessageBox.Show(currentReport + " clicked!");
                            break;
                    }
                };

                pnlReportSubModules.Controls.Add(reportSubBtn);
                pnlReportSubModules.Controls.SetChildIndex(reportSubBtn, 0); // Reverse order
            }

            // --- Footer Section (Powered by) ---
            Panel footerPanel = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 40,
                BackColor = Color.FromArgb(26, 40, 60)
            };

            Label lblPoweredBy = new Label
            {
                Text = "Powered by: Intulet Technology Pvt. Ltd. @2025",
                ForeColor = Color.WhiteSmoke,
                Font = new Font("Calibri", 9, FontStyle.Italic),
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter
            };

            footerPanel.Controls.Add(lblPoweredBy);
            sidebarPanel.Controls.Add(footerPanel);

            sidebarPanel.Controls.SetChildIndex(scrollableMenuPanel, 0);
            sidebarPanel.Controls.SetChildIndex(headerPanel, 1);
            sidebarPanel.Controls.SetChildIndex(footerPanel, 2);

            scrollableMenuPanel.Controls.SetChildIndex(pnlReportSection, 0);
            scrollableMenuPanel.Controls.SetChildIndex(btnBackup, 1);
            scrollableMenuPanel.Controls.SetChildIndex(btnPurchase, 2);
            scrollableMenuPanel.Controls.SetChildIndex(btnItemStatus, 3);
            scrollableMenuPanel.Controls.SetChildIndex(btnRejectBarcode, 4);
            scrollableMenuPanel.Controls.SetChildIndex(btnBarcoding, 5);
            scrollableMenuPanel.Controls.SetChildIndex(btnSale, 6);
            scrollableMenuPanel.Controls.SetChildIndex(pnlConfigurationsSection, 7);

            LoadCurrentYearLabel();

        }

        private void ToggleSubModules(object sender, EventArgs e)
        {
            isExpanded = !isExpanded;

            if (isExpanded)
            {
                // Set height based on number of sub-buttons
                pnlSubModules.Height = pnlSubModules.Controls.Count * 35; // 35 is each button height
                pnlSubModules.Visible = true;
            }
            else
            {
                pnlSubModules.Height = 0;
                pnlSubModules.Visible = false;
            }

            Button btn = sender as Button;
            btn.Text = isExpanded ? "  Master ▲" : "  Master ▼";
        }

        private void LoadCurrentYearLabel()
        {
            Label lbl = this.Controls.Find("lblYear", true).FirstOrDefault() as Label;

            if (lbl == null) return;

            lbl.Text = "FY: " + (string.IsNullOrEmpty(GlobalSession.YearName) ? "----" : GlobalSession.YearName);
        }

    }
}
