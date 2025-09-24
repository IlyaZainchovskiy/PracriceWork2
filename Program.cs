namespace PracriceWork2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            CourseWork cw = new CourseWork("Алгоритми та структури даних", "Іваненко І.І.", "Петренко П.П.", "Програмування", 85);

            Diploma dp = new Diploma("Система управління базами даних", "Сидоренко С.С.", "Коваленко К.К.", 2025, "Доц. Орленко О.О.");

            Console.WriteLine("\nВиклик CourseWork ---");
            cw.ShowInfo();
            cw.ShowShortInfo();
            cw.UpdateGrade("Петренко П.П.", 95);
            cw.ShowTitleAndGrade();

            Console.WriteLine("\nВиклик  Diploma ---");
            dp.ShowInfo();
            dp.ShowShortInfo();
            dp.ShowDiplomaInfo(2025, "Доц. Орленко О.О.");

            Console.WriteLine("\nПеревірка ToStringCustom та EqualsCustom ---");
            Console.WriteLine(cw.ToStringCustom());
            Console.WriteLine(dp.ToStringCustom());

            CourseWork cw2 = new CourseWork("Алгоритми та структури даних", "Іваненко І.І.", "Петренко П.П.", "Програмування", 95);
            Console.WriteLine("cw == cw2 ? " + cw.EqualsCustom(cw2));

            Diploma dp2 = new Diploma("Система управління базами даних", "Сидоренко С.С.", "Коваленко К.К.", 2025, "Доц. Орленко О.О.");
            Console.WriteLine("dp == dp2 ? " + dp.EqualsCustom(dp2));
        }
    }

    abstract class Document
    {
        public string Title { get; set; }
        public string Author { get; set; }

        public Document(string title, string author)
        {
            Title = title;
            Author = author;
        }

        public abstract void ShowInfo();
        public abstract void ShowShortInfo();

        public virtual string ToStringCustom()
        {
            return $"Документ: {Title}, Автор: {Author}";
        }

        public virtual bool EqualsCustom(Document other)
        {
            if (other == null) return false;
            return Title == other.Title && Author == other.Author;
        }
    }

    class CourseWork : Document
    {
        public string Student { get; set; }
        public string Discipline { get; set; }
        public int Grade { get; set; }

        public CourseWork(string title, string author, string student, string discipline, int grade)
            : base(title, author)
        {
            Student = student;
            Discipline = discipline;
            Grade = grade;
        }

        public override void ShowInfo()
        {
            Console.WriteLine($"[Курсова] Назва: {Title}, Автор: {Author}, Студент: {Student}, Дисципліна: {Discipline}, Оцінка: {Grade}");
        }

        public override void ShowShortInfo()
        {
            Console.WriteLine($"[Курсова] Назва: {Title}, Оцінка: {Grade}");
        }

        public void UpdateGrade(string student, int newGrade)
        {
            if (Student == student)
            {
                Grade = newGrade;
                Console.WriteLine("Оцінка оновлена!");
                ShowInfo();
            }
            else
            {
                Console.WriteLine($"Студента {student} не знайдено.");
            }
        }

        public void ShowTitleAndGrade()
        {
            Console.WriteLine($"Назва: {Title}, Оцінка: {Grade}");
        }

        public override string ToStringCustom()
        {
            return $"Курсова: {Title}, Студент: {Student}, Оцінка: {Grade}";
        }

        public override bool EqualsCustom(Document other)
        {
            if (other is CourseWork cw)
            {
                return Title == cw.Title && Student == cw.Student && Grade == cw.Grade;
            }
            return false;
        }
    }
    class Diploma : Document
    {
        public string Student { get; set; }
        public int Year { get; set; }
        public string Supervisor { get; set; }

        public Diploma(string title, string author, string student, int year, string supervisor)
            : base(title, author)
        {
            Student = student;
            Year = year;
            Supervisor = supervisor;
        }

        public override void ShowInfo()
        {
            Console.WriteLine($"[Диплом] Назва: {Title}, Автор: {Author}, Студент: {Student}, Рік: {Year}, Керівник: {Supervisor}");
        }

        public override void ShowShortInfo()
        {
            Console.WriteLine($"[Диплом] Назва: {Title}, Студент: {Student}");
        }
        public void ShowDiplomaInfo(int year, string supervisor)
        {
            if (Year == year && Supervisor == supervisor)
            {
                Console.WriteLine($"Назва: {Title}, Студент: {Student}, Рік: {Year}, Керівник: {Supervisor}");
            }
            else
            {
                Console.WriteLine("Збігів не знайдено.");
            }
        }
        public override string ToStringCustom()
        {
            return $"Диплом: {Title}, Студент: {Student}, Рік: {Year}, Керівник: {Supervisor}";
        }

        public override bool EqualsCustom(Document other)
        {
            if (other is Diploma dp)
            {
                return Title == dp.Title && Student == dp.Student && Year == dp.Year;
            }
            return false;
        }
    }
}
