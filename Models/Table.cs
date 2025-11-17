using Restoran_console_appp.Enum;
using Restoran_console_appp.Exceptions;
using Spectre.Console;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Restoran_console_appp.Models
{
    public class Table
    {
        List<Employee> Employees => DataContext.DataContext.Employees;
        private static int _unicTableID = 0;
        public int TableID { get; set; }
        public int TableNumber { get; set; }
        public int TableCapacity { get; set; }
        public TableStatus TableStatus { get; set; }
        public Employee Waiter { get; set; }
        /// <summary>
        /// Manager üçün stol yaratma ctoru
        /// </summary>
        /// <param name="tableNum"></param>
        /// <param name="tableCapacity"></param>
        public Table(int tableNum, int tableCapacity, Employee waiter)
        {
            TableID = ++_unicTableID;
            TableStatus = TableStatus.Available;
            TableCapacity = tableCapacity;
            TableNumber = tableNum;
            WaiterHaveOrHavent(waiter);
        }
        /// <summary>
        /// İstifadəçi üçün stol seçmə ctoru
        /// </summary>
        /// <param name="tableNum"></param>
        public Table(int tableNum)
        {
            TableStatus = TableStatus.Available;
            TableNumber = tableNum;
        }
        public override string ToString()
        {
            string rezervasiyaStatus = TableStatus == TableStatus.Reserved ? "Rezerv" : "Boş";
            return $"Masanın ID: {TableID}, Nömrəsi: {TableNumber}, Tutumu: {TableCapacity}, Rezervasiya statusu: {rezervasiyaStatus}, Ofisiant: {Waiter.EmployeeUsername} {Waiter.EmployeeSurname}";
        }

        private void WaiterHaveOrHavent(Employee waiter)
        {
            var TableForWaiter = Employees.FirstOrDefault(e=> e.EmployeeUsername == waiter.EmployeeUsername && e.EmployeeSurname == waiter.EmployeeSurname && e.EmployeePosition == EmployeePosition.Ofisiant && waiter.EmployeePosition == EmployeePosition.Ofisiant);

            if( TableForWaiter==null )
            {
                throw new WaiterNotFoundException($"{waiter.EmployeeUsername} {waiter.EmployeeSurname} adlı şəxs Ofisiant olaraq Admin tərəfindən sistemə alınmamışdır!!!");
            }

            Waiter = TableForWaiter;
        }
    }
}
