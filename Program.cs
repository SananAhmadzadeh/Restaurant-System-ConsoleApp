//global using Spectre;
using Restoran_console_appp.DataContext;
using Restoran_console_appp.Enum;
using Restoran_console_appp.Exceptions;
using Restoran_console_appp.Interfaces;
using Restoran_console_appp.Models;
using System.Globalization;
using System.Reflection.Metadata;
using System.Text;
using System.Xml.Linq;
using Restoran_console_appp.Helpers;

public class Program
{
    //Main Menu
    public static void Main(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;

        Console.SetOut(new CustomColorWriter(Console.Out, isErrorWriter: false));
        Console.SetError(new CustomColorWriter(Console.Error, isErrorWriter: true));

        Console.BackgroundColor = ConsoleColor.Black;
        Console.Clear();

       

        Console.WriteLine("      ===Restorant Sistemi=== ");
        Console.WriteLine("------------------------------------");
        Console.WriteLine();

        while (true)
        {
            Console.WriteLine("1. Admin panel");
            Console.WriteLine("2. Manager panel");
            Console.WriteLine("3. User panel");
            Console.WriteLine("4. User Registration");
            Console.WriteLine("0. Sistemdən çıxış");
            Console.WriteLine();
            Console.Write("Seçim edin: ");
            string choice = Console.ReadLine();
            Console.WriteLine();

            switch (choice)
            {
                case "1":
                    AdminPanel();
                    break;
                case "2":
                    ManagerPanel();
                    break;
                case "3":
                    UserPanel();
                    break;
                case "4":
                    UserRegistration();
                    break;
                case "0":
                    Console.WriteLine("Restoran sisitemindən çıxış edilir....");
                    return;
                default:
                    Console.WriteLine("Düzgün seçim edilməmişdir!!!");
                    Console.WriteLine();
                    break;
            }
        }

    }
    //Admin Panel
    public static void AdminPanel()
    {
        Console.WriteLine("      ***Admin Panel***      ");
        Console.WriteLine("------------------------------------");
        Console.WriteLine();
        Admin admin = new Admin();

        try
        {
            Console.Write("Admin adı: ");
            string adminName = Console.ReadLine();
            Console.Write("Admin şifrəsi: ");
            string adminPassword = Console.ReadLine();

            admin.Login(adminName, adminPassword);
        }
        catch (InvalidInputException ex)
        {
            Console.WriteLine(ex.Message);
            Console.WriteLine();
            return;
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }

        Console.WriteLine();

        while (true)
        {
            Console.WriteLine("1. Manager əlavə etmək");
            Console.WriteLine("2. Manager silmək");
            Console.WriteLine("3. Manager'lərin siyahısı");
            Console.WriteLine("4. İşçi (Employee) əlavə etmək");
            Console.WriteLine("5. İşçini (Employee) sistemdən silmək");
            Console.WriteLine("6. İşçilərin siyahısı");
            Console.WriteLine("7. Adminin balansında olan məbləğ");
            Console.WriteLine("8. Masaların siyahısı");
            Console.WriteLine("9. Boş masaların siyahısı");
            Console.WriteLine("10. Adminin özü üçün rezervasiya etməsi");
            Console.WriteLine("11. Adminin rezervasiyasını ləvğ etməsi");
            Console.WriteLine("12. Sistemdə qeydiyyatda olan istifadəçilərin siyahısı");
            Console.WriteLine("13. Qeydiyyatda olan istifadəçini silmək");
            Console.WriteLine("0. Admin paneldən çıxış");
            Console.WriteLine();
            Console.Write("Seçim edin: ");
            string choice = Console.ReadLine();
            Console.WriteLine();
            switch (choice)
            {
                case "1":
                    try
                    {
                        Console.Write("Managerin adını daxil edin: ");
                        string managerName = Console.ReadLine();
                        Console.Write("Managerin paneldə istifadə edəcəyi şifrəsini daxil edin: ");
                        string managerPassword = Console.ReadLine();
                        Console.Write("Managerin maaşı: ");
                        decimal managerSalary = Convert.ToDecimal(Console.ReadLine());
                        admin.AddManager(new Manager(managerName, managerPassword, managerSalary));
                        Console.WriteLine();
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine(ex.Message);
                        Console.WriteLine();
                    }
                    break;
                case "2":
                    try
                    {
                        if (DataContext.Managers.Count == 0)
                            throw new InvalidInputException("Ümumiyyətlə sistemə manager əlavə edilməyib!!!");

                        Console.Write("Managerin adını daxil edin: ");
                        string _managerName = Console.ReadLine();
                        admin.RemoveManager(_managerName);
                        Console.WriteLine();
                    }
                    catch (InvalidInputException ex)
                    {
                        Console.WriteLine(ex.Message);
                        Console.WriteLine();
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine(ex.Message);
                    }
                    break;

                case "3":
                    try
                    {
                        admin.ShowAllManager();
                        Console.WriteLine();
                    }
                    catch (InvalidInputException ex)
                    {
                        Console.WriteLine(ex.Message);
                        Console.WriteLine();
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine(ex.Message);
                    }
                    break;
                case "4":
                    try
                    {
                        Console.Write("İşçinin adı: ");
                        string employeeName = Console.ReadLine();
                        Console.Write("Soyadı: ");
                        string employeeSurname = Console.ReadLine();
                        Console.Write("Yaşı: ");
                        int employeeAge = int.Parse(Console.ReadLine());
                        Console.WriteLine(@"
İşçinin peşəsi: 
1.Ofisiant,
2.Kassir,
3.Aşpaz,
4.Köməkçi_Aşpaz,
5.Qab_Yuyan,
6.Çörəkçi,
7.Barista,
8.Barmen,
9.Təmizlik_İşçisi,
10.Çatdırılma_Kuryeri"
);
                        Console.Write("Seçim edin: ");
                        EmployeePosition employeePosition = Console.ReadLine() switch
                        {
                            "1" => EmployeePosition.Ofisiant,
                            "2" => EmployeePosition.Kassir,
                            "3" => EmployeePosition.Aşpaz,
                            "4" => EmployeePosition.Köməkçi_Aşpaz,
                            "5" => EmployeePosition.Qab_Yuyan,
                            "6" => EmployeePosition.Çörəkçi,
                            "7" => EmployeePosition.Barista,
                            "8" => EmployeePosition.Barmen,
                            "9" => EmployeePosition.Təmizlik_İşçisi,
                            "10" => EmployeePosition.Çatdırılma_Kuryeri,
                            _ => throw new InvalidInputException("Doğru seçim edilməmişdir!!!")
                        };

                        Console.Write("Mail adresi: ");
                        string adress = Console.ReadLine();
                        Console.Write("Telefon nömrəsi: ");
                        string employeePhoneNumber = Console.ReadLine();
                        Console.Write("Maaşı: ");
                        decimal employeeSalary = decimal.Parse(Console.ReadLine());
                        admin.AddEmployee(new Employee(employeeName, employeeSurname, employeeAge, employeePosition, new System.Net.Mail.MailAddress(adress), employeePhoneNumber, employeeSalary));
                        Console.WriteLine();
                    }
                    catch (InvalidInputException ex)
                    {
                        Console.WriteLine(ex.Message);
                        Console.WriteLine();
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine(ex.Message);
                    }
                    break;
                case "5":
                    try
                    {
                        if (DataContext.Employees.Count == 0)
                        {
                            throw new InvalidInputException("Ümumiyyətlə sistemə işçi əlavə edilməyib!!!");
                        }


                        Console.Write("İşçinin adını daxil edin: ");
                        string _employeeName = Console.ReadLine();
                        Console.Write("İşçinin ID daxil edin: ");
                        int _employeeID = int.Parse(Console.ReadLine());
                        admin.RemoveEmployee(_employeeID, _employeeName);
                        Console.WriteLine();
                    }
                    catch (InvalidInputException ex)
                    {
                        Console.WriteLine(ex.Message);
                        Console.WriteLine();
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine(ex.Message);
                    }
                    break;
                case "6":
                    try
                    {
                        admin.ShowAllEmployee();
                        Console.WriteLine();
                    }
                    catch (InvalidInputException ex)
                    {
                        Console.WriteLine(ex.Message);
                        Console.WriteLine();
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine(ex.Message);
                        Console.WriteLine();
                    }
                    break;
                case "7":
                    admin.ShowAdminBalance();
                    Console.WriteLine();
                    break;
                case "8":
                    try
                    {
                        if (DataContext.Tables.Count == 0)
                        {
                            throw new TableNotFoundException("Sistemə manager tərəfindən hələki masa əlavə edilməyib");
                        }
                        Console.WriteLine("Sistemdə olan bütün masalar:");
                        Console.WriteLine();
                        foreach (var item in admin.ListAllTables())
                        {
                            Console.WriteLine(item.ToString());
                        }
                        Console.WriteLine();
                    }
                    catch (TableNotFoundException ex)
                    {
                        Console.WriteLine(ex.Message);
                        Console.WriteLine();
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine(ex.Message);
                        Console.WriteLine();
                    }
                    break;
                case "9":
                    try
                    {
                        if (DataContext.Tables.Count == 0)
                        {
                            throw new TableNotFoundException("Sistemə manager tərəfindən hələki masa əlavə edilməyib");
                        }

                        Console.WriteLine("Sistemdə olan bütün boş masalar:");
                        Console.WriteLine();
                        foreach (var item in admin.ListAllEmptyTables())
                        {
                            Console.WriteLine(item.ToString());
                        }
                        Console.WriteLine();
                    }
                    catch (TableNotFoundException ex)
                    {
                        Console.WriteLine(ex.Message);
                        Console.WriteLine();
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine(ex.Message);
                        Console.WriteLine();
                    }
                    break;
                case "10":
                    try
                    {
                        if (DataContext.Tables.Count == 0)
                        {
                            throw new TableNotFoundException("Hal hazırda restoranda stol yoxdur. Stol Manager tərəfindən aktiv edildikdən sonra rezerv edə bilərsiniz!!!");
                        }


                        Console.Write("Masanın nömrəsi: ");
                        int tableNum = int.Parse(Console.ReadLine());
                        Table table = DataContext.Tables.FirstOrDefault(t => t.TableNumber == tableNum);

                        if (table == null)
                        {
                            throw new TableNotFoundException($"Masa {tableNum} mövcud deyil!");
                        }
                        Console.WriteLine("Rezervasiya tarixini daxil edin");
                        Console.Write("İl: "); int year = int.Parse(Console.ReadLine());
                        Console.Write("Ay: "); int month = int.Parse(Console.ReadLine());
                        Console.Write("Gün: "); int day = int.Parse(Console.ReadLine());
                        Console.Write("Saat: "); int hour = int.Parse(Console.ReadLine());
                        Console.Write("Dəqiqə: "); int minute = int.Parse(Console.ReadLine());
                        int second = 00;
                        DateTime date = new DateTime(year, month, day, hour, minute, second);

                        Console.WriteLine();
                        admin.ReservationForAdmin(new Reservation(admin, table, date));
                        Console.WriteLine();
                    }
                    catch (InvalidInputException ex)
                    {
                        Console.WriteLine(ex.Message);
                        Console.WriteLine();
                    }
                    catch (TableNotFoundException ex)
                    {
                        Console.WriteLine(ex.Message);
                        Console.WriteLine();
                    }
                    catch (ReservationException ex)
                    {
                        Console.WriteLine(ex.Message);
                        Console.WriteLine();
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine(ex.Message);
                        Console.WriteLine();
                    }
                    break;
                case "11":
                    try
                    {
                        Console.Write("Ləvğ ediləcək olan rezervasiyanın ID daxil edin: ");
                        int reservationID = int.Parse(Console.ReadLine());
                        Console.WriteLine("Rezervasiya tarixini daxil edin");
                        Console.Write("İl: "); int year = int.Parse(Console.ReadLine());
                        Console.Write("Ay: "); int month = int.Parse(Console.ReadLine());
                        Console.Write("Gün: "); int day = int.Parse(Console.ReadLine());
                        Console.Write("Saat: "); int hour = int.Parse(Console.ReadLine());
                        Console.Write("Dəqiqə: "); int minute = int.Parse(Console.ReadLine());
                        int second = 00;
                        DateTime date = new DateTime(year, month, day, hour, minute, second);
                        admin.ReservationForAdminCancel(reservationID, date);
                        Console.WriteLine();
                    }
                    catch (ReservationException ex)
                    {
                        Console.WriteLine(ex.Message);
                        Console.WriteLine();
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine(ex.Message);
                        Console.WriteLine();
                    }
                    break;
                case "12":
                    try
                    {
                        if (DataContext.Users.Count == 0)
                        {
                            throw new UserNotFoundException("Qeydiyyatdan keçmiş istifadəçi yoxdur!!!");
                        }

                        foreach (User user in admin.ListAllUser())
                        {
                            Console.WriteLine(user.ToString());
                        }
                        Console.WriteLine();
                    }
                    catch (UserNotFoundException ex)
                    {
                        Console.WriteLine(ex.Message);
                        Console.WriteLine();
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine(ex.Message);
                        Console.WriteLine();
                    }
                    break;
                case "13":
                    try
                    {
                        if (DataContext.Users.Count == 0)
                            throw new UserNotFoundException("Sistemdə istifadəçi yoxdur!!!");

                        Console.Write("İstifadəçinin ID: "); int userID = int.Parse(Console.ReadLine());
                        Console.Write("İstifadəçinin adı: "); string userName = Console.ReadLine();
                        admin.RemoveUser(userID, userName);
                    }
                    catch (InvalidInputException ex)
                    {
                        Console.WriteLine(ex.Message);
                        Console.WriteLine();
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine(ex.Message);
                        Console.WriteLine();
                    }
                    break;
                case "0":
                    Console.WriteLine("Admin Paneldən çıxış edildi....");
                    Console.WriteLine();
                    return;
                default:
                    Console.WriteLine("Düzgün seçim edilməmişdir!!!");
                    Console.WriteLine();
                    break;
            }
        }

    }
    //Manager Panel
    public static void ManagerPanel()
    {
        Console.WriteLine("      ~~~Manager Panel~~~      ");
        Console.WriteLine("------------------------------------");
        Console.WriteLine();

        Console.Write("Manager adı: ");
        string managerName = Console.ReadLine();
        Console.Write("Manager şifrəsi: ");
        string managerPassword = Console.ReadLine();

        Manager manager;

        try
        {
            manager = new Manager(managerName, managerPassword).Login(managerName, managerPassword);
            Console.WriteLine("GİRİŞ UĞURLUDUR!");
        }
        catch (InvalidInputException ex)
        {
            Console.WriteLine(ex.Message);
            Console.WriteLine();
            return;
        }

        Console.WriteLine();

        while (true)
        {
            Console.WriteLine("1. Masa açmaq");
            Console.WriteLine("2. Bütün masalara baxmaq");
            Console.WriteLine("3. Rezerv olmayan masalara baxmaq");
            Console.WriteLine("4. Set əlavə etmək");
            Console.WriteLine("5. Setlərin siyahısı");
            Console.WriteLine("6. Managerin rezerv etməsi");
            Console.WriteLine("7. Managerin rezervinin ləğv etməsi");
            Console.WriteLine("0. Manager paneldən çıxış");
            Console.WriteLine();
            Console.Write("Seçim edin: ");
            string choice = Console.ReadLine();
            Console.WriteLine();

            switch (choice)
            {
                case "1":
                    try
                    {
                        Console.Write("Masanın nömrəsi: ");
                        int tableNum = int.Parse(Console.ReadLine());
                        Console.Write("Masanın tutumu: ");
                        int tableCapacity = int.Parse(Console.ReadLine());
                        Console.Write("Masaya baxacaq Ofisiant: ");
                        Console.Write("Adı: "); string waiterName = Console.ReadLine();
                        Console.Write("Soyadı: "); string waiterSurName = Console.ReadLine();

                        manager.AddTable(new Table(tableNum, tableCapacity, new Employee(waiterName, waiterSurName)));
                        Console.WriteLine();
                    }
                    catch (TableNotFoundException ex)
                    {
                        Console.WriteLine(ex.Message);
                        Console.WriteLine();
                    }
                    catch (WaiterNotFoundException ex)
                    {
                        Console.WriteLine(ex.Message);
                        Console.WriteLine();
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine(ex.Message);
                        Console.WriteLine();
                    }
                    break;
                case "2":
                    try
                    {
                        if (DataContext.Tables.Count == 0)
                        {
                            throw new TableNotFoundException("Sistemə siz yaxud digər managerlər tərəfindən hələki masa əlavə edilməyib");
                        }
                        Console.WriteLine("Sistemdə olan bütün masalar:");
                        Console.WriteLine();
                        foreach (var item in manager.ListAllTables())
                        {
                            Console.WriteLine(item.ToString());
                        }
                        Console.WriteLine();
                    }
                    catch (TableNotFoundException ex)
                    {
                        Console.WriteLine(ex.Message);
                        Console.WriteLine();
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine(ex.Message);
                        Console.WriteLine();
                    }
                    break;
                case "3":
                    try
                    {
                        if (DataContext.Tables.Count == 0)
                        {
                            throw new TableNotFoundException("Sistemə siz yaxud digər managerlər tərəfindən hələki masa əlavə edilməyib");
                        }

                        Console.WriteLine("Sistemdə olan bütün boş masalar:");
                        Console.WriteLine();
                        foreach (var item in manager.ListAllEmptyTables())
                        {
                            Console.WriteLine(item.ToString());
                        }
                        Console.WriteLine();
                    }
                    catch (TableNotFoundException ex)
                    {
                        Console.WriteLine(ex.Message);
                        Console.WriteLine();
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine(ex.Message);
                        Console.WriteLine();
                    }
                    break;
                case "4":
                    try
                    {
                        Console.Write("Setin adı: "); string setName = Console.ReadLine();

                        if (DataContext.Sets.Any(s => s.SetName == setName))
                            throw new SetNotFoundException($"{setName} adlı set sistemə ləva edilib. Set adları eyni ola bilməz!!!");


                        if (string.IsNullOrWhiteSpace(setName))
                            throw new ArgumentException("Set adı boş ola bilməz!");

                        Console.Write("Setdə olacaq qida məhsulları: "); string setItem = Console.ReadLine();

                        Console.Write("Qiyməti: "); decimal setPrice = Convert.ToDecimal(Console.ReadLine());

                        if (setPrice <= 0)
                            throw new ArgumentException("Set qiyməti 0 və ya mənfi ola bilməz!");


                        Console.Write("Nəfər sayı: "); int personCountForSet = int.Parse(Console.ReadLine());

                        if (personCountForSet <= 1)
                            throw new ArgumentException("Setə ən az iki nəfər əlavə edilməlidir");


                        Console.Write("Set haqqında açıqlama: "); string setDescription = Console.ReadLine();

                        if (string.IsNullOrWhiteSpace(setDescription))
                            throw new ArgumentException("Set haqqında açıqlama olmalıdır");

                        Console.WriteLine();
                        manager.AddSet(new Set(setName, setItem, setPrice, personCountForSet, setDescription));
                    }
                    catch (SetNotFoundException ex)
                    {
                        Console.WriteLine(ex.Message);
                        Console.WriteLine();
                    }
                    catch (ArgumentException ex)
                    {
                        Console.WriteLine(ex.Message);
                        Console.WriteLine();
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine(ex.Message);
                        Console.WriteLine();
                    }
                    break;
                case "5":
                    if (DataContext.Sets.Count == 0)
                        throw new SetNotFoundException("Sistemdə hal hazırda set yoxdur");

                    foreach (var set in manager.ListAllSets())
                    {
                        Console.WriteLine(set.ToString());
                    }
                    break;
                case "6":
                    try
                    {
                        if (DataContext.Tables.Count == 0)
                        {
                            throw new TableNotFoundException("Hal hazırda restoranda stol yoxdur. Stol Manager tərəfindən aktiv edildikdən sonra rezerv edə bilərsiniz!!!");
                        }


                        Console.Write("Masanın nömrəsi: ");
                        int tableNum = int.Parse(Console.ReadLine());
                        Table table = DataContext.Tables.FirstOrDefault(t => t.TableNumber == tableNum);
                        if (table == null)
                        {
                            throw new TableNotFoundException($"Masa {tableNum} mövcud deyil!");
                        }
                        Console.WriteLine("Rezervasiya tarixini daxil edin");
                        Console.Write("İl: "); int year = int.Parse(Console.ReadLine());
                        Console.Write("Ay: "); int month = int.Parse(Console.ReadLine());
                        Console.Write("Gün: "); int day = int.Parse(Console.ReadLine());
                        Console.Write("Saat: "); int hour = int.Parse(Console.ReadLine());
                        Console.Write("Dəqiqə: "); int minute = int.Parse(Console.ReadLine());
                        int second = 00;
                        DateTime date = new DateTime(year, month, day, hour, minute, second);

                        Console.WriteLine();
                        manager.ManagerReservation(new Reservation(manager, table, date));
                        Console.WriteLine();
                    }
                    catch (InvalidInputException ex)
                    {
                        Console.WriteLine(ex.Message);
                        Console.WriteLine();
                    }
                    catch (TableNotFoundException ex)
                    {
                        Console.WriteLine(ex.Message);
                        Console.WriteLine();
                    }
                    catch (ReservationException ex)
                    {
                        Console.WriteLine(ex.Message);
                        Console.WriteLine();
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine(ex.Message);
                        Console.WriteLine();
                    }
                    break;
                case "7":
                    try
                    {
                        Console.Write("Ləvğ ediləcək olan rezervasiyanın ID daxil edin: ");
                        int reservationID = int.Parse(Console.ReadLine());
                        Console.WriteLine("Rezervasiya tarixini daxil edin");
                        Console.Write("İl: "); int year = int.Parse(Console.ReadLine());
                        Console.Write("Ay: "); int month = int.Parse(Console.ReadLine());
                        Console.Write("Gün: "); int day = int.Parse(Console.ReadLine());
                        Console.Write("Saat: "); int hour = int.Parse(Console.ReadLine());
                        Console.Write("Dəqiqə: "); int minute = int.Parse(Console.ReadLine());
                        int second = 00;
                        DateTime date = new DateTime(year, month, day, hour, minute, second);

                        Console.WriteLine();

                        manager.ManagerReservationCancel(reservationID, date);
                        Console.WriteLine();
                    }
                    catch (ReservationException ex)
                    {
                        Console.WriteLine(ex.Message);
                        Console.WriteLine();
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine(ex.Message);
                        Console.WriteLine();
                    }
                    break;
                case "0":
                    Console.WriteLine("Manager Paneldən çıxış edildi....");
                    Console.WriteLine();
                    return;
                default:
                    Console.WriteLine("Düzgün seçim edilməmişdir!!!");
                    break;
            }
        }
    }
    //User Panel
    public static void UserPanel()
    {
        Console.WriteLine("          User Panel      ");
        Console.WriteLine("------------------------------------");
        Console.WriteLine();
        User user;

        Console.Write("İstifadəçi adı: ");
        string name = Console.ReadLine();
        Console.Write("İstifadəçi şifrəsi: ");
        string pass = Console.ReadLine();

        try
        {
            user = new User(name, pass).Login(name, pass);
            Console.WriteLine("GİRİŞ UĞURLUDUR!");
        }
        catch (InvalidInputException ex)
        {
            Console.WriteLine(ex.Message);
            Console.WriteLine();
            return;
        }

        Console.WriteLine();

        while (true)
        {
            Console.WriteLine("1. Bütün masalara baxmaq");
            Console.WriteLine("2. Rezervasiya etmək");
            Console.WriteLine("3. Rezervasiyanı ləğv etmək");
            Console.WriteLine("0. Çıxış etmək");
            Console.Write("Seçim edin: ");
            string choice = Console.ReadLine();
            Console.WriteLine();

            switch (choice)
            {
                case "1":
                    try
                    {
                        if (DataContext.Tables.Count == 0)
                        {
                            throw new TableNotFoundException("Sistemə hələki masa əlavə edilməyib");
                        }
                        Console.WriteLine("Sistemdə olan bütün masalar:");
                        Console.WriteLine();
                        DataContext.SyncTableStatuses();
                        foreach (var table in DataContext.Tables)
                        {
                            Console.WriteLine(table);
                        }

                        Console.WriteLine();
                    }
                    catch (TableNotFoundException ex)
                    {
                        Console.WriteLine(ex.Message);
                        Console.WriteLine();
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine(ex.Message);
                        Console.WriteLine();
                    }
                    break;
                case "2":
                    try
                    {
                        if (DataContext.Tables.Count == 0)
                        {
                            throw new TableNotFoundException("Hal hazırda restoranda stol yoxdur. Stollar Manager tərəfindən aktiv edildikdən sonra rezerv edə bilərsiniz!!!");
                        }

                        Console.WriteLine(@" Rezervasiya qiymətləri aşağıdakı kimidir:
~2-4 nəfər => 50 manat, 
~4-6 nəfər => 60 manat, 
~6-8 nəfər => 70 manat, 
~8-10 nəfər => 80 manat,  
~10-12 nəfər => 90 manat,
~12-14 nəfər => 100 manat,
~14-16 nəfər => 110 manat,
~16-18 nəfər => 120 manat,
~18-20 nəfər => 130 manat, 
~20-22 nəfər => 140 manat");
                        Console.WriteLine();
                        Console.Write("Masanın nömrəsi: ");
                        int tableNum = int.Parse(Console.ReadLine());

                        Table table = DataContext.Tables.FirstOrDefault(t => t.TableNumber == tableNum);

                        if (table == null)
                        {
                            throw new TableNotFoundException($"Masa {tableNum} mövcud deyil!");
                        }

                        Console.WriteLine("Rezervasiya tarixini daxil edin");
                        Console.Write("İl: "); int year = int.Parse(Console.ReadLine());
                        Console.Write("Ay: "); int month = int.Parse(Console.ReadLine());
                        Console.Write("Gün: "); int day = int.Parse(Console.ReadLine());
                        Console.Write("Saat: "); int hour = int.Parse(Console.ReadLine());
                        Console.Write("Dəqiqə: "); int minute = int.Parse(Console.ReadLine());
                        int second = 00;
                        DateTime date = new DateTime(year, month, day, hour, minute, second);
                        Console.WriteLine();
                        user.UserReservation(new Reservation(user, table, date));
                    }
                    catch (InvalidInputException ex)
                    {
                        Console.WriteLine(ex.Message);
                        Console.WriteLine();
                    }
                    catch (TableNotFoundException ex)
                    {
                        Console.WriteLine(ex.Message);
                        Console.WriteLine();
                    }
                    catch (ReservationException ex)
                    {
                        Console.WriteLine(ex.Message);
                        Console.WriteLine();
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine(ex.Message);
                        Console.WriteLine();
                    }
                    break;
                case "3":
                    try
                    {
                        Console.Write("Ləvğ ediləcək olan rezervasiyanın ID daxil edin: ");
                        int reservationID = int.Parse(Console.ReadLine());
                        Console.WriteLine("Rezervasiya tarixini daxil edin");
                        Console.Write("İl: "); int year = int.Parse(Console.ReadLine());
                        Console.Write("Ay: "); int month = int.Parse(Console.ReadLine());
                        Console.Write("Gün: "); int day = int.Parse(Console.ReadLine());
                        Console.Write("Saat: "); int hour = int.Parse(Console.ReadLine());
                        Console.Write("Dəqiqə: "); int minute = int.Parse(Console.ReadLine());
                        int second = 00;
                        DateTime date = new DateTime(year, month, day, hour, minute, second);
                        Console.WriteLine();
                        user.UserReservationCancel(reservationID, date);
                        Console.WriteLine();
                    }
                    catch (ReservationException ex)
                    {
                        Console.WriteLine(ex.Message);
                        Console.WriteLine();
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine(ex.Message);
                        Console.WriteLine();
                    }
                    break;
                case "0":
                    Console.WriteLine("User Paneldən çıxış edildi....");
                    Console.WriteLine();
                    return;
                default:
                    Console.WriteLine("Düzgün seçim edilməmişdir!!!");
                    break;
            }
        }
    }
    //User Registration
    public static void UserRegistration()
    {
        Console.WriteLine("          User Registration      ");
        Console.WriteLine("------------------------------------");
        Console.WriteLine("Aşağıdakı məlumatlar hissəsini doldurun");
        Console.WriteLine();
        try
        {
            Console.Write("AD: "); string name = Console.ReadLine();
            Console.Write("SOYAD: "); string surname = Console.ReadLine();
            Console.Write("ŞİFRƏ: "); string password = Console.ReadLine();
            Console.Write("YAŞ: "); int age = int.Parse(Console.ReadLine());
            Console.Write("MAİL ADRESİ: "); string address = Console.ReadLine();
            Console.Write("TELEFON NÖMRƏSİ: "); string phoneNumber = Console.ReadLine();
            Console.Write("BANK KARTI NÖMRƏSİ: "); string cardNumber = Console.ReadLine();
            Console.Write("BALANS: "); decimal userBalance = Convert.ToDecimal(Console.ReadLine());

            User user = new User(name, surname, password, age, new System.Net.Mail.MailAddress(address), phoneNumber, cardNumber, userBalance);

            if (DataContext.Users.Any(u => u.UserPassword == user.UserPassword && u.PhoneNumber == user.PhoneNumber && u.Email == user.Email && u.CardNumber == user.CardNumber))
            {
                throw new UserNotFoundException($"Daxil etdiyiniz məlumatlar (şifrə, telefon nömrəsi, email, bank kartı və s) sistemdə başqa istifadəçi tərəfindən daha əvvəl qeydiyyatı aparılmışdır!!!");
            }

            DataContext.Users.Add(user);
            Console.WriteLine("Qeydiyyatdan uğurla keçdiniz...");
            Console.WriteLine();
        }
        catch (UserNotFoundException ex)
        {
            Console.WriteLine(ex.Message);
            Console.WriteLine();
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            Console.WriteLine();
        }
    }
}