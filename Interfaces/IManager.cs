using Restoran_console_appp.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Restoran_console_appp.Interfaces
{
    public interface IManager
    {
        public Manager Login(string username, string password);
        public void AddTable(Table table);
        public List<Table> ListAllEmptyTables();
        public List<Table> ListAllTables();
        public void AddSet(Set set);
        public List<Set> ListAllSets();
        public void ManagerReservation(Reservation reservation);
        public void ManagerReservationCancel(int? reservationID, DateTime datetime);
    }
}
