namespace Work0004Test;

public class Product
{
    // รหัสสินค้าเป็นตัวอ่านอย่างเดียวหลังจากสร้างเสร็จ
    public string Id { get; }
    
    public string Name { get; set; }
    
    private decimal _price;
    
    // ราคาสินค้าห้ามติดลบ
    public decimal Price
    {
        get { return _price; }
        set { _price = value < 0 ? 0 : value; }
    }
    
    public int Stock { get; set; }

    // Constructor รับค่าเริ่มต้น
    public Product(string id, string name, decimal price, int stock)
    {
        Id = id;
        Name = name;
        // Setting via property to trigger validation
        Price = price;
        Stock = stock;
    }
}
