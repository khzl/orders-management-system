using System;
using System.Collections.Generic;
using System.Text;

namespace OrderManagementSystem.Wpf.Helper.Event
{
    // Marker Interface for Customer Events 
    public interface IAppEvent { }

    // Event Container 
    public static class CustomerEvents
    {
        public sealed record CustomerCreatedEvent(int CustomerId) : IAppEvent;

        public sealed record CustomerUpdatedEvent(int CustomerId) : IAppEvent;

        public sealed record CustomerDeletedEvent(int CustomerId) : IAppEvent;

        public sealed record CustomerDeletedAllEvent : IAppEvent;
    }
}
