using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PaymentSystem
{
    internal class InMemoryRepository<T> : IRepostory<T>
    {
        public List<T> Items { get; set; }= new List<T>();
        public void Add(T item)
        {
            Items.Add(item);
        }

        public List<T> GetAll()
        {
            return Items;
        }

        public void Remove(T item)
        {
            Items.Remove(item);
        }
    }
}
