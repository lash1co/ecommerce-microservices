namespace Ecommerce.Review.Application.Common;
public sealed class ReviewNotAllowedException(string message) : Exception(message);
