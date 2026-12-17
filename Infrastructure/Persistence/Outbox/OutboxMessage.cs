using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Persistence.Outbox
{
    public class OutboxMessage
    {
        public int Id { get; set; }
        public string Type { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public DateTime? OccurredOnUtc { get; set; }
        public DateTime? ProcessedOnUtc { get; set; }
        public string? Error { get; set; }


    }
}
