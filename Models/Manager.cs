using Restoran_console_appp.Exceptions;
using Restoran_console_appp.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Restoran_console_appp.Enum;

namespace Restoran_console_appp.Models
{
    public class Manager : IManager
    {
        List<Table> Tables => DataContext.DataContext.Tables;
        List<Manager> Managers => DataContext.DataContext.Managers;
        List<Set> Sets => DataContext.DataContext.Sets;
        List<Reservation> Reservations => DataContext.DataContext.Reservations;
        List<Employee> Employees => DataContext.DataContext.Employees;

        private static int _unicManagerId = 0;
        public int ManagerId { get; set; }
        public string ManagerUsername { get; init; }
        public string ManagerPassword { get; init; }
        public decimal? ManagerSalary { get; set; }
        public Manager(string managerUsername, string managerPassword, decimal? managerSalary)
        {
            ManagerId = ++_unicManagerId;
            ManagerUsername = managerUsername;
            ManagerPassword = managerPassword;
            ManagerSalary = managerSalary;
        }
        public Manager(string managerUsername, string managerPassword)
        {
            ManagerUsername = managerUsername;
            ManagerPassword = managerPassword;
        }
        public Manager Login(string username, string password)
        {
            var manager = Managers.FirstOrDefault(m => m.ManagerUsername == username && m.ManagerPassword == password);

            if (manager is null)
                throw new InvalidInputException("Daxil edilən istifadəçi adı və ya şifrə yanlışdır!");
            return manager;
        }

        public override string ToString()
        {
            return $"ID: {ManagerId}, Managerin adı: {ManagerUsername}, Maaşı: {ManagerSalary} AZN";
        }

        public void AddTable(Table table)
        {

            if(Tables.Any(t=> t.Waiter == table.Waiter))
            {
                throw new WaiterNotFoundException($"{table.Waiter.EmployeeUsername} {table.Waiter.EmployeeSurname} adlı Ofisiant başqa masaya baxır!!!");
            }

            if (Tables.Any(t => t.TableNumber == table.TableNumber))
            {
                throw new TableNotFoundException($"{table.TableNumber} nömrəli masa sistemdə mövcuddur!!!");
            }
            else
            {
                Tables.Add(table);
                Console.WriteLine(table.ToString());
                Console.WriteLine("Masa sistemə əlavə edildi!");
            }
        }

        public List<Table> ListAllEmptyTables()
        {
            return Tables
               .Where(t => t.TableStatus == TableStatus.Available)
               .ToList();
        }

        public List<Table> ListAllTables()
        {
            return Tables.ToList();
        }

        public void AddSet(Set set)
        {
            Sets.Add(set);
            Console.WriteLine($"{set.SetName} adlı set sistemə əlavə olundu!");
            Console.WriteLine();
        }

        public List<Set> ListAllSets()
        {
            return Sets.ToList();
        }

        public void ManagerReservation(Reservation reservation)
        {
            if (Reservations.Any(r => r.ReservedTable.TableNumber == reservation.ReservedTable.TableNumber
                                                && r.ReservationDate == reservation.ReservationDate
                                                 && r.Status == ReservationStatus.Confirmed))
            {
                throw new ReservationException($"{reservation.ReservedTable.TableNumber} nömrəli masa başqa şəxs tərəfindən {reservation.ReservationDate} tarix üçün rezerv edilib!!!");
            }

            if (reservation.Price is null)
                throw new ReservationException("Bu rezervasiyanın qiyməti təyin olunmayıb.");


            Reservations.Add(reservation);
            reservation.Status = ReservationStatus.Confirmed;
            reservation.ReservedTable.TableStatus = TableStatus.Reserved;
            Console.WriteLine("--------------------------------------------------------------------------------------------------------------------");
            Console.WriteLine();
            Console.WriteLine($"Hörmətli {reservation.CustomerManager.ManagerUsername}: {reservation.ReservationDate} tarix üçün rezerviniz sistemə qeyd edildi!");
            Console.WriteLine();
            Console.WriteLine("Masa haqqında məlumat:");
            Console.WriteLine(reservation.ReservedTable.ToString());
            Console.WriteLine();
            Console.WriteLine("Rezerv məlumatı:");
            Console.WriteLine(reservation.ToString());
            Console.WriteLine();
            Console.WriteLine("--------------------------------------------------------------------------------------------------------------------");
            Console.WriteLine();

            Console.Write("Set seçmək istəyirsiniz? (bəli/xeyr): ");
            string cavab = Console.ReadLine().ToLower();
            Console.WriteLine();

            if (cavab == "bəli")
            {
                Console.WriteLine("Mövcud setlər:");
                foreach (var s in Sets)
                    Console.WriteLine(s.ToString());

                Console.Write("Set ID daxil edin: ");
                int id = int.Parse(Console.ReadLine());
                var chosenSet = Sets.FirstOrDefault(x => x.SetId == id);

                if (chosenSet != null)
                {
                    reservation.Price += chosenSet.SetPrice;
                    Console.WriteLine($"{chosenSet.SetName} seçildi. Yeni ümumi qiymət: {reservation.Price} AZN");
                }
            }


            DataContext.DataContext.AdminBalance += reservation.Price;

            return;
        }


        public void ManagerReservationCancel(int? reservationID, DateTime dateTime)
        {
            var reservation = Reservations.FirstOrDefault(r => r.ReservationId == reservationID && r.ReservationDate == dateTime && r.CustomerManager.ManagerId == this.ManagerId);

            if (reservation == null)
                throw new ReservationException($"{dateTime.ToString()} tarixli {reservationID} ID-li rezervasiya tapılmadı yaxud bu rezervasiya sizin adınıza deyil!");

            DataContext.DataContext.AdminBalance -= reservation.Price;
            reservation.Status = ReservationStatus.Cancelled;
            reservation.ReservedTable.TableStatus = TableStatus.Available;
            Reservations.Remove(reservation);
            Console.WriteLine($"Rezervasiya ID {reservationID} uğurla ləğv edildi.");
        }
    }
}
