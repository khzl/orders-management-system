using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;

namespace OrderManagementSystem.Wpf.Helper
{
    public class RangeObservableCollection<T> : ObservableCollection<T>
    {
        // this method delete and add and send one notifications only in end 
        // ----------- ReplaceRange ----------------------
        public void ReplaceRange(IEnumerable<T> items)
        {
            ArgumentNullException.ThrowIfNull(items);

            // stop wait for notifications 
            Items.Clear();
            foreach(var item in items)
                Items.Add(item);

            OnPropertyChanged(new System.ComponentModel.PropertyChangedEventArgs(nameof(Count)));

            OnPropertyChanged(new System.ComponentModel.PropertyChangedEventArgs("item[]"));
            OnCollectionChanged(new System.Collections.Specialized.NotifyCollectionChangedEventArgs(
                System.Collections.Specialized.NotifyCollectionChangedAction.Reset));
        }

        // ----------- AddRange -----------------------
        public void AddRange(IEnumerable<T> items)
        {
            ArgumentNullException.ThrowIfNull(items);
            var list = items.ToList(); // enumerate once 

            if (list.Count == 0)
                return;

            foreach (var item in list)
                Items.Add(item);

            OnPropertyChanged(new System.ComponentModel.PropertyChangedEventArgs(nameof(Count)));

            OnPropertyChanged(new System.ComponentModel.PropertyChangedEventArgs("Item[]"));
            OnCollectionChanged(new System.Collections.Specialized.NotifyCollectionChangedEventArgs(
                System.Collections.Specialized.NotifyCollectionChangedAction.Reset));
        }

        // ----------- RemoveRange -----------------------
        public void RemoveRange(IEnumerable<T> items)
        {
            ArgumentNullException.ThrowIfNull(items);

            bool anyRemoved = false;
            foreach(var item in items)
            {
                if (Items.Remove(item))
                    anyRemoved = true;
            }
            if (!anyRemoved)
                return;

            OnPropertyChanged(new System.ComponentModel.PropertyChangedEventArgs(nameof(Count)));

            OnPropertyChanged(new System.ComponentModel.PropertyChangedEventArgs("Item[]"));
            OnCollectionChanged(new System.Collections.Specialized.NotifyCollectionChangedEventArgs(
                System.Collections.Specialized.NotifyCollectionChangedAction.Reset));
        }

    }
}
