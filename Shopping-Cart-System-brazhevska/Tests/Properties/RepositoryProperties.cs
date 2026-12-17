using FluentAssertions;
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


    public class RepositoryProperties
    {
        // P5 · Оракул
        [Property(Arbitrary = new[] { typeof(ShopArbitraries) })]
        public void SaveCart_via_service_matches_direct_repository_Save(Product[] products, int quantity)
        {
            var cart = new ShoppingCart();
            foreach (var product in products)
            {
                cart.Add(product, quantity);
            }

            var repoViaService = new InMemoryCartRepository();
            var service = new CartService(repoViaService);
            service.SaveCart(Copy(cart));

            var directRepo = new InMemoryCartRepository();
            directRepo.Save(Copy(cart));

            repoViaService.All().Should().BeEquivalentTo(directRepo.All());
        }

        private static ShoppingCart Copy(ShoppingCart source)
        {
            var copy = new ShoppingCart();
            foreach (var item in source.Items)
            {
                copy.Add(item.Product, item.Quantity);
            }
            return copy;
        }

        // P7 · Легко перевірити
        [Property(Arbitrary = new[] { typeof(ShopArbitraries) })]
        public void Saved_carts_count_equals_number_of_SaveCart_calls(Product[] products, int quantity)
        {
            var repo = new InMemoryCartRepository();
            var service = new CartService(repo);

            foreach (var product in products)
            {
                var cart = new ShoppingCart();
                cart.Add(product, quantity);
                service.SaveCart(cart);
            }

            repo.All().Should().HaveCount(products.Length);
        }

    }

}
