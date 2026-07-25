using Catalog.API.Models;
using Marten;
using Marten.Schema;

namespace Catalog.API.Data;

public class CatalogInitialData : IInitialData
{
    private static readonly Guid SmartPhoneCategoryId = Guid.Parse("11111111-1111-1111-1111-111111111111");
    private static readonly Guid ElectronicsCategoryId = Guid.Parse("22222222-2222-2222-2222-222222222222");
    private static readonly Guid LaptopCategoryId = Guid.Parse("33333333-3333-3333-3333-333333333333");

    public async Task Populate(IDocumentStore store, CancellationToken cancellation)
    {
        await using var session = store.LightweightSession();

        if (!await session.Query<Category>().AnyAsync(cancellation))
        {
            session.Store<Category>(GetPreconfiguredCategories());
        }

        if (!await session.Query<Product>().AnyAsync(cancellation))
        {
            session.Store<Product>(GetPreconfiguredProducts());
        }

        await session.SaveChangesAsync(cancellation);
    }

    private static IEnumerable<Category> GetPreconfiguredCategories()
    {
        return
        [
            new Category { Id = SmartPhoneCategoryId, Name = "Smart Phone", Slug = "smart-phone", Description = "Mobile phones and smartphones" },
            new Category { Id = ElectronicsCategoryId, Name = "Electronics", Slug = "electronics", Description = "General consumer electronics" },
            new Category { Id = LaptopCategoryId, Name = "Laptop", Slug = "laptop", Description = "Laptops and notebooks" }
        ];
    }

    private static IEnumerable<Product> GetPreconfiguredProducts()
    {
        return
        [
            new Product
            {
                Id = Guid.Parse("5334c996-8457-4cf0-815c-ed2b77c4ff61"),
                Name = "IPhone X",
                Category = ["Smart Phone"],
                CategoryIds = [SmartPhoneCategoryId],
                Description = "This is a sample description for IPhone X",
                ImageFile = "product-1.png",
                ImageUrls = ["https://picsum.photos/seed/iphone-x/600/600"],
                Brand = "Apple",
                Price = 79900.00m
            },
            new Product
            {
                Id = Guid.Parse("c67d6323-e8b1-4bdf-9a75-b0d0d2e7e914"),
                Name = "Samsung 10",
                Category = ["Smart Phone"],
                CategoryIds = [SmartPhoneCategoryId],
                Description = "This is a sample description for Samsung 10",
                ImageFile = "product-2.png",
                ImageUrls = ["https://picsum.photos/seed/samsung-10/600/600"],
                Brand = "Samsung",
                Price = 64900.00m
            },
            new Product
            {
                Id = Guid.NewGuid(),
                Name = "Huawei Plus",
                Category = ["Smart Phone"],
                CategoryIds = [SmartPhoneCategoryId],
                Description = "This is a sample description for Huawei Plus",
                ImageFile = "product-3.png",
                ImageUrls = ["https://picsum.photos/seed/huawei-plus/600/600"],
                Brand = "Huawei",
                Price = 54900.00m
            },
            new Product
            {
                Id = Guid.NewGuid(),
                Name = "Xiaomi Mi 9",
                Category = ["Smart Phone", "Electronics"],
                CategoryIds = [SmartPhoneCategoryId, ElectronicsCategoryId],
                Description = "This is a sample description for Xiaomi Mi 9",
                ImageFile = "product-4.png",
                ImageUrls = ["https://picsum.photos/seed/xiaomi-mi-9/600/600"],
                Brand = "Xiaomi",
                Price = 27999.00m
            },
            new Product
            {
                Id = Guid.NewGuid(),
                Name = "Dell XPS 13",
                Category = ["Laptop", "Electronics"],
                CategoryIds = [LaptopCategoryId, ElectronicsCategoryId],
                Description = "This is a sample description for Dell XPS 13",
                ImageFile = "product-5.png",
                ImageUrls = ["https://picsum.photos/seed/dell-xps-13/600/600"],
                Brand = "Dell",
                Price = 129990.00m
            }
        ];
    }
}
