using System.Security.Claims;
using Ecommerce.Catalog.Application.Categories;
using Ecommerce.Catalog.Application.Products;
using Ecommerce.Catalog.Infrastructure.Images;
using MediatR;
using Microsoft.Extensions.Options;

namespace Ecommerce.Catalog.Api;

internal static class CatalogEndpoints
{
    public static IEndpointRouteBuilder MapCatalogEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var catalog = endpoints.MapGroup("/api/catalog");

        catalog.MapGet("/categories", async (ISender sender, CancellationToken cancellationToken) =>
            Results.Ok(await sender.Send(new GetCategoriesQuery(), cancellationToken)));

        catalog.MapGet("/products", async (
            string? search,
            Guid? categoryId,
            decimal? minimumPrice,
            decimal? maximumPrice,
            string? sortBy,
            int? page,
            int? pageSize,
            ClaimsPrincipal user,
            ISender sender,
            CancellationToken cancellationToken) =>
        {
            var query = new SearchProductsQuery(
                search,
                categoryId,
                minimumPrice,
                maximumPrice,
                sortBy ?? "newest",
                page ?? 1,
                pageSize ?? 20,
                user.IsInRole("Admin"));

            return Results.Ok(await sender.Send(query, cancellationToken));
        });

        catalog.MapGet("/products/{productId:guid}", async (
            Guid productId,
            ClaimsPrincipal user,
            ISender sender,
            CancellationToken cancellationToken) =>
            Results.Ok(await sender.Send(
                new GetProductQuery(productId, user.IsInRole("Admin")),
                cancellationToken)));

        var admin = catalog.MapGroup(string.Empty)
            .RequireAuthorization(policy => policy.RequireRole("Admin"));

        admin.MapPost("/categories", async (
            CreateCategoryRequest request,
            ISender sender,
            CancellationToken cancellationToken) =>
        {
            var category = await sender.Send(new CreateCategoryCommand(request.Name), cancellationToken);
            return Results.Created($"/api/catalog/categories/{category.Id}", category);
        });

        admin.MapPost("/products", async (
            CreateProductRequest request,
            ISender sender,
            CancellationToken cancellationToken) =>
        {
            var product = await sender.Send(new CreateProductCommand(
                request.CategoryId,
                request.Sku,
                request.Title,
                request.Description,
                request.Price,
                request.Currency), cancellationToken);
            return Results.Created($"/api/catalog/products/{product.Id}", product);
        });

        admin.MapPut("/products/{productId:guid}", async (
            Guid productId,
            UpdateProductRequest request,
            ISender sender,
            CancellationToken cancellationToken) =>
            Results.Ok(await sender.Send(new UpdateProductCommand(
                productId,
                request.CategoryId,
                request.Title,
                request.Description,
                request.Price,
                request.Currency), cancellationToken)));

        admin.MapPost("/products/{productId:guid}/publish", async (
            Guid productId,
            ISender sender,
            CancellationToken cancellationToken) =>
            Results.Ok(await sender.Send(new PublishProductCommand(productId), cancellationToken)));

        admin.MapPost("/products/{productId:guid}/archive", async (
            Guid productId,
            ISender sender,
            CancellationToken cancellationToken) =>
            Results.Ok(await sender.Send(new ArchiveProductCommand(productId), cancellationToken)));

        admin.MapPost("/products/{productId:guid}/restore", async (
            Guid productId,
            ISender sender,
            CancellationToken cancellationToken) =>
            Results.Ok(await sender.Send(new RestoreProductCommand(productId), cancellationToken)));

        admin.MapDelete("/products/{productId:guid}", async (
            Guid productId,
            ISender sender,
            CancellationToken cancellationToken) =>
        {
            await sender.Send(new DeleteProductCommand(productId), cancellationToken);
            return Results.NoContent();
        });

        admin.MapPost("/products/{productId:guid}/images", async (
            Guid productId,
            IFormFile file,
            string? altText,
            IOptions<ImageStorageOptions> storageOptions,
            ISender sender,
            CancellationToken cancellationToken) =>
        {
            if (file.Length == 0 || file.Length > storageOptions.Value.MaximumFileSizeBytes)
            {
                return Results.BadRequest(new { error = "Image size must be between 1 byte and 5 MB." });
            }

            await using var stream = file.OpenReadStream();
            var image = await sender.Send(new UploadProductImageCommand(
                productId,
                stream,
                file.FileName,
                file.ContentType,
                altText ?? string.Empty), cancellationToken);
            return Results.Created(image.Url, image);
        }).DisableAntiforgery();

        admin.MapDelete("/products/{productId:guid}/images/{imageId:guid}", async (
            Guid productId,
            Guid imageId,
            ISender sender,
            CancellationToken cancellationToken) =>
        {
            await sender.Send(new RemoveProductImageCommand(productId, imageId), cancellationToken);
            return Results.NoContent();
        });

        return endpoints;
    }

    private sealed record CreateCategoryRequest(string Name);
    private sealed record CreateProductRequest(
        Guid CategoryId,
        string Sku,
        string Title,
        string Description,
        decimal Price,
        string Currency);
    private sealed record UpdateProductRequest(
        Guid CategoryId,
        string Title,
        string Description,
        decimal Price,
        string Currency);
}
