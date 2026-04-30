using System;
using System.Collections.Generic;

namespace RestaurantOOP
{
    //  التجريد واجهة عامة لكل الأصناف
    public interface IMenuItem
    {
        void ShowDetails();
    }

    //  التجريد صنف مجرد يقوم بتنفيذ الواجهة
    public abstract class MenuItem : IMenuItem
    {
        //  التغليف
        private int id;
        private string name;
        private double price;
        public int Id => id;

        public string Name
        {
            get => name;
            set
            {
                if (!Validator.IsValidName(value))
                    throw new ArgumentException("Invalid item name");
                name = value;
            }
        }

        public double Price
        {
            get => price;
            set
            {
                if (!Validator.IsValidPrice(value))
                    throw new ArgumentException("Invalid price");
                price = value;
            }
        }

        public MenuItem(int id, string name, double price)
        {
            this.id = id;
            Name = name;
            Price = price;
        }

        public abstract void ShowDetails();
    }

    //  الوراثة صنف يمثل وجبة
    public class Meal : MenuItem
    {
        public Meal(int id, string name, double price)
            : base(id, name, price) { }

        public override void ShowDetails()
        {
            Console.WriteLine($"[Meal] {Name} - {Price} SYP (ID: {Id})");
        }
    }

    //  الوراثة صنف يمثل مشروب
    public class Drink : MenuItem
    {
        public Drink(int id, string name, double price)
            : base(id, name, price) { }

        public override void ShowDetails()
        {
            Console.WriteLine($"[Drink] {Name} - {Price} SYP (ID: {Id})");
        }
    }

    //  الوراثة صنف يمثل حلوى
    public class Dessert : MenuItem
    {
        public Dessert(int id, string name, double price)
            : base(id, name, price) { }

        public override void ShowDetails()
        {
            Console.WriteLine($"[Dessert] {Name} - {Price} SYP (ID: {Id})");
        }
    }

    //  تعدد الأشكال قائمة تحتوي أصناف مختلفة تشترك بنفس الواجهة
    public class Menu
    {
        private List<MenuItem> items = new List<MenuItem>();

        public void AddItem(MenuItem item)
        {
            items.Add(item);
        }

        public void ShowMenu()
        {
            Console.WriteLine("=================== Restaurant Menu ===================");
            foreach (var item in items)
            {
                item.ShowDetails();
            }
            Console.WriteLine("=======================================================");
        }

        public MenuItem GetItemById(int id)
        {
            foreach (var item in items)
            {
                if (item.Id == id)
                    return item;
            }
            return null;
        }
    }

    //  المفوض والأحداث لتنبيه عند انخفاض المخزون
    public delegate void StockLowHandler(string itemName, int quantity);

    public class StockManager
    {
        private Dictionary<string, int> stock = new Dictionary<string, int>();

        public event StockLowHandler OnStockLow;

        public void AddStock(string itemName, int quantity)
        {
            if (!stock.ContainsKey(itemName))
                stock[itemName] = 0;

            stock[itemName] += quantity;
        }

        public void UseItem(string itemName, int quantity)
        {
            if (!stock.ContainsKey(itemName))
            {
                Console.WriteLine($"No stock available for: {itemName}");
                return;
            }

            stock[itemName] -= quantity;
            Console.WriteLine($"Used {quantity} of {itemName}. Remaining: {stock[itemName]}");

            if (stock[itemName] < 5)
            {
                OnStockLow?.Invoke(itemName, stock[itemName]);
            }
        }
    }

    // صنف ثابت مسؤول عن التحقق من صحة البيانات
    public static class Validator
    {
        public static bool IsValidName(string name) => !string.IsNullOrWhiteSpace(name) && name.Length >= 3;
        public static bool IsValidPrice(double price) => price > 0;
    }

    // صنف الطلب يحتوي الأصناف المختارة وحساب السعر الإجمالي
    public class Order
    {
        private static int nextOrderId = 1;

        public int OrderId { get; }
        public List<MenuItem> Items { get; } = new List<MenuItem>();
        public double TotalPrice { get; private set; }

        public Order()
        {
            OrderId = nextOrderId++;
            Restaurant.TotalOrders++;
        }

        public void AddItem(MenuItem item)
        {
            Items.Add(item);
            TotalPrice += item.Price;
        }

        public void ShowOrder()
        {
            Console.WriteLine($"\n=======*********** Order #{OrderId} **********===");
            foreach (var item in Items)
            {
                item.ShowDetails();
            }
            Console.WriteLine($"Total: {TotalPrice} SYP");
            Console.WriteLine("=======================================================\n");
        }
    }

    //  خاصية ثابتة عدد الطلبات الكلي في المطعم
    public class Restaurant
    {
        public static int TotalOrders { get; set; } = 0;

        public Menu Menu { get; } = new Menu();
        public StockManager Stock { get; } = new StockManager();

        public Restaurant()
        {
            Stock.OnStockLow += HandleLowStock;
        }

        private void HandleLowStock(string itemName, int quantity)
        {
            Console.WriteLine($"Warning: Low stock for {itemName}. Remaining: {quantity}");
        }
    }

    // البرنامج الرئيسي نقطة البداية للتشغيل
    class Program
    {
        static void Main(string[] args)
        {
            Restaurant restaurant = new Restaurant();

            //اضافة أصناف إلى القائمة
            restaurant.Menu.AddItem(new Meal(1, "Chicken Shawarma", 15000));
            restaurant.Menu.AddItem(new Meal(2, "Beef Burger", 20000));
            restaurant.Menu.AddItem(new Drink(3, "Orange Juice", 8000));
            restaurant.Menu.AddItem(new Dessert(4, "Chocolate Cake", 12000));

            // إعداد المخزون
            restaurant.Stock.AddStock("Chicken Shawarma", 10);
            restaurant.Stock.AddStock("Beef Burger", 6);
            restaurant.Stock.AddStock("Orange Juice", 4);
            restaurant.Stock.AddStock("Chocolate Cake", 3);

            // عرض القائمة
            restaurant.Menu.ShowMenu();

            // إنشاء طلب
            Order order1 = new Order();
            var item1 = restaurant.Menu.GetItemById(1);
            var item2 = restaurant.Menu.GetItemById(3);

            if (item1 != null) order1.AddItem(item1);
            if (item2 != null) order1.AddItem(item2);

            // استخدام المخزون
            restaurant.Stock.UseItem("Chicken Shawarma", 2);
            restaurant.Stock.UseItem("Orange Juice", 2);

            // عرض الطلب
            order1.ShowOrder();

            Console.WriteLine($"Total restaurant orders: {Restaurant.TotalOrders}");
            Console.WriteLine("Welcome to our restaurant! We are happy to serve you.");
            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}
