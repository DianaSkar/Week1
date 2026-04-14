var students = new List<Student>();
students.Add(new Student(1, "Анна", 8));
students.Add(new Student(2, "Борис", 6));

students[0].Display();

class Student
{
    public int Id { get; init; }
    public string Name { get; set; }
    public int Grade { get; set; }

    public Student(int id, string name, int grade)
    {
        if (id <= 0) throw new ArgumentException("ID должен быть > 0", nameof(id));
        if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Имя не может быть пустым", nameof(name));
        if (grade < 1 || grade > 10) throw new ArgumentException("Оценка от 1 до 10", nameof(grade));

        Id = id;
        Name = name.Trim();
        Grade = grade;
    }

    public void Display()
    {
        Console.WriteLine($"[{Id}] {Name} | Оценка: {Grade}");
    }
}

