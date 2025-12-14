using System;
using System.Collections.Generic;

namespace ZodiacSignApp
{
    public class Person
    {
        public string LastName { get; set; }
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public DateTime BirthDate { get; set; }
        public string ZodiacSign { get; set; }

        // Словарь с интересными фактами о знаках зодиака
        private static readonly Dictionary<string, string> ZodiacFacts = new Dictionary<string, string>
        {
            { "Овен", "♈ Овны - природные лидеры! Марс даёт им невероятную энергию и смелость." },
            { "Телец", "♉ Тельцы ценят комфорт и стабильность. Венера делает их ценителями красоты." },
            { "Близнецы", "♊ Близнецы - самые общительные. Меркурий даёт им острый ум и любознательность." },
            { "Рак", "♋ Раки очень эмоциональны. Луна делает их интуитивными и заботливыми." },
            { "Лев", "♌ Львы обожают внимание. Солнце даёт им харизму и творческую энергию." },
            { "Дева", "♍ Девы - перфекционисты. Меркурий делает их аналитичными и практичными." },
            { "Весы", "♎ Весы стремятся к гармонии. Венера даёт им чувство прекрасного." },
            { "Скорпион", "♏ Скорпионы - самые загадочные. Плутон даёт им глубину и страсть." },
            { "Стрелец", "♐ Стрельцы обожают путешествия. Юпитер делает их оптимистичными авантюристами." },
            { "Козерог", "♑ Козероги амбициозны. Сатурн учит терпению и ответственности." },
            { "Водолей", "♒ Водолеи - инноваторы. Уран даёт оригинальность и стремление к свободе." },
            { "Рыбы", "♓ Рыбы очень эмпатичны. Нептун даёт развитую интуицию и духовность." }
        };

        public string FullName => $"{LastName} {FirstName} {MiddleName}";

        public Person() { }

        public Person(string lastName, string firstName, string middleName, DateTime birthDate)
        {
            LastName = lastName;
            FirstName = firstName;
            MiddleName = middleName;
            BirthDate = birthDate;
            ZodiacSign = GetZodiacSign(birthDate);
        }

        private string GetZodiacSign(DateTime birthDate)
        {
            int day = birthDate.Day;
            int month = birthDate.Month;

            if ((month == 3 && day >= 21) || (month == 4 && day <= 19)) return "Овен";
            if ((month == 4 && day >= 20) || (month == 5 && day <= 20)) return "Телец";
            if ((month == 5 && day >= 21) || (month == 6 && day <= 20)) return "Близнецы";
            if ((month == 6 && day >= 21) || (month == 7 && day <= 22)) return "Рак";
            if ((month == 7 && day >= 23) || (month == 8 && day <= 22)) return "Лев";
            if ((month == 8 && day >= 23) || (month == 9 && day <= 22)) return "Дева";
            if ((month == 9 && day >= 23) || (month == 10 && day <= 22)) return "Весы";
            if ((month == 10 && day >= 23) || (month == 11 && day <= 21)) return "Скорпион";
            if ((month == 11 && day >= 22) || (month == 12 && day <= 21)) return "Стрелец";
            if ((month == 12 && day >= 22) || (month == 1 && day <= 19)) return "Козерог";
            if ((month == 1 && day >= 20) || (month == 2 && day <= 18)) return "Водолей";
            return "Рыбы";
        }

        // Метод для получения факта о знаке зодиака
        public static string GetZodiacFact(string zodiacSign)
        {
            if (ZodiacFacts.ContainsKey(zodiacSign))
                return ZodiacFacts[zodiacSign];
            return "Интересный факт об этом знаке зодиака пока не добавлен.";
        }
    }
}