using System.Drawing;

namespace DentalClinicPro
{
    /// <summary>
    /// Стани зубів, їхні кольори та номери зубів за системою FDI.
    /// </summary>
    public static class ToothStates
    {
        public const string Healthy = "Здоровий";
        public const string Caries = "Карієс";
        public const string Filling = "Пломба";
        public const string Implant = "Імплант";
        public const string Missing = "Відсутній";
        public const string NeedsTreatment = "Потребує лікування";
        public const string NotExamined = "Не обстежений";

        public static readonly string[] Names =
        {
            Healthy, Caries, Filling, Implant, Missing, NeedsTreatment, NotExamined
        };

        // Верхня щелепа: квадрант 1 (праворуч пацієнта) | квадрант 2
        public static readonly int[] UpperTeeth = { 18, 17, 16, 15, 14, 13, 12, 11, 21, 22, 23, 24, 25, 26, 27, 28 };

        // Нижня щелепа: квадрант 4 | квадрант 3
        public static readonly int[] LowerTeeth = { 48, 47, 46, 45, 44, 43, 42, 41, 31, 32, 33, 34, 35, 36, 37, 38 };

        // Колір кнопки для кожного стану
        public static Color GetColor(string state)
        {
            switch (state)
            {
                case Healthy: return Color.FromArgb(76, 175, 80);         // зелений
                case Caries: return Color.FromArgb(229, 57, 53);          // червоний
                case Filling: return Color.FromArgb(30, 136, 229);        // синій
                case Implant: return Color.FromArgb(142, 36, 170);        // фіолетовий
                case Missing: return Color.FromArgb(158, 158, 158);       // сірий
                case NeedsTreatment: return Color.FromArgb(253, 216, 53); // жовтий
                default: return Color.White;                              // не обстежений
            }
        }

        // Колір тексту, щоб номер зуба було добре видно на фоні
        public static Color GetTextColor(string state)
        {
            if (state == NeedsTreatment || state == NotExamined || string.IsNullOrEmpty(state))
                return Color.Black;
            return Color.White;
        }

        // Перевірка номера зуба за FDI: квадрант 1-4, зуб 1-8
        public static bool IsValidTooth(int number)
        {
            int quadrant = number / 10;
            int tooth = number % 10;
            return quadrant >= 1 && quadrant <= 4 && tooth >= 1 && tooth <= 8;
        }
    }
}
