using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.Processor.RulesEngine.Extensions
{
    //This is duplicate code which is already defined in Common library.  But this is defined again to keep the library independent of MaxSurvey
    public static class ObservableCollectionExtension
    {
        public static int RemoveAll<T>(this ObservableCollection<T> destinationCollection, Func<T, bool> condition)
        {
            var itemsToRemove = destinationCollection.Where(condition).ToList();
            foreach (var itemToRemove in itemsToRemove)
            {
                destinationCollection.Remove(itemToRemove);
            }
            return itemsToRemove.Count;
        }

        public static void AddRange<T>(this ObservableCollection<T> destinationCollection, IEnumerable<T> sourceCollection)
        {
            if (sourceCollection == null)
            {
                throw new ArgumentNullException("collection");
            }

            foreach (var item in sourceCollection)
            {
                destinationCollection.Add(item);
            }
        }
    }
}
