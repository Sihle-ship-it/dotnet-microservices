namespace Catalog.API.Products.CreateProduct;
using MediatR;

public record CreateProductCommand(string Name, List<string> Category, string Description, string ImageFile, decimal Price) : IRequest<CreateProductResult>
public record CreateProductResult(Guid Id);
internal class CreateProductCommandHandler : IRequestHandler<CreateProductResult, CreateProductResult>
{
    public Task<CreateProductResult> Handle(CreateProductResult request, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }
}
