using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Cartify.Vegetables;

namespace Cartify
{
    // Enum
    public enum CategoryType 
    { 
       Vegetables,
       Fruits,
       Foods,
       Drinks,
       Clothes,
       Electronics
    }

    // Abstract Class
    public abstract class Product
    {
        public string Name { get; set; }
        public decimal Price { get; set; }
        public int ID { get; set; }
        public int Quantity { get; set; }
        public CategoryType Category { get; set; }

        // 3. Abstract Method 
        public abstract string GetPrice();  

        public Product() { }
        public Product(string name,decimal price,int id)
        {
            Name = name;
            Price = price;
            ID = id;
            Quantity = 0;
        }
    }
    public class CartItem : Product
    {
       public CartItem() : base() { }

        public override string GetPrice()
        {
            return Price.ToString();
        }
    }


    // 4. Inheritance & Polymorphism
    public class Fruits : Product
    {
        public Fruits(string name, decimal price, int id)
        {
            Name = name; 
            Price = price; 
            ID = id;
            Category = CategoryType.Fruits;
        }

        public override string GetPrice()
        {
            return $"[فاكهة] {Name} - ID : {ID} - السعر: {Price} ج.م";
        }
    }

    public class Vegetables : Product
    {
        public Vegetables(string name, decimal price, int id)
        {
            Name = name;
            Price = price;
            ID = id;
            Category = CategoryType.Vegetables;
        }

        public override string GetPrice()
        {
            return $"[خضروات] {Name} - ID : {ID} - السعر: {Price} ج.م";
        }
    }
        public class Foods : Product
        {
            public Foods(string name, decimal price, int id)
            {
                Name = name;
                Price = price;
                ID = id;
                Category = CategoryType.Foods;
            }

            public override string GetPrice()
            {
                return $"[Food] {Name} - ID : {ID} - السعر: {Price} ج.م";
            }
        }
        public class Drinks : Product
        {
            public Drinks(string name, decimal price, int id)
            {
                Name = name;
                Price = price;
                ID = id;
                Category = CategoryType.Drinks;
            }

            public override string GetPrice()
            {
                return $"[مشروبات] {Name} - ID : {ID} - السعر: {Price} ج.م";
            }
        }
        public class Clothes : Product
        {
            public Clothes(string name, decimal price, int id)
            {
                Name = name;
                Price = price;
                ID = id;
                Category = CategoryType.Clothes;
            }

            public override string GetPrice()
            {
                return $"[ملابس] {Name} - ID : {ID} - السعر: {Price} ج.م";
            }
        }
        public class Electronics: Product
        {
            public Electronics(string name, decimal price, int id)
            {
                Name = name;
                Price = price;
                ID = id;
                Category = CategoryType.Electronics;
            }

            public override string GetPrice()
            {
                return $"[إلكترونيات] {Name} - ID : {ID} - السعر: {Price} ج.م";
            }
        }
        //(MarketManager)
        //AI
        public static class MarketManager
        { 
           // Array of Objects (المخزن الرئيسي)
           public static Product[] AvailableProducts = new Product[]
           {
             new Fruits("Apple",50,101), 
             new Fruits("Bnanna",40,102),
             new Vegetables("Tomato", 40,103),
             new Electronics("AirPhone", 1200, 104),
             new Electronics("Caharg", 500, 105),
             new Foods("Tuna",40,110)
           };
           //Global Cart
           public static List<Product> GlobalCart = new List<Product>();

            // File & Exception Handling
            public static void SaveBill(decimal total)
            {
              String Path = "bill.txt";
                try
                {
                    using (StreamWriter sw = new StreamWriter(Path, true))
                    {
                        sw.WriteLine("==============================");
                        sw.WriteLine($"--- فاتورة {DateTime.Now} ---");
                        sw.WriteLine("المنتجات:");
                        foreach (var item in GlobalCart)
                        {
                          sw.WriteLine($"- {item.Name} : {item.Price} ج.م"); 
                        }
                        sw.WriteLine($" الإجمالي النهائي: {total} ج.م");
                        sw.WriteLine("===============================\n");
                    }
                }
                catch (Exception ex)
                {
                    throw new Exception("حدث خطأ أثناء الوصول للملف: " + ex.Message);
                }
            }
        }
   

}
