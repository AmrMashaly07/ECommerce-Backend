using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities.Product
{
    public record Sku
    {
        public string Value { get; }
        private Sku(string value)
        {
            Value = value;
        }
        public static Sku? Create(string value)
        {
            if (string.IsNullOrEmpty(value))
            {
                return null;
            }
            return new Sku(value);
        }
    }
}
