using System;
using System.IO;
using System.Text;

namespace Restoran_console_appp.Helpers
{
    public class CustomColorWriter : TextWriter
    {
        // Gözə xoş gələn, restoran UI üçün uyğun rənglər (parlaq deyil, göz yormayanlar)
        private static readonly ConsoleColor[] Colors = new[]
        {
            ConsoleColor.Green,
            ConsoleColor.White,
            ConsoleColor.Blue,
            ConsoleColor.Gray
        };

        // Hər yeni "blok" üçün fərqli rəng seçmək üçün statik index və statik sayğac.
        private static int _colorIndex = 0;
        private static int _linesWithCurrentColor = 0;
        private const int LINES_PER_COLOR = 6; // Bir rəngin neçə sətrə tətbiq olunacağı — lazım olsa dəyişdir

        private readonly TextWriter _originalWriter;
        private readonly bool _isErrorWriter;

        public CustomColorWriter(TextWriter originalWriter, bool isErrorWriter = false)
        {
            _originalWriter = originalWriter ?? throw new ArgumentNullException(nameof(originalWriter));
            _isErrorWriter = isErrorWriter;
        }

        public override Encoding Encoding => _originalWriter.Encoding;

        // Bu metod hər WriteLine çağırıldıqda işə düşür.
        public override void WriteLine(string? value)
        {
            // Error writer üçün həmişə qırmızı
            if (_isErrorWriter)
            {
                var prev = Console.ForegroundColor;
                Console.ForegroundColor = ConsoleColor.Red;
                _originalWriter.WriteLine(value);
                Console.ForegroundColor = prev;

                // Error xətti "blok"u dəyişdirməsin — error-lar xüsusi rəngdir.
                return;
            }

            // Normal writer üçün: cari rəngi götür
            ConsoleColor prevColor = Console.ForegroundColor;
            Console.ForegroundColor = Colors[_colorIndex];

            _originalWriter.WriteLine(value);

            // Restore
            Console.ForegroundColor = prevColor;

            // Məntiq: eyni rəngi N sətrə tətbiq et, sonra növbəti rəngə keç.
            _linesWithCurrentColor++;
            if (_linesWithCurrentColor >= LINES_PER_COLOR || string.IsNullOrWhiteSpace(value))
            {
                // növbəti rəngə keç
                _linesWithCurrentColor = 0;
                _colorIndex = (_colorIndex + 1) % Colors.Length;
            }
        }

        // Tek-character yazılar (Console.Write ilə çağırıldığında)
        public override void Write(char value)
        {
            // Sadə halda buranı normal olaraq originala ötür
            _originalWriter.Write(value);
        }

        // Overload: WriteLine(object) və WriteLine() üçün də səliqə verək
        public override void WriteLine()
        {
            // boş sətri də çap et və bu boşluq "blok" ayrıcısı hesab olunsun
            if (_isErrorWriter)
            {
                var prev = Console.ForegroundColor;
                Console.ForegroundColor = ConsoleColor.Red;
                _originalWriter.WriteLine();
                Console.ForegroundColor = prev;
                return;
            }

            ConsoleColor prevColor = Console.ForegroundColor;
            Console.ForegroundColor = Colors[_colorIndex];
            _originalWriter.WriteLine();
            Console.ForegroundColor = prevColor;

            // boş sətirdən sonra rəngi dəyiş
            _linesWithCurrentColor = 0;
            _colorIndex = (_colorIndex + 1) % Colors.Length;
        }

        public override void WriteLine(object? value)
        {
            WriteLine(value?.ToString());
        }
    }
}
