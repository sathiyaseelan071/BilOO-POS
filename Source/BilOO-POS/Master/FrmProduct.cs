using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Linq;

namespace BilOO_POS
{
    public partial class FrmProduct : Form
    {
        ClsFrmProduct clsFrmProduct = new ClsFrmProduct();
        public FrmProduct()
        {
            InitializeComponent();
        }

        private void BtnExit_Click(object sender, EventArgs e)
        {
            try
            {
                if (Global.mdiBilOOPOS != null)
                    Global.mdiBilOOPOS.CloseForm(this);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "BilOO-POS");
            }
        }

        private void FrmProduct_Load(object sender, EventArgs e)
        {
            try
            {
                this.LoadControls();
                this.ClearEntry();
                this.ClearView();
                this.TxtProductName.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "BilOO-POS");
            }
        }

        private void LoadControls()
        {
            try
            {
                this.clsFrmProduct = new ClsFrmProduct();
                this.clsFrmProduct.GetMasterData();

                FillControls.ComboBoxFill(this.CmbCategoryType, this.clsFrmProduct.CategoryMaster, "Code", "Name", false, "");
                FillControls.ComboBoxFill(this.CmbQtyType, this.clsFrmProduct.QuantityMaster, "Code", "Name", false, "");
                FillControls.ComboBoxFill(this.CmbCBORateMaster, this.clsFrmProduct.YesNoMaster, "Code", "Name", false, "");
                FillControls.ComboBoxFill(this.CmbAllowRateChange, this.clsFrmProduct.YesNoMaster, "Code", "Name", false, "");
                FillControls.ComboBoxFill(this.CmbMaintainStock, this.clsFrmProduct.YesNoMaster, "Code", "Name", true, "");
                FillControls.ComboBoxFill(this.CmbActive, this.clsFrmProduct.YesNoMaster, "Code", "Name", false, "");
                FillControls.ComboBoxFill(this.comboBox2, this.clsFrmProduct.GSTMaster, "GSTCode", "GSTName", false, "");
                FillControls.ComboBoxFill(this.comboBox1, this.clsFrmProduct.BrandMaster, "BrandID", "BrandName", false, "");

                this.textBox1.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
                this.textBox1.AutoCompleteSource = AutoCompleteSource.CustomSource;
                this.textBox1.AutoCompleteCustomSource.Clear();
                foreach (DataRow row in this.clsFrmProduct.HSNMaster.Rows)
                {
                    this.textBox1.AutoCompleteCustomSource.Add(Convert.ToString(row["HSNCode"]));
                }

                FillControls.ComboBoxFill(this.CmbFilterCategoryType, this.clsFrmProduct.CategoryMaster, "Code", "Name", true, "All");
                FillControls.ComboBoxFill(this.CmbFilterQtyType, this.clsFrmProduct.QuantityMaster, "Code", "Name", true, "All");
                FillControls.ComboBoxFill(this.CmbFilterMaintainStock, this.clsFrmProduct.YesNoMaster, "Code", "Name", true, "All");
                FillControls.ComboBoxFill(this.CmbFilterActive, this.clsFrmProduct.YesNoMaster, "Code", "Name", true, "All");
            }
            catch
            {
                throw;
            }
        }

        private void ClearEntry()
        {
            try
            {
                this.TxtProductName.Tag = null;
                this.TxtProductName.Text = string.Empty;
                this.TxtProductTamilName.Text = string.Empty;
                this.TxtProductAlternateName.Text = string.Empty;
                this.CmbCategoryType.SelectedIndex = 0;
                this.CmbQtyType.SelectedIndex = 0;
                this.CmbCBORateMaster.SelectedIndex = 0;
                this.CmbAllowRateChange.SelectedIndex = 1;
                this.TxtBarcode.Text = string.Empty;
                this.TxtBarcodeGrid.Rows.Clear();
                this.textBox1.Text = string.Empty;
                this.comboBox2.SelectedValue = 1;
                this.CmbActive.SelectedIndex = 0;
                this.CmbMaintainStock.SelectedIndex = 0;
                this.ErrorProvider.Clear();
                this.BtnSave.Text = "&Save";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "BilOO-POS");
            }
        }

        private void ClearView()
        {
            try
            {
                this.CmbFilterCategoryType.SelectedIndex = 0;
                this.CmbFilterQtyType.SelectedIndex = 0;
                this.CmbFilterActive.SelectedIndex = 0;
                this.CmbFilterMaintainStock.SelectedIndex = 0;
                this.TxtFilterProduct.Text = string.Empty;

                clsFrmProduct.View();
                DGView.DataSource = clsFrmProduct.ProductMaster.Copy();
                this.SetGridStyle();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "BilOO-POS");
            }
        }

        private void FilterGridData()
        {
            try
            {
                string FilterProduct = TxtFilterProduct.Text;
                int FilterCategoryType = Convert.ToInt32(CmbFilterCategoryType.SelectedValue);
                int FilterQtyType = Convert.ToInt32(CmbFilterQtyType.SelectedValue);
                string? FilterActiveStatus = Convert.ToString(CmbFilterActive.SelectedValue);
                string? FilterMaintainStock = Convert.ToString(CmbFilterMaintainStock.SelectedValue);

                DataTable DtView = new DataTable();
                DtView = clsFrmProduct.ProductMaster.Copy();

                if (FilterCategoryType > 0)
                {
                    if (DtView.AsEnumerable()
                    .Where(x => x.Field<int>(ProductTable.ColumnName.CatCode) == FilterCategoryType).Count() > 0)
                    {
                        DtView = DtView.AsEnumerable()
                            .Where(x => x.Field<int>(ProductTable.ColumnName.CatCode) == FilterCategoryType).CopyToDataTable();
                    }
                    else
                    {
                        DtView = clsFrmProduct.ProductMaster.Clone();
                    }
                }

                if (FilterQtyType > 0)
                {
                    if (DtView.AsEnumerable()
                    .Where(x => x.Field<int>(ProductTable.ColumnName.QtyTypeCode) == FilterQtyType).Count() > 0)
                    {
                        DtView = DtView.AsEnumerable()
                            .Where(x => x.Field<int>(ProductTable.ColumnName.QtyTypeCode) == FilterQtyType).CopyToDataTable();
                    }
                    else
                    {
                        DtView = clsFrmProduct.ProductMaster.Clone();
                    }
                }

                if (!string.IsNullOrEmpty(FilterActiveStatus))
                {
                    if (DtView.AsEnumerable()
                    .Where(x => x.Field<string>(ProductTable.ColumnName.ActiveStatusCode) == FilterActiveStatus).Count() > 0)
                    {
                        DtView = DtView.AsEnumerable()
                            .Where(x => x.Field<string>(ProductTable.ColumnName.ActiveStatusCode) == FilterActiveStatus).CopyToDataTable();
                    }
                    else
                    {
                        DtView = clsFrmProduct.ProductMaster.Clone();
                    }
                }

                if (!string.IsNullOrEmpty(FilterMaintainStock))
                {
                    if (DtView.AsEnumerable()
                    .Where(x => x.Field<string>(ProductTable.ColumnName.MaintainStockCode) == FilterMaintainStock).Count() > 0)
                    {
                        DtView = DtView.AsEnumerable()
                            .Where(x => x.Field<string>(ProductTable.ColumnName.MaintainStockCode) == FilterMaintainStock).CopyToDataTable();
                    }
                    else
                    {
                        DtView = clsFrmProduct.ProductMaster.Clone();
                    }
                }

                if (!string.IsNullOrEmpty(FilterProduct))
                {
                    if (DtView.AsEnumerable()
                    .Where(x => x.Field<string>(ProductTable.ColumnName.Name).ToLower().Contains(FilterProduct.ToLower())
                    || x.Field<string>(ProductTable.ColumnName.AlternativeName).ToLower().Contains(FilterProduct.ToLower())
                    || x.Field<string>(ProductTable.ColumnName.PCodeString) == FilterProduct
                    || x.MatchesBarcode(FilterProduct)
                    ).Count() > 0)
                    {

                        DtView = DtView.AsEnumerable()
                            .Where(x => x.Field<string>(ProductTable.ColumnName.Name).ToLower().Contains(FilterProduct.ToLower())
                            || x.Field<string>(ProductTable.ColumnName.AlternativeName).ToLower().Contains(FilterProduct.ToLower())
                            || x.Field<string>(ProductTable.ColumnName.PCodeString) == FilterProduct
                            || x.MatchesBarcode(FilterProduct)
                            ).CopyToDataTable();

                    }
                    else
                    {
                        DtView = clsFrmProduct.ProductMaster.Clone();
                    }
                }

                DGView.DataSource = DtView;
            }
            catch
            {
                throw;
            }
        }

        private void FrmProduct_Activated(object sender, EventArgs e)
        {
            try
            {
                this.TxtProductName.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "BilOO-POS");
            }
        }

        private void FrmProduct_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.KeyCode == Keys.Enter)
                    SendKeys.Send("{TAB}");

                if (e.Control && e.KeyCode == Keys.G)
                    DGView.Focus();

                if (e.KeyCode == Keys.F1)
                    CmbFilterCategoryType.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "BilOO-POS");
            }
        }


        private void TextBox_Enter(object sender, EventArgs e)
        {
            try
            {
                TextBox TextBox = (TextBox)sender;
                TextBox.BackColor = Color.WhiteSmoke;
                if (TextBox.Text.Length > 0)
                {
                    TextBox.SelectionStart = 0;
                    TextBox.SelectionLength = TextBox.Text.Length;
                }

                if (TextBox.Name == TxtProductTamilName.Name)
                {
                    //SendKeys.Send("%(3)");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "BilOO-POS");
            }
        }

        private void TextBox_Leave(object sender, EventArgs e)
        {
            try
            {
                TextBox TextBox = (TextBox)sender;
                TextBox.BackColor = Color.White;

                if (TextBox.Name == TxtProductTamilName.Name)
                {
                    //SendKeys.Send("%(3)");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "BilOO-POS");
            }
        }

        private void ComboBox_Enter(object sender, EventArgs e)
        {
            try
            {
                ComboBox ComboBox = (ComboBox)sender;
                ComboBox.BackColor = Color.WhiteSmoke;
                //ComboBox.DroppedDown = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "BilOO-POS");
            }
        }

        private void ComboBox_Leave(object sender, EventArgs e)
        {
            try
            {
                ComboBox ComboBox = (ComboBox)sender;
                ComboBox.BackColor = Color.White;
                //ComboBox.DroppedDown = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "BilOO-POS");
            }
        }

        private void Number_KeyPress(object sender, KeyPressEventArgs e)
        {
            try
            {
                if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                {
                    e.Handled = true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "BilOO-POS");
            }
        }

        private void AlphaNumeric_KeyPress(object sender, KeyPressEventArgs e)
        {
            try
            {
                if (!char.IsControl(e.KeyChar) && !char.IsLetterOrDigit(e.KeyChar))
                {
                    e.Handled = true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "BilOO-POS");
            }
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            try
            {
                this.Validation();

                clsFrmProduct.ProductCode = this.TxtProductName.Tag != null ? (int)this.TxtProductName.Tag : 0;
                clsFrmProduct.ProductName = this.TxtProductName.Text.Trim();
                clsFrmProduct.ProductTamilName = this.TxtProductTamilName.Text.Trim();
                clsFrmProduct.ProductAlternateName = this.TxtProductAlternateName.Text.Trim();
                clsFrmProduct.CategoryTypeCode = Convert.ToInt32(this.CmbCategoryType.SelectedValue);
                clsFrmProduct.QuantityTypeCode = Convert.ToInt32(this.CmbQtyType.SelectedValue);
                clsFrmProduct.CalcBasedOnRateMaster = (string)this.CmbCBORateMaster.SelectedValue;
                clsFrmProduct.AllowRateChange = (string)this.CmbAllowRateChange.SelectedValue;
                clsFrmProduct.HSNCode = this.textBox1.Text.Trim();
                clsFrmProduct.GSTCode = Convert.ToInt32(this.comboBox2.SelectedValue);
                clsFrmProduct.BrandID = Convert.ToInt32(this.comboBox1.SelectedValue);
                this.SetProductBarcodes();
                clsFrmProduct.ActiveStatus = (string)this.CmbActive.SelectedValue;

                if (this.CmbMaintainStock.SelectedIndex == 2)
                {
                    clsFrmProduct.MaintainStock = "N";
                }
                else
                {
                    clsFrmProduct.MaintainStock = (string)this.CmbMaintainStock.SelectedValue;

                }

                if (clsFrmProduct.GetProductRecordCount() >= 1)
                {
                    this.ErrorProvider.SetError(this.TxtProductName, "Product Name already exists. Please enter a different name.");
                    this.ErrorProvider.SetError(this.TxtProductTamilName, "Product Name already exists. Please enter a different name.");
                    throw new Exception("Product Name already exists. Please enter a different name.");
                }

                if (BtnSave.Text.ToUpper() == "&SAVE")
                {
                    clsFrmProduct.Save();
                    MessageBox.Show("Saved Successfully...");
                }
                else
                {
                    clsFrmProduct.Update();
                    MessageBox.Show("Update Successfully...");
                }

                this.ClearEntry();
                this.ClearView();
                this.TxtProductName.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "BilOO-POS");
            }
        }

        private void Validation()
        {
            try
            {
                bool IsValid = true;
                this.ErrorProvider.Clear();

                if (string.IsNullOrEmpty(this.TxtProductName.Text.Trim()))
                {
                    this.ErrorProvider.SetError(this.TxtProductName, "Please enter the product name...");
                    IsValid = false;
                }

                if (string.IsNullOrEmpty(this.TxtProductTamilName.Text.Trim()))
                {
                    this.ErrorProvider.SetError(this.TxtProductTamilName, "Please enter the product tamil name...");
                    IsValid = false;
                }

                if (string.IsNullOrEmpty(this.TxtProductAlternateName.Text.Trim()))
                {
                    this.ErrorProvider.SetError(this.TxtProductAlternateName, "Please enter the product alternaive name...");
                    IsValid = false;
                }

                string hsnCode = this.textBox1.Text.Trim();
                if (!string.IsNullOrEmpty(hsnCode) &&
                    (!hsnCode.All(char.IsDigit) ||
                     hsnCode.Length != 4 &&
                     hsnCode.Length != 6 &&
                     hsnCode.Length != 8))
                {
                    this.ErrorProvider.SetError(this.textBox1, "HSN Code must contain 4, 6 or 8 digits.");
                    IsValid = false;
                }

                if (this.CmbCategoryType.SelectedValue == null || this.CmbCategoryType.SelectedValue.ToString() == string.Empty)
                {
                    this.ErrorProvider.SetError(this.CmbCategoryType, "Please select the product category type...");
                    IsValid = false;
                }

                if (this.CmbQtyType.SelectedValue == null || this.CmbQtyType.SelectedValue.ToString() == string.Empty)
                {
                    this.ErrorProvider.SetError(this.CmbQtyType, "Please select the product quantity type...");
                    IsValid = false;
                }

                if (this.CmbCBORateMaster.SelectedValue == null || this.CmbCBORateMaster.SelectedValue.ToString() == string.Empty)
                {
                    this.ErrorProvider.SetError(this.CmbCBORateMaster, "Please select the calculation based rate master...");
                    IsValid = false;
                }

                if (this.CmbMaintainStock.Enabled && (this.CmbMaintainStock.SelectedValue == null || this.CmbMaintainStock.SelectedValue.ToString() == string.Empty))
                {
                    this.ErrorProvider.SetError(this.CmbMaintainStock, "Please select maintain stock...");
                    IsValid = false;
                }

                if (this.CmbActive.SelectedValue == null || this.CmbActive.SelectedValue.ToString() == string.Empty)
                {
                    this.ErrorProvider.SetError(this.CmbActive, "Please select active status...");
                    IsValid = false;
                }

                if (IsValid == false)
                {
                    throw new Exception("Please enter the valid input...");
                }
            }
            catch
            {
                throw;
            }
        }

        private void SetGridStyle()
        {
            try
            {
                DGView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells;

                DGView.Columns[ProductTable.ColumnName.CatCode].Visible = false;
                DGView.Columns[ProductTable.ColumnName.QtyTypeCode].Visible = false;
                DGView.Columns[ProductTable.ColumnName.ActiveStatusCode].Visible = false;
                DGView.Columns[ProductTable.ColumnName.CalcBORMCode].Visible = false;
                DGView.Columns[ProductTable.ColumnName.CreatedBy].Visible = false;
                DGView.Columns[ProductTable.ColumnName.LastUpdatedBy].Visible = false;
                DGView.Columns[ProductTable.ColumnName.CreatedDateTime].Visible = false;
                DGView.Columns[ProductTable.ColumnName.LastUpdatedDateTime].Visible = false;
                DGView.Columns[ProductTable.ColumnName.PCodeString].Visible = false;
                DGView.Columns[ProductTable.ColumnName.SNo].Visible = false;
                DGView.Columns[ProductTable.ColumnName.AllowRateChangeCode].Visible = false;
                DGView.Columns[ProductTable.ColumnName.MaintainStockCode].Visible = false;
                DGView.Columns[ProductTable.ColumnName.GSTCode].Visible = false;
                DGView.Columns[ProductTable.ColumnName.BrandID].Visible = false;

                DGView.Columns[ProductTable.ColumnName.SNo].HeaderText = "SNo";
                DGView.Columns[ProductTable.ColumnName.Name].HeaderText = "Name";
                DGView.Columns[ProductTable.ColumnName.TamilName].HeaderText = "Tamil Name";
                DGView.Columns[ProductTable.ColumnName.AlternativeName].HeaderText = "Alternative Name";
                DGView.Columns[ProductTable.ColumnName.CatName].HeaderText = "Category";
                DGView.Columns[ProductTable.ColumnName.QtyTypeName].HeaderText = "Quantity Type";
                DGView.Columns[ProductTable.ColumnName.CalcBORM].HeaderText = "Calc BORM";
                DGView.Columns[ProductTable.ColumnName.ActiveStatus].HeaderText = "Active";
                DGView.Columns[ProductTable.ColumnName.AllowRateChange].HeaderText = "Allow Rate Change";
                DGView.Columns[ProductTable.ColumnName.MaintainStock].HeaderText = "Maintain Stock";
                DGView.Columns[ProductTable.ColumnName.HSNCode].HeaderText = "HSN Code";
                DGView.Columns[ProductTable.ColumnName.GSTName].HeaderText = "GST Slab";
                DGView.Columns[ProductTable.ColumnName.BrandName].HeaderText = "Brand";

                foreach (DataGridViewColumn DGVColumn in DGView.Columns)
                {
                    if (DGVColumn.Name == ProductTable.ColumnName.Name || DGVColumn.Name == ProductTable.ColumnName.TamilName)
                        DGVColumn.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
                    else
                        DGVColumn.AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells;
                }
            }
            catch
            {
                throw;
            }
        }

        private int DGSelectedRowIndex = 0;
        private void DGView_CellEnter(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                DGSelectedRowIndex = e.RowIndex;
                if (e.RowIndex >= 0)
                {
                    DGView.Rows[e.RowIndex].Selected = true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "BilOO-POS");
            }
        }

        private void HSNCode_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void HSNCode_Leave(object sender, EventArgs e)
        {
            string hsnCode = this.textBox1.Text.Trim();
            if (string.IsNullOrWhiteSpace(hsnCode))
            {
                return;
            }

            DataRow[] rows = this.clsFrmProduct.HSNMaster.Select(
                $"HSNCode = '{hsnCode.Replace("'", "''")}'");
            if (rows.Length > 0 && rows[0]["DefaultGSTCode"] != DBNull.Value)
            {
                this.comboBox2.SelectedValue = Convert.ToInt32(rows[0]["DefaultGSTCode"]);
            }
        }

        private void TxtBarcode_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter && e.KeyCode != Keys.Return)
            {
                return;
            }

            e.Handled = true;
            e.SuppressKeyPress = true;
            AddBarcodeToList(this.TxtBarcode.Text.Trim());
        }

        private void AddBarcodeToList(string barcode)
        {
            if (string.IsNullOrWhiteSpace(barcode))
            {
                this.TxtBarcode.Focus();
                return;
            }

            barcode = barcode.Trim();

            int barcodeColumnIndex = 0;
            if (TxtBarcodeGrid.Rows.Cast<DataGridViewRow>()
                .Any(row => string.Equals(
                    Convert.ToString(row.Cells[barcodeColumnIndex].Value),
                    barcode,
                    StringComparison.OrdinalIgnoreCase)))
            {
                this.TxtBarcode.SelectAll();
                this.TxtBarcode.Focus();
                throw new Exception("Barcode already exists for this product.");
            }

            if (TxtBarcodeGrid.Rows.Count >= 5)
            {
                int oldestRowIndex = TxtBarcodeGrid.Rows.Cast<DataGridViewRow>()
                    .Select((row, index) => new { Row = row, Index = index })
                    .OrderBy(item => Convert.ToDateTime(item.Row.Cells["BarcodeDate"].Value))
                    .First().Index;
                TxtBarcodeGrid.Rows.RemoveAt(oldestRowIndex);
            }

            TxtBarcodeGrid.Rows.Add(barcode, DateTime.Now.ToString("yyyy-MM-dd"));
            TxtBarcode.Text = string.Empty;
            TxtBarcode.Focus();
        }

        private void SetProductBarcodes()
        {
            List<DataGridViewRow> rows = TxtBarcodeGrid.Rows.Cast<DataGridViewRow>().ToList();
            clsFrmProduct.BarCode = rows.Count > 0 ? Convert.ToString(rows[0].Cells[0].Value) : string.Empty;
            clsFrmProduct.BarCode2 = rows.Count > 1 ? Convert.ToString(rows[1].Cells[0].Value) : string.Empty;
            clsFrmProduct.BarCode3 = rows.Count > 2 ? Convert.ToString(rows[2].Cells[0].Value) : string.Empty;
            clsFrmProduct.BarCode4 = rows.Count > 3 ? Convert.ToString(rows[3].Cells[0].Value) : string.Empty;
            clsFrmProduct.BarCode5 = rows.Count > 4 ? Convert.ToString(rows[4].Cells[0].Value) : string.Empty;

            clsFrmProduct.BarCodeDate1 = rows.Count > 0 ? Convert.ToDateTime(rows[0].Cells[1].Value) : (DateTime?)null;
            clsFrmProduct.BarCodeDate2 = rows.Count > 1 ? Convert.ToDateTime(rows[1].Cells[1].Value) : (DateTime?)null;
            clsFrmProduct.BarCodeDate3 = rows.Count > 2 ? Convert.ToDateTime(rows[2].Cells[1].Value) : (DateTime?)null;
            clsFrmProduct.BarCodeDate4 = rows.Count > 3 ? Convert.ToDateTime(rows[3].Cells[1].Value) : (DateTime?)null;
            clsFrmProduct.BarCodeDate5 = rows.Count > 4 ? Convert.ToDateTime(rows[4].Cells[1].Value) : (DateTime?)null;
        }

        private void LoadProductBarcodes(DataRow dataRow)
        {
            TxtBarcodeGrid.Rows.Clear();

            string[] barcodes =
            {
                dataRow.Table.Columns.Contains(ProductTable.ColumnName.BarCode) ? dataRow[ProductTable.ColumnName.BarCode]?.ToString() ?? string.Empty : string.Empty,
                dataRow.Table.Columns.Contains(ProductTable.ColumnName.BarCode2) ? dataRow[ProductTable.ColumnName.BarCode2]?.ToString() ?? string.Empty : string.Empty,
                dataRow.Table.Columns.Contains(ProductTable.ColumnName.BarCode3) ? dataRow[ProductTable.ColumnName.BarCode3]?.ToString() ?? string.Empty : string.Empty,
                dataRow.Table.Columns.Contains(ProductTable.ColumnName.BarCode4) ? dataRow[ProductTable.ColumnName.BarCode4]?.ToString() ?? string.Empty : string.Empty,
                dataRow.Table.Columns.Contains("BarCode5") ? dataRow["BarCode5"]?.ToString() ?? string.Empty : string.Empty
            };

            for (int index = 0; index < barcodes.Length; index++)
            {
                if (string.IsNullOrWhiteSpace(barcodes[index]))
                {
                    continue;
                }

                string dateColumn = $"BarCode{index + 1}Date";
                DateTime barcodeDate = DateTime.Now;
                if (dataRow.Table.Columns.Contains(dateColumn) &&
                    dataRow[dateColumn] != DBNull.Value)
                {
                    barcodeDate = Convert.ToDateTime(dataRow[dateColumn]);
                }

                TxtBarcodeGrid.Rows.Add(barcodes[index], barcodeDate.ToString("yyyy-MM-dd"));
            }
        }

        private void TxtBarcodeGrid_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || TxtBarcodeGrid.Columns[e.ColumnIndex].Name != "DeleteBarcode")
            {
                return;
            }

            TxtBarcodeGrid.Rows.RemoveAt(e.RowIndex);
            TxtBarcodeGrid.Refresh();
        }

        private void BtnEdit_Click(object sender, EventArgs e)
        {
            try
            {
                if (DGView.SelectedRows.Count > 0)
                {
                    int _ProCode = Convert.ToInt32(DGView[ProductTable.ColumnName.Code, DGSelectedRowIndex].Value);

                    if (clsFrmProduct.ProductMaster.AsEnumerable().Where(x => x.Field<int>(ProductTable.ColumnName.Code) == _ProCode).Count() > 0)
                    {
                        DataRow? _DataRow = clsFrmProduct.ProductMaster.AsEnumerable().Where(x => x.Field<int>(ProductTable.ColumnName.Code) == _ProCode).FirstOrDefault();

                        this.TxtProductName.Tag = Convert.ToInt32(_DataRow[ProductTable.ColumnName.Code]);
                        this.TxtProductName.Text = _DataRow[ProductTable.ColumnName.Name].ToString();
                        this.TxtProductTamilName.Text = _DataRow[ProductTable.ColumnName.TamilName].ToString();
                        this.TxtProductAlternateName.Text = _DataRow[ProductTable.ColumnName.AlternativeName].ToString();
                        this.CmbCategoryType.SelectedValue = _DataRow[ProductTable.ColumnName.CatCode].ToString();
                        this.CmbQtyType.SelectedValue = _DataRow[ProductTable.ColumnName.QtyTypeCode].ToString();
                        this.CmbCBORateMaster.SelectedValue = _DataRow[ProductTable.ColumnName.CalcBORMCode].ToString();
                        this.CmbAllowRateChange.SelectedValue = _DataRow[ProductTable.ColumnName.AllowRateChangeCode].ToString();
                        this.LoadProductBarcodes(_DataRow);
                        this.textBox1.Text = _DataRow.Table.Columns.Contains("HSNCode")
                            ? Convert.ToString(_DataRow["HSNCode"])
                            : string.Empty;
                        if (_DataRow.Table.Columns.Contains("GSTCode") &&
                            _DataRow["GSTCode"] != DBNull.Value)
                        {
                            this.comboBox2.SelectedValue = Convert.ToInt32(_DataRow["GSTCode"]);
                        }
                            if (_DataRow.Table.Columns.Contains("BrandID") &&
                                _DataRow["BrandID"] != DBNull.Value)
                            {
                                this.comboBox1.SelectedValue = Convert.ToInt32(_DataRow["BrandID"]);
                            }
                        this.CmbActive.SelectedValue = _DataRow[ProductTable.ColumnName.ActiveStatusCode].ToString();
                        this.CmbMaintainStock.SelectedValue = _DataRow[ProductTable.ColumnName.MaintainStockCode].ToString();

                        BtnSave.Text = "&Update";
                        TxtProductName.Focus();
                    }

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "BilOO-POS");
            }
        }

        private void TxtProductTamilName_Validating(object sender, CancelEventArgs e)
        {
            //SendKeys.Send("%(3)");
        }

        private void BtnCancel_Click(object sender, EventArgs e)
        {
            try
            {
                this.ClearEntry();
                this.TxtProductName.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "BilOO-POS");
            }
        }

        private void TxtFilterProduct_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (clsFrmProduct.ProductMaster.Rows.Count > 0)
                {
                    this.FilterGridData();
                    this.SetGridStyle();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "BilOO-POS");
            }
        }

        private void CmbFilterQtyType_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (clsFrmProduct.ProductMaster.Rows.Count > 0)
                {
                    this.FilterGridData();
                    this.SetGridStyle();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "BilOO-POS");
            }
        }

        private void TxtProductName_TextChanged(object sender, EventArgs e)
        {
            //this.TxtProductAlternateName.Text = this.TxtProductName.Text;
            //this.TxtProductTamilName.Text = this.TxtProductName.Text;
        }

        private void EnableDisable_MaintainStock()
        {
            try
            {
                bool IsEnable = false;

                if ((this.CmbCategoryType.SelectedValue != null && this.CmbCategoryType.SelectedIndex > 2) && //Vegetable, Fruit and Banana
                    this.CmbQtyType.SelectedValue != null && this.CmbQtyType.SelectedIndex == 1 )  //Pieces
                {
                    IsEnable = true;
                }
                else
                {
                    this.CmbMaintainStock.SelectedIndex = -1;
                }

                this.LblMaintainStock.Enabled = IsEnable;
                this.CmbMaintainStock.Enabled = IsEnable;

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "BilOO-POS");
            }
        }

        private void CmbCategoryType_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                this.EnableDisable_MaintainStock();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "BilOO-POS");
            }
        }

        private void CmbQtyType_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                this.EnableDisable_MaintainStock();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "BilOO-POS");
            }
        }

        private void CmbFilterMaintainStock_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (clsFrmProduct.ProductMaster.Rows.Count > 0)
                {
                    this.FilterGridData();
                    this.SetGridStyle();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "BilOO-POS");
            }
        }

        private void CmbMaintainStock_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (this.CmbMaintainStock.SelectedValue != null && this.CmbMaintainStock.SelectedValue.ToString() == "Y")
                {
                }
                else
                {
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "BilOO-POS");
            }

        }
    }

    #region "Struct"

    internal struct ProductTable
    {
        internal struct ColumnName
        {
            internal static string SNo = "SNo";
            internal static string Code = "Code";
            internal static string Name = "Name";
            internal static string TamilName = "TamilName";
            internal static string AlternativeName = "AlternativeName";
            internal static string CatCode = "CatCode";
            internal static string CatName = "CatName";
            internal static string QtyTypeCode = "QtyTypeCode";
            internal static string QtyTypeName = "QtyTypeName";
            internal static string CalcBORMCode = "CalcBORMCode";
            internal static string CalcBORM = "CalcBORM";
            internal static string ActiveStatusCode = "ActiveStatusCode";
            internal static string ActiveStatus = "ActiveStatus";
            internal static string CreatedBy = "CreatedBy";
            internal static string CreatedDateTime = "CreatedDateTime";
            internal static string LastUpdatedBy = "LastUpdatedBy";
            internal static string LastUpdatedDateTime = "LastUpdatedDateTime";
            internal static string PCodeString = "PCodeString";
            internal static string BarCode = "BarCode";
            internal static string AllowRateChangeCode = "AllowRateChangeCode";
            internal static string AllowRateChange = "AllowRateChange";
            internal static string BarCode2 = "BarCode2";
            internal static string BarCode3 = "BarCode3";
            internal static string BarCode4 = "BarCode4";
            internal static string MaintainStockCode = "MaintainStockCode";
            internal static string MaintainStock = "MaintainStock";
            internal static string HSNCode = "HSNCode";
            internal static string GSTCode = "GSTCode";
            internal static string GSTName = "GSTName";
            internal static string BrandID = "BrandID";
            internal static string BrandName = "BrandName";
        }
    }

    #endregion

}
