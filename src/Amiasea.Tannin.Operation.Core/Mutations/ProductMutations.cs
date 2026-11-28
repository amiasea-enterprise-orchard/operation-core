using HotChocolate.Types;
using Wolverine;

using Amiasea.Tannin.Contract.Core.Commands;
using Amiasea.Tannin.Contract.Core.Types;
using ProductEntity = Amiasea.Tannin.Data.Core.Entity.Product;
using Amiasea.Tannin.Operation.Core.Mapper;

namespace Amiasea.Tannin.Operation.Core.Mutations;

[MutationType]
public static partial class ProductMutations
{
  public static async Task<Product> CreateProductAsync(
      string name,
      decimal price,
      IMessageBus bus,
      CancellationToken cancellationToken)
  {
    ArgumentException.ThrowIfNullOrWhiteSpace(name);

    if (price < 0)
    {
      throw new ArgumentOutOfRangeException(
          nameof(price),
          "Product price cannot be negative.");
    }

    // return await bus.InvokeAsync<Product>(
    //     new CreateProductCommand(name, price),
    //     cancellationToken);

    var product = await bus.InvokeAsync<ProductEntity>(
        new CreateProductCommand(name, price),
        cancellationToken);

    return product.ToContract();
  }
}