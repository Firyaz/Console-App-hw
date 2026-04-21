using System;
using System.Collections.Generic;
using System.Text;

namespace Console_App
{
    public class Manager<T> where T: BaseEntity
    { private List<T>_items = new List<T>();
        public void Add(T entity)
        {
            if (_items.Any(x => x.Id == entity.Id))
            {
                Console.WriteLine($"Error: {entity.Id} ID-li obyekt artig movcuddur!");
                return;
            }
            _items.Add(entity);
            Console.WriteLine($"Ugurlu: Yeni obyekt elave edildi.");
        }
        public void Remove(int id)
        {
            var item = _items.FirstOrDefault(x => x.Id == id);
            if (item == null)
            {
                Console.WriteLine($"Xəta: {id} ID-li obyekt tapilmadi, silmek mumkun deyil.");
                return;
            }
            _items.Remove(item);
            Console.WriteLine($"{id} ID-li obyekt ugurla silindi.");
        }
        public void Update(T entity)
        {
            var index = _items.FindIndex(x => x.Id == entity.Id);
            if (index == -1)
            {
                Console.WriteLine($"Error: Yenilemek istediyiniz {entity.Id} ID-li obyekt tapilmadi.");
                return;
            }
            _items[index] = entity;
            Console.WriteLine($"{entity.Id} ID-li obyekt ugurla yenilendi.");
        }
        public T GetById(int id)
        {
            var item = _items.FirstOrDefault(x => x.Id == id);
            if (item == null)
            {
                Console.WriteLine($"Notification: {id} ID-li obyekt siyahida yoxdur.");
            }
            return item;
        }
        public List<T> GetAll()
        {
            return _items;
        }
    }
}
