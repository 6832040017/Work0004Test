using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows.Forms;

namespace Work0004Test;

public partial class Form1 : Form
{
    private List<Product> products = new List<Product>();
    private BindingList<Product> bindingList;

    public Form1()
    {
        InitializeComponent();
        
        // We use BindingList wrapper around our generic List to have UI update automatically
        bindingList = new BindingList<Product>(products);
        dgvProducts.DataSource = bindingList;
    }

    private void btnAdd_Click(object sender, EventArgs e)
    {
        string id = txtId.Text.Trim();
        string name = txtName.Text.Trim();

        if (string.IsNullOrEmpty(id) || string.IsNullOrEmpty(name))
        {
            MessageBox.Show("กรุณากรอกรหัสและชื่อสินค้าให้ครบถ้วน", "ข้อมูลไม่ครบ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (!decimal.TryParse(txtPrice.Text, out decimal price))
        {
            MessageBox.Show("ราคาสินค้าต้องเป็นตัวเลข", "รูปแบบราคาผิด", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (!int.TryParse(txtStock.Text, out int stock))
        {
            MessageBox.Show("จำนวนสินค้าต้องเป็นตัวเลขจำนวนเต็ม", "รูปแบบจำนวนผิด", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        Product newProduct = new Product(id, name, price, stock);
        
        // It adds to both the bindingList wrapper and underlying products list
        bindingList.Add(newProduct);

        if (price < 0)
        {
            MessageBox.Show("ราคาสินค้าที่ใส่มีค่าติดลบ ระบบได้ปรับราคาให้เป็น 0 ให้ถูกต้องตามเงื่อนไขแล้ว!", "ราคาสินค้าติดลบ", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        txtId.Clear();
        txtName.Clear();
        txtPrice.Clear();
        txtStock.Clear();
        txtId.Focus();
    }
}
