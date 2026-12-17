using FluentAssertions;
using FsCheck.Fluent;
using FsCheck.Xunit;
using Shopping_Cart_System.Domain;
using Shopping_Cart_System.Tests.Arbitraries;
using FsCheck;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;


namespace Shopping_Cart_System.Tests.Properties
{
    public class CartProperties
    {
        // P2 · Інваріант
        [Property(Arbitrary = new[] { typeof(ShopArbitraries) })]
        public void TotalPrice_is_always_non_negative_and_items_unique_by_id(Product[] products, int quantity)
        {
            var cart = new ShoppingCart();
            foreach (var product in products)
            {
                cart.Add(product, quantity);
            }

            cart.TotalPrice().Should().BeGreaterThanOrEqualTo(0m);
            cart.Items.Should().NotContain(item => item.Quantity < 1);
            cart.Items.Should().HaveCount(products.Select(p => p.Id).Distinct().Count());
        }

        // P4 · Різні шляхи
        [Property(Arbitrary = new[] { typeof(ShopArbitraries) })]
        public void Add_twice_equals_single_Add_with_summed_quantity(Product product, int q1, int q2)
        {
            var cartTwoSteps = new ShoppingCart();
            cartTwoSteps.Add(product, q1);
            cartTwoSteps.Add(product, q2);

            var cartOneStep = new ShoppingCart();
            cartOneStep.Add(product, q1 + q2);

            cartTwoSteps.Items.Should().HaveCount(1);
            cartOneStep.Items.Should().HaveCount(1);
            cartTwoSteps.Items.Single().Quantity.Should().Be(cartOneStep.Items.Single().Quantity);
            cartTwoSteps.TotalPrice().Should().Be(cartOneStep.TotalPrice());
        }

        // P6 · Метаморфічна
        [Property(Arbitrary = new[] { typeof(ShopArbitraries) })]
        public void Doubling_quantity_doubles_TotalPrice(Product[] products, int quantity)
        {
            var singleCart = new ShoppingCart();
            var doubleCart = new ShoppingCart();

            foreach (var product in products)
            {
                singleCart.Add(product, quantity);
                doubleCart.Add(product, quantity * 2);
            }

            doubleCart.TotalPrice().Should().Be(singleCart.TotalPrice() * 2m);
        }

        // P5 · Оракул (з передумовою When)
        [Property(Arbitrary = new[] { typeof(ShopArbitraries) })]
        public Property Remove_existing_product_matches_cart_built_without_it(Product[] products, Product target, int quantity)
        {
            var cartAfterRemove = new ShoppingCart();
            foreach (var product in products)
            {
                cartAfterRemove.Add(product, quantity);
            }

            bool applicable = cartAfterRemove.Items.Any(i => i.Product.Id == target.Id);
            bool ok = true;

            if (applicable)
            {
                var cartWithoutTarget = new ShoppingCart();
                foreach (var product in products.Where(p => p.Id != target.Id))
                {
                    cartWithoutTarget.Add(product, quantity);
                }

                cartAfterRemove.Remove(target.Id);

                ok = cartAfterRemove.Items.All(i => i.Product.Id != target.Id)
                     && cartAfterRemove.Items.Count == cartWithoutTarget.Items.Count
                     && cartAfterRemove.TotalPrice() == cartWithoutTarget.TotalPrice();
            }

            return ok.When(applicable);
        }

        // P8 · Без винятків
        [Property(Arbitrary = new[] { typeof(ShopArbitraries) })]
        public void Remove_missing_product_throws_InvalidOperationException(Product[] products, Product missingProduct, int quantity)
        {
            var cart = new ShoppingCart();
            foreach (var product in products.Where(p => p.Id != missingProduct.Id))
            {
                cart.Add(product, quantity);
            }

            Action act = () => cart.Remove(missingProduct.Id);

            act.Should().Throw<InvalidOperationException>();
        }

        // P8 · Без винятків
        [Property(Arbitrary = new[] { typeof(ShopArbitraries) })]
        public void Decrease_missing_product_throws_InvalidOperationException(Product[] products, Product missingProduct, int quantity, int amount)
        {
            var cart = new ShoppingCart();
            foreach (var product in products.Where(p => p.Id != missingProduct.Id))
            {
                cart.Add(product, quantity);
            }

            Action act = () => cart.Decrease(missingProduct.Id, amount);

            act.Should().Throw<InvalidOperationException>();
        }
    }
}
