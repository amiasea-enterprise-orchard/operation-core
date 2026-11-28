using Riok.Mapperly.Abstractions;
using ProductEntity = Amiasea.Tannin.Data.Core.Entity.Product;
using ProductContract = Amiasea.Tannin.Contract.Core.Types.Product;

namespace Amiasea.Tannin.Operation.Core.Mapper;

[Mapper]
public static partial class ProductMapper
{
    public static partial ProductContract ToContract(this ProductEntity source);
}