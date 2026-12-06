using CQRS.MediatR.AutoMapper.Domain.Models.Common;

namespace CQRS.MediatR.AutoMapper.Domain.Models.Entities
{
    public sealed class Product : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int Stock { get; set; }
        public string Description { get; set; }
    }
}
