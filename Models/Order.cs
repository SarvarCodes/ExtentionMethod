using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

public class Order // oddiy class
{
    public int Id { get; set; }
    public decimal Total { get; set; }
    public string Status { get; set; } = "";
}

static class OrderExtensions //extention metod
{
    // Buyurtma Paid ekanligini tekshirish
    public static bool IsPaid(this Order order)
    {
        return order.Status == "Paid";
    }

    // zakaz 1 mln kattaligini tekwiradi
    public static bool IsLarge(this Order order)
    {
        return order.Total >= 1000000;
    }

    // Summani formatirovkalaw
    public static string FormatTotal(this decimal total)
    {
        return total.ToString("N0",
            CultureInfo.GetCultureInfo("ru-RU")) + " so'm";
    }

    // Faqat Paid buyurtmalar puli
    public static decimal PaidTotal(this List<Order> orders)
    {
        decimal sum = 0;

        foreach (Order order in orders)
        {
            if (order.IsPaid())
            {
                sum += order.Total;
            }
        }

        return sum;
    }

    // Faqat Paid buyurtmalar
    public static List<Order> OnlyPaid(this List<Order> orders)
    {
        List<Order> result = new List<Order>();

        foreach (Order order in orders)
        {
            if (order.IsPaid())
            {
                result.Add(order);
            }
        }

        return result;
    }

    // Kotta buyurtma
    public static List<Order> LargeOrders(this List<Order> orders)
    {
        List<Order> result = new List<Order>();

        foreach (Order order in orders)
        {
            if (order.IsLarge())
            {
                result.Add(order);
            }
        }

        return result;
    }
}