using WebApplication1.Core.Models;

namespace WebApplication1.Core.Abstractions
{
    public interface IPlaceholderMapper
    {
        Dictionary<string, PlaceholderResult> MapToPlaceholderResults (object dto); 
    }
}