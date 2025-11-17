using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Restoran_console_appp.Exceptions;
using Restoran_console_appp.DataContext;

namespace Restoran_console_appp.Models
{
    public class Set
    {
        private static int _uniqueSetId = 0;
        public int SetId { get; set; }
        public string SetName { get; set; }
        public List<string> SetItems { get; set; }
        public decimal SetPrice { get; set; }
        public int PersonCountForSet { get; set; }
        public string SetDescription { get; set; }

        public Set(string setName, string setItem, decimal setPrice, int personCountForSet, string setDescription)
        {
            SetId = ++_uniqueSetId;
            SetItems = new List<string>();

            SetName = setName;
            SetPrice = setPrice;
            PersonCountForSet = personCountForSet;
            SetDescription = setDescription;

            ListİtemsAdd(setItem);
        }
     
        //Set daxilindəki İtems listinə add etmə
        void ListİtemsAdd(string setItem)
        {
            if (string.IsNullOrWhiteSpace(setItem))
            {
                throw new SetNotFoundException("Boş dəyər daxil edilə bilməz!!!");
            }

            if (SetItems.Any(s => s.Equals(setItem)))
            {
                throw new SetNotFoundException($"Daxil edilən {setItem} daha əvvəl bu setə əlavə edilib");
            }

            SetItems.Add(setItem);
        }
        public override string ToString()
        {
            string itemsText = SetItems.Count > 0 ? string.Join(", ", SetItems) : "Tərkib yoxdur";
            return
                $"Set ID: {SetId}\n" +
                $"Ad: {SetName}\n" +
                $"Qiymət: {SetPrice} AZN\n" +
                $"Nəfər sayı: {PersonCountForSet}\n" +
                $"Tərkib: {itemsText}\n" +
                $"Açıqlama: {SetDescription}\n";
        }

    }
}


