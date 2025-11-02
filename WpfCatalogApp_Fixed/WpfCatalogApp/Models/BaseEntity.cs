using System;

namespace WpfCatalogApp.Models
{
    public abstract class BaseEntity
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public abstract EntityType Type { get; }
        public string Name { get; set; } = string.Empty;
        public string? Field1 { get; set; }
        public string? Field2 { get; set; }
        public int? Year { get; set; }
        public override string ToString() => $"{Type}: {Name}";
    }
}
