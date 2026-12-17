using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Primitive
{
    public class AggregateRoot : Entity
    {
        private readonly List<DomainEvent> _domainEvent = new();
        public IReadOnlyCollection<DomainEvent> GetDomainEvents() => _domainEvent.ToList().AsReadOnly();

        protected AggregateRoot()
        {
        }
        protected void AddDomainEvent(DomainEvent domainEvent)
        {
            _domainEvent.Add(domainEvent);
        }
        public void ClearDomainEvents()
        {
            _domainEvent.Clear();
        }

    }
}
