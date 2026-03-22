namespace Work0004Test;

partial class Form1
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        lblId = new Label();
        txtId = new TextBox();
        lblName = new Label();
        txtName = new TextBox();
        lblPrice = new Label();
        txtPrice = new TextBox();
        lblStock = new Label();
        txtStock = new TextBox();
        btnAdd = new Button();
        dgvProducts = new DataGridView();
        ((System.ComponentModel.ISupportInitialize)dgvProducts).BeginInit();
        SuspendLayout();
        // 
        // lblId
        // 
        lblId.AutoSize = true;
        lblId.Location = new Point(20, 20);
        lblId.Name = "lblId";
        lblId.Size = new Size(58, 15);
        lblId.TabIndex = 0;
        lblId.Text = "รหัสสินค้า";
        // 
        // txtId
        // 
        txtId.Location = new Point(20, 40);
        txtId.Name = "txtId";
        txtId.Size = new Size(150, 23);
        txtId.TabIndex = 1;
        // 
        // lblName
        // 
        lblName.AutoSize = true;
        lblName.Location = new Point(20, 75);
        lblName.Name = "lblName";
        lblName.Size = new Size(51, 15);
        lblName.TabIndex = 2;
        lblName.Text = "ชื่อสินค้า";
        // 
        // txtName
        // 
        txtName.Location = new Point(20, 95);
        txtName.Name = "txtName";
        txtName.Size = new Size(150, 23);
        txtName.TabIndex = 3;
        // 
        // lblPrice
        // 
        lblPrice.AutoSize = true;
        lblPrice.Location = new Point(20, 130);
        lblPrice.Name = "lblPrice";
        lblPrice.Size = new Size(31, 15);
        lblPrice.TabIndex = 4;
        lblPrice.Text = "ราคา";
        // 
        // txtPrice
        // 
        txtPrice.Location = new Point(20, 150);
        txtPrice.Name = "txtPrice";
        txtPrice.Size = new Size(150, 23);
        txtPrice.TabIndex = 5;
        // 
        // lblStock
        // 
        lblStock.AutoSize = true;
        lblStock.Location = new Point(20, 185);
        lblStock.Name = "lblStock";
        lblStock.Size = new Size(39, 15);
        lblStock.TabIndex = 6;
        lblStock.Text = "จำนวน";
        // 
        // txtStock
        // 
        txtStock.Location = new Point(20, 205);
        txtStock.Name = "txtStock";
        txtStock.Size = new Size(150, 23);
        txtStock.TabIndex = 7;
        // 
        // btnAdd
        // 
        btnAdd.Location = new Point(20, 250);
        btnAdd.Name = "btnAdd";
        btnAdd.Size = new Size(150, 30);
        btnAdd.TabIndex = 8;
        btnAdd.Text = "เพิ่มสินค้า";
        btnAdd.UseVisualStyleBackColor = true;
        btnAdd.Click += btnAdd_Click;
        // 
        // dgvProducts
        // 
        dgvProducts.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvProducts.Location = new Point(190, 40);
        dgvProducts.Name = "dgvProducts";
        dgvProducts.Size = new Size(450, 240);
        dgvProducts.TabIndex = 9;
        // 
        // Form1
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(680, 320);
        Controls.Add(dgvProducts);
        Controls.Add(btnAdd);
        Controls.Add(txtStock);
        Controls.Add(lblStock);
        Controls.Add(txtPrice);
        Controls.Add(lblPrice);
        Controls.Add(txtName);
        Controls.Add(lblName);
        Controls.Add(txtId);
        Controls.Add(lblId);
        Name = "Form1";
        Text = "จัดการข้อมูลสินค้า";
        ((System.ComponentModel.ISupportInitialize)dgvProducts).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    private Label lblId;
    private TextBox txtId;
    private Label lblName;
    private TextBox txtName;
    private Label lblPrice;
    private TextBox txtPrice;
    private Label lblStock;
    private TextBox txtStock;
    private Button btnAdd;
    private DataGridView dgvProducts;
}
