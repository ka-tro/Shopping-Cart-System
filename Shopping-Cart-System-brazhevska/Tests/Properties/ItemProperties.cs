using FluentAssertions;
using FsCheck;
using FsCheck.Fluent;
using FsCheck.Xunit;
using Shopping_Cart_System.Domain;
using Shopping_Cart_System.Tests.Arbitraries;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace Shopping_Cart_System.Tests.Properties
{


    public class ItemProperties
    {
        // P1 · Туди й назад
        [Property(Arbitrary = new[] { typeof(ShopArbitraries) })]
        public void Increase_then_Decrease_restores_original_quantity(CartItem item, int delta)
        {
            int originalQuantity = item.Quantity;

            item.Increase(delta);
            item.Decrease(delta);

            item.Quantity.Should().Be(originalQuantity);
        }

        // P2 · Інваріант (з передумовою When)
        [Property(Arbitrary = new[] { typeof(ShopArbitraries) })]
        public Property Decrease_valid_amount_reduces_quantity_and_preserves_invariant(CartItem item, int amount)
        {
            bool applicable = amount < item.Quantity;
            bool ok = true;

            if (applicable)
            {
                int expectedQuantity = item.Quantity - amount;
                item.Decrease(amount);
                ok = item.Quantity == expectedQuantity && item.Quantity >= 1;
            }

            return ok.When(applicable);
        }

        // P8 · Без винятків (перевірка винятку ArgumentException у конструкторі CartItem)
        [Property(Arbitrary = new[] { typeof(ShopArbitraries) })]
        public void Constructor_with_non_positive_quantity_throws_ArgumentException(Product product, NonNegativeInt nonPositiveOffset)
        {
            int invalidQuantity = -nonPositiveOffset.Get;

            Action act = () => new CartItem(product, invalidQuantity);

            act.Should().Throw<ArgumentException>();
        }

        // P8 · Без винятків (перевірка винятку InvalidOperationException у CartItem.Decrease)
        [Property(Arbitrary = new[] { typeof(ShopArbitraries) })]
        public void Decrease_to_zero_or_below_throws_InvalidOperationException(CartItem item, NonNegativeInt extra)
        {
            int invalidAmount = item.Quantity + extra.Get;

            Action act = () => item.Decrease(invalidAmount);

            act.Should().Throw<InvalidOperationException>();
        }
    }

}
