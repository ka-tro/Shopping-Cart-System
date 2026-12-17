using FsCheck;
using FsCheck.Fluent;
using Shopping_Cart_System.Domain;
using System;

namespace Shopping_Cart_System.Tests.Arbitraries
{
    // Зразки з проєкту лекції: FuelTankGen (залежні значення), VehicleGen (генератор з генератора).
    // Кошик (ShoppingCart) генератора не потребує: створіть new ShoppingCart() у тесті й додайте
    // товари з масиву Product[] — FsCheck побудує масив сам, як Vehicle[] у тестах автопарку.
    public static class ShopArbitraries
    {
        // Непорожній рядок для Id і назви.
        // Підказка: Gen.Choose(1, 10).Select(n => $"P{n}") або Gen.Elements("Apple", "Milk", ...).
        // Невеликий набір Id робить повтори частими — це потрібно для перевірки повторного Add.
        private static Gen<string> NonEmptyAlphaString()
        {
            return Gen.Choose(1, 5).Select(n => $"P{n}");
        }

        // Product: Id і Name — непорожні, Price >= 0 (decimal), напр. Gen.Choose(0, 100_000).Select(c => c / 100m).
        public static Arbitrary<Product> Product()
        {
            var nameGen = Gen.Elements("Apple", "Milk", "Bread", "Coffee", "Cheese");
            var priceGen = Gen.OneOf(
                Gen.Constant(0m),
                Gen.Choose(1, 100_000).Select(c => c / 100m)
            );

            var productGen = from id in NonEmptyAlphaString()
                             from name in nameGen
                             from price in priceGen
                             select new Product(id, name, price);

            return productGen.ToArbitrary();
        }

        // Кількість для конструктора CartItem, Add та Increase: завжди >= 1.
        public static Arbitrary<int> Quantity()
        {
            var quantityGen = Gen.OneOf(
                Gen.Constant(1),
                Gen.Choose(2, 50)
            );

            return quantityGen.ToArbitrary();
        }

        // CartItem = Product + кількість (як VehicleGen будується з FuelTankGen):
        // використайте Product().Generator і Quantity().Generator.
        public static Arbitrary<CartItem> CartItem()
        {
            var cartItemGen = from product in Product().Generator
                              from quantity in Quantity().Generator
                              select new CartItem(product, quantity);

            return cartItemGen.ToArbitrary();
        }
    }
}
