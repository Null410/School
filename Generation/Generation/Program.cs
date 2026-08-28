using Npgsql;
using System;
using System.Collections.Generic;
using System.Text;

namespace Generation
{
    class Program
    {
        static string conn_param;
        static NpgsqlConnection conn = null;
        static string[] streets = { "Петровского", "Артёма", "Грановского", "Щорса", "Летняя" };
        static string[] domains = { "mail.ru", "gmail.com", "yandex.ru", "yahoo.com" };

        static string[] maleNames = { "Александр", "Иван", "Сергей", "Алексей",
            "Петр", "Валентин", "Дмитрий", "Даниил", "Юрий", "Евгений" };//10
        static string[] femaleNames = { "Александра", "Яна", "Анна", "Елена",
            "Алина", "Любовь", "Наталья", "Валентина", "Галина", "Евгения" };//10

        static string[] surnames = { "Борщ", "Зумай", "Баляба",
            "Авраменко", "Черных", "Долгих", "Трищенко", "Марченко", "Калинник", "Воробей" };//10

        static string[] patronages = { "Александров", "Иванов", "Сергеев",
            "Алексеев", "Петров", "Валентинов", "Дмитриев", "Янов", "Юрьев", "Евгеньев" };//10
        static string male = "ич";
        static string female = "на";
        static void Main(string[] args)
        {
            string database;
            do
            {
                Console.Write("Database: ");
                database = Console.ReadLine().Trim();
            }
            while (database.Length == 0);
            int port;
            while(true)
            {
                Console.Write("Port: ");
                string tmp = Console.ReadLine().Trim();
                if (int.TryParse(tmp, out port))
                {
                    if(port >= 0 && port < 65536) break;
                }
            }
            Console.Write("Password: ");
            conn_param = $"Server=127.0.0.1;Port={port};" +
                $"User Id=postgres;Password={Console.ReadLine()};Database={database};";
            Console.Clear();
            conn = new NpgsqlConnection(conn_param);
            try
            {
                conn.Open();

                fill_years();
                fill_days();
                fill_subjects();
                fill_contests();
                fill_stages();
                fill_lessons();
                fill_classrooms();
                fill_employees();
                fill_teachers();
                fill_classes();
                fill_timetable();
                fill_parents();
                fill_pupils();
                fill_estimates();
                fill_achievements();

                conn.Close();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                Console.ReadKey();
            }
            Console.ReadKey();
        }

        /// <summary>
        /// Заполняет таблицу записями
        /// </summary>
        /// <param name="name">таблица</param>
        /// <param name="parameters">параметры, через ','</param>
        /// <param name="records">значения, через ','</param>
        static void fill_table(string name, string parameters, List<string> records)
        {
            Console.WriteLine($"\n---{name}---");
            int i = 0;
            foreach (var record in records)
            {
                var sql = $"INSERT INTO {name} ({parameters}) VALUES({record});";
                var cmd = new NpgsqlCommand(sql, conn);
                cmd.ExecuteNonQuery();
                Console.WriteLine($"{++i}/{records.Count}");
            }
        }
        static void fill_years()
        {
            Console.WriteLine($"\n---years---");
            int maxYear = 2021;
            for (int year = 2000; year <= maxYear; ++year)
            {
                var sql = $"INSERT INTO years (academic) VALUES({year});";
                var cmd = new NpgsqlCommand(sql, conn);
                cmd.ExecuteNonQuery();
                Console.WriteLine($"{year}/{maxYear}");
            }
        }
        static void fill_days()
        {
            var days = new List<string> { "'Понедельник'", "'Вторник'", "'Среда'", "'Четверг'", "'Пятница'" };
            fill_table("days", "day", days);
        }
        static void fill_subjects()
        {
            fill_table("subjects", Subject.parameters, get_subjects());
        }
        static void fill_contests()
        {
            var contests = new List<string> { "'Олимпиада'", "'МАН'", "'Молодежные дебаты'",
                "'Конкурс чтецов'", "'Турнир трёх наук'", "'Кенгуру'"};
            fill_table("contests", "contest", contests);
        }
        static void fill_stages()
        {
            var stages = new List<string> { "'Школьный'", "'Районный'", "'Городской'", "'Республиканский'" };
            fill_table("stages", "stage", stages);
        }
        static void fill_lessons()
        {
            var lessons = new List<string>();
            string start, end;
            DateTime time = new DateTime(1, 1, 1, 8, 0, 0);
            for (int i = 1; i < 10; ++i)
            {
                start = time.ToString("HH:mm");
                time = time.AddMinutes(45);
                end = time.ToString("HH:mm");
                time = time.AddMinutes(20);
                lessons.Add($"'{start}','{end}'");
            }
            fill_table("lessons", "start_time, end_time", lessons);
        }
        static void fill_classrooms()
        {
            fill_table("classrooms", Classroom.parameters, get_classrooms());
        }
        static void fill_employees()
        {
            fill_table("employees", Employee.parameters, get_employees(300));
        }
        static void fill_teachers()
        {
            var name = "teachers";
            Console.WriteLine($"\n---{name}---");
            var rand = new Random();
            var subjects = get_records_id("subjects", 10, "is_elementary = false");
            var employees = get_records_id("employees", 100);
            int i = 0;
            foreach (var employee in employees)
            {
                var subject = subjects[rand.Next(0, subjects.Count)];
                var sql = $"INSERT INTO {name} (employee_id, subject_id) VALUES({employee}, {subject});";
                var cmd = new NpgsqlCommand(sql, conn);
                cmd.ExecuteNonQuery();
                Console.WriteLine($"{++i}/{employees.Count}");
            }
        }
        static void fill_classes()
        {
            var name = "classes";
            Console.WriteLine($"\n---{name}---");
            var rand = new Random();
            var years = get_records_id("years");
            char[] letters = { 'А', 'Б', 'В' };
            var classesCount = years.Count * letters.Length;
            Queue<int> queue = new Queue<int>(get_records_id("employees", classesCount));
            var recCount = Math.Min(queue.Count, classesCount);
            int i = 0;
            foreach (var year in years)
            {
                foreach(var letter in letters)
                {
                    if (queue.Count == 0) return;
                    var employee = queue.Dequeue();
                    var sql = $"INSERT INTO {name} (year_id, letter, employee_id) VALUES({year}, '{letter}', {employee});";
                    var cmd = new NpgsqlCommand(sql, conn);
                    cmd.ExecuteNonQuery();
                    Console.WriteLine($"{++i}/{recCount}");
                }
            }
        }
        static void fill_timetable()
        {
            //выбор классов
            Console.WriteLine($"\n---timetable---");
            var sql = "SELECT c.id FROM classes c INNER JOIN years y ON c.year_id = y.id AND y.academic > 2010";
            var cmd = new NpgsqlCommand(sql, conn);
            NpgsqlDataReader rdr = cmd.ExecuteReader();
            var classes = new List<int>();
            while (rdr.Read())
            {
                classes.Add(rdr.GetInt32(0));
            }
            rdr.Close();

            var days = get_records_id("days", -1, null, "id");
            var lessons = get_records_id("lessons", -1, null, "start_time");
            
            //выбор учителей
            sql = "SELECT DISTINCT (employee_id), id FROM teachers";
            cmd = new NpgsqlCommand(sql, conn);
            rdr = cmd.ExecuteReader();
            var teachers = new List<int>();
            while (rdr.Read())
            {
                teachers.Add(rdr.GetInt32(1));
            }
            rdr.Close();
            //список кабинетов по числу классов
            var classrooms = get_records_id("classrooms");
            var count = Math.Max(teachers.Count, classrooms.Count);
            if (count < classes.Count)
            {
                classes.RemoveRange(count, classes.Count - count);
            }

            foreach (int day in days)
            {
                foreach (int lesson in lessons)
                {
                    //локальный список учителей, выбранный случайным образом для количества классов 
                    //учителя - (предмет, сотрудник) 
                    var queueTeachers = new Queue<int>(get_unique_list(classes.Count, teachers));
                    //локальный список случайных кабинетов по числу классов
                    var queueClassrooms = new Queue<int>(get_unique_list(classes.Count, classrooms));
                    foreach (int class_id in classes)
                    {
                        sql = "INSERT INTO timetable (day_id, teacher_id, lesson_id, classroom_id, class_id)" +
                            $" VALUES ({day}, {queueTeachers.Dequeue()}, {lesson}, {queueClassrooms.Dequeue()}, {class_id});";
                        cmd = new NpgsqlCommand(sql, conn);
                        cmd.ExecuteNonQuery();
                    }
                }
            }

        }
        static void fill_parents()
        {
            fill_table("parents", Parent.parameters, get_parents(5000));
        }
        static void fill_pupils()
        {
            fill_table("pupils", Pupil.parameters, get_pupils());
        }
        static List<Class> get_years(int academic = -1)
        {
            //учебные года
            var sql = "SELECT id, academic FROM years";
            if (academic != -1)
            {
                sql += " WHERE academic >= " + academic;
            }
            var cmd = new NpgsqlCommand(sql, conn);
            NpgsqlDataReader rdr = cmd.ExecuteReader();
            var years = new List<Class>();
            while (rdr.Read())
            {
                years.Add(new Class(rdr.GetInt32(0), rdr.GetInt32(1)));
            }
            rdr.Close();
            return years;
        }
        static void fill_estimates()
        {
            Console.WriteLine($"\n---estimates---");
            var years = get_years(2015);
            var rand = new Random();
            int y = 0;
            foreach (var year in years)
            {
                Console.WriteLine($"year: {++y}/{years.Count}");
                //классы года набора
                var classes = get_records_id("classes", -1, $"year_id = {year.id}");
                //предметы для классов года набора
                var subjects = get_records_id("subjects");//, -1, "is_elementary = false");
                var academic = get_academic(year.year, years, 1);
                int a = 0;
                bool excellent;
                int estimate;
                foreach(var academic_id in academic)
                {
                    Console.WriteLine($"academic: {++a}/{academic.Count}");
                    int c = 0;
                    foreach (var class_ in classes)
                    {
                        Console.WriteLine($"class: {++c}/{classes.Count}");
                        var pupils = get_records_id("pupils", -1, $"class_id = {class_}");
                        int p = 0;
                        var sbj = get_unique_list(10, subjects);
                        foreach (var pupil in pupils)
                        {
                            excellent = rand.Next(0, 100) <= 25;
                            //Console.WriteLine($"pupil: {++p}/{pupils.Count}");
                            foreach (var subject in sbj)
                            {
                                for (int i = 1; i <= 4; ++i)
                                {
                                    estimate = excellent ? 5 : rand.Next(1, 6);
                                    var sql = "INSERT INTO estimates(subject_id, year_id, estimate, quarter, pupil_id)" +
                                    $" VALUES({subject}, {academic_id}, {estimate}, {i}, {pupil});";
                                    var cmd = new NpgsqlCommand(sql, conn);
                                    cmd.ExecuteNonQuery();
                                }
                            }
                        }
                    }
                }
            }
        }
        /// <summary>
        /// Получение учебных годов от 5 до 11 класса
        /// </summary>
        /// <param name="start">год набора</param>
        /// <param name="years">учебные года</param>
        /// <returns></returns>
        static void fill_achievements()
        {
            Console.WriteLine($"\n---achievements---");
            var contests = get_records_id("contests");
            var stage = get_records_id("stages");
            var rand = new Random();
            var years = get_years(2010);//2015
            int y = 0;
            foreach(var year in years)
            {
                Console.WriteLine($"year: {++y}/{years.Count}");
                var classes = get_records_id("classes", -1, $"year_id = {year.id}");
                //для классов с выбранным учебным годом расчитываем academic
                var academic = get_academic(year.year, years, 1);
                int a = 0;
                foreach(var academic_id in academic)
                {
                    Console.WriteLine($"academic: {++a}/{academic.Count}");
                    //для каждого учебного года каждого класса
                    int c = 0;
                    foreach (var class_id in classes)
                    {
                        Console.WriteLine($"class: {++c}/{classes.Count}");
                        //выбор учеников от (10 до 25 чел.)
                        var pupils = get_records_id("pupils", rand.Next(10, 26), $"class_id = {class_id}");
                        //выбор учителей с годом найма <= году набора класса
                        var sql = "SELECT t.id FROM teachers t INNER JOIN employees e" +
                            $" ON e.id = employee_id AND e.hiring <= {year.year};";
                        var cmd = new NpgsqlCommand(sql, conn);
                        NpgsqlDataReader rdr = cmd.ExecuteReader();
                        var teachers = new List<int>();
                        while (rdr.Read())
                        {
                            teachers.Add(rdr.GetInt32(0));
                        }
                        rdr.Close();
                        //для каждого ученика выбор случайного учителя
                        foreach(var pupil in pupils)
                        {
                            //от 1 до 5 достижений
                            int acsCount = rand.Next(1, 6);
                            for (int i = 0; i < acsCount; ++ i)
                            {
                                var teacher_id = teachers[rand.Next(0, teachers.Count)];
                                sql = "INSERT INTO achievements (teacher_id, stage_id," +
                                    " contest_id, pupil_id, year_id, place)" +
                                    $" VALUES ({teacher_id}, {stage[rand.Next(0, stage.Count)]}," +
                                    $" {contests[rand.Next(0, contests.Count)]}, {pupil}, {academic_id}, {rand.Next(1, 4)});";
                                cmd = new NpgsqlCommand(sql, conn);
                                cmd.ExecuteNonQuery();
                            }
                        }
                    }
                }
            }

        }
        static List<int> get_academic(int start, List<Class> years, int startClass = 5)
        {
            var result = new List<int>();
            foreach(var year in years)
            {
                if (year.year >= start + startClass - 1 &&
                    year.year <= start + 10)
                {
                    result.Add(year.id);
                }
            }
            return result;
        }
        static List<Class> get_classes()
        {
            var sql = "SELECT c.id, y.academic FROM classes c" +
                " INNER JOIN years y ON c.year_id = y.id;";
            var cmd = new NpgsqlCommand(sql, conn);
            NpgsqlDataReader rdr = cmd.ExecuteReader();
            var classes = new List<Class>();
            while (rdr.Read())
            {
                classes.Add(new Class(rdr.GetInt32(0), rdr.GetInt32(1)));
            }
            rdr.Close();
            return classes;
        }
        static List<int> get_unique_list(int count, List<int> list)
        {
            var result = new List<int>(count);
            var rand = new Random();
            for (int i = 0; i < count; ++i)
            {
                int tmp;
                do
                {
                    tmp = list[rand.Next(0, list.Count)];
                } while (result.Contains(tmp));
                result.Add(tmp);
            }
            return result;
        }
       

        /// <summary>
        /// Получает список id записей таблиц
        /// </summary>
        /// <param name="table">таблица</param>
        /// <param name="limit">максимальное количество</param>
        /// <returns></returns>        
        static List<int> get_records_id(string table, int limit = -1, string where = null, string order = null)
        {
            var sql = $"SELECT id FROM {table}";
            if (where != null)
            {
                sql += $" WHERE {where}";
            }
            if (order != null)
            {
                sql += $" ORDER BY {order}";
            }
            if (limit != -1)
            {
                sql += $" LIMIT {limit}";
            }
            sql += ";";
            
            var cmd = new NpgsqlCommand(sql, conn);

            NpgsqlDataReader rdr = cmd.ExecuteReader();
            var records_id = new List<int>();
            while (rdr.Read())
            {
                records_id.Add(rdr.GetInt32(0));
            }
            rdr.Close();
            return records_id;
        }
        
        struct Subject
        {
            public static string parameters = "subject, is_elementary";
            public string subject;
            public bool is_elementary;
            public override string ToString()
            {
                return $"'{subject}', {is_elementary}";
            }
        }
        struct Classroom
        {
            public static string parameters = "number, seats_count";
            public string number;
            public int seats_count;
            public override string ToString()
            {
                return $"'{number}', {seats_count}";
            }
        }
        struct Employee
        {
            public static string parameters = "name, surname, patronymic, birthday," +
                " address, phone, gender, email, hiring, experience";
            public string name;
            public string surname;
            public string patronymic;
            public string birthday;
            public string address;
            public string phone;
            public bool gender;
            public string email;
            public int hiring;
            public int experience;
            public override string ToString()
            {
                return $"'{name}', '{surname}', '{patronymic}', '{birthday}', '{address}', '{phone}', " +
                    $"{gender}, '{email}', {hiring}, {experience}";
            }
        }
        struct Parent
        {
            public static string parameters = "name, surname, patronymic, birthday," +
                " job, phone, gender";
            public string name;
            public string surname;
            public string patronymic;
            public string birthday;
            public string job;
            public string phone;
            public bool gender;
            public override string ToString()
            {
                return $"'{name}', '{surname}', '{patronymic}', '{birthday}', '{job}', '{phone}', " +
                    $"{gender}";
            }
        }
        struct Pupil    
        {
            public static string parameters = "name, surname, patronymic, birthday," +
                " address, phone, gender, benefit, class_id, parents";
            public string name;
            public string surname;
            public string patronymic;
            public string birthday;
            public string address;
            public string phone;
            public bool gender;
            public bool benefit;
            public int class_id;
            public List<int> parents;

            private string get_parents()
            {
                string parents_id = string.Empty;
                foreach (var parent_id in parents)
                {
                    parents_id += parent_id + ",";
                }
                return parents_id.Substring(0, parents_id.Length - 1);
            }
            public override string ToString()
            {
                return $"'{name}', '{surname}', '{patronymic}', '{birthday}', '{address}', '{phone}', " +
                    $"{gender}, {benefit}, {class_id}, ARRAY[{get_parents()}]";
            }
        }
        struct Class
        {
            public int id;
            public int year;
            public Class(int id, int year)
            {
                this.id = id;
                this.year = year;
            }
        }
        static List<string> get_employees(int limit = 100)
        {

            var employees = new List<string>();
            var rand = new Random();
            while(limit-- != 0)
            {
                bool gender = rand.Next(0, 100) <= 50;
                var tmp = rand.Next(60, 99);
                var employee = new Employee //1960 - 1999
                {
                    name = gender ? femaleNames[rand.Next(0, femaleNames.Length)]
                    : maleNames[rand.Next(0, maleNames.Length)],
                    surname = surnames[rand.Next(0, surnames.Length- 1)],
                    patronymic = patronages[rand.Next(0, patronages.Length)] + (gender ? female : male),
                    birthday = "19" + tmp + "-0" + rand.Next(1, 9) + "-" + rand.Next(10, 28),
                    gender = gender,
                    address = get_address(rand),
                    email = get_email(rand),
                    phone = get_phone(rand),
                    experience = rand.Next(0, 5),
                    hiring = rand.Next(1900 + tmp + 18, DateTime.Now.Year + 1)
                };
                employees.Add(employee.ToString());
            }
            return employees;
        }
        static List<string> get_parents(int limit = 100)
        {
            var parents = new List<string>();
            var rand = new Random();
            while (limit-- != 0)
            {
                bool gender = rand.Next(0, 100) <= 50;
                var tmp = rand.Next(50, 80);
                var parent = new Parent //1950 - 1980
                {
                    name = gender ? femaleNames[rand.Next(0, femaleNames.Length)]
                    : maleNames[rand.Next(0, maleNames.Length)],
                    surname = surnames[rand.Next(0, surnames.Length - 1)],
                    patronymic = patronages[rand.Next(0, patronages.Length)] + (gender ? female : male),
                    birthday = "19" + tmp + "-0" + rand.Next(1, 9) + "-" + rand.Next(10, 28),
                    gender = gender,
                    job = $"Работа {limit}{tmp}",
                    phone = get_phone(rand)
                };
                parents.Add(parent.ToString());
                --limit;
            }
            return parents;
        }
        static List<string> get_pupils(int countInClass = 30)
        {
            var classes = get_classes();
            var pupils = new List<string>();
            var parents = get_records_id("parents");
            var rand = new Random();
            foreach(var class_ in classes)
            {
                for(int i = 0; i < countInClass; ++i)
                {
                    bool gender = rand.Next(0, 100) <= 50;
                    var yearBirthday = class_.year - 7;
                    var pupil = new Pupil
                    {
                        name = gender ? femaleNames[rand.Next(0, femaleNames.Length)]
                        : maleNames[rand.Next(0, maleNames.Length)],
                        surname = surnames[rand.Next(0, surnames.Length - 1)],
                        patronymic = patronages[rand.Next(0, patronages.Length)] + (gender ? female : male),
                        birthday = yearBirthday.ToString() + "-0" + rand.Next(1, 9) + "-" + rand.Next(10, 28),
                        gender = gender,
                        address = get_address(rand),
                        phone = get_phone(rand),
                        class_id = class_.id,
                        benefit = rand.Next(0, 100) <= 15,
                        parents = new List<int>()
                    };
                    for (int j = 0; j < rand.Next(1, 3); j++)
                    {
                        pupil.parents.Add(parents[rand.Next(0, parents.Count)]);
                    }
                    pupils.Add(pupil.ToString());
                }
            }
            return pupils;
        }
        static List<string> get_subjects()
        {
            var sybject = new List<string>();
            using (var sr = new System.IO.StreamReader("sbj.txt", Encoding.Default))
            {
                while (!sr.EndOfStream)
                {
                    var tmp = sr.ReadLine().Split(';');
                    sybject.Add(new Subject
                    {
                        subject = tmp[0],
                        is_elementary = int.Parse(tmp[1]) != 0
                    }.ToString());
                }
            }
            return sybject;
        }
        static List<string> get_classrooms()
        {
            var rand = new Random();
            var classrooms = new List<string>();
            for (int i = 5; i <= 100; ++i)
            {
                classrooms.Add(new Classroom { number = $"{i}", seats_count = rand.Next(20, 40) }.ToString());
                if (rand.Next(0, 100) <= 30)
                {
                    classrooms.Add(new Classroom { number = $"{i}a", seats_count = rand.Next(20, 40) }.ToString());
                }
            }
            return classrooms;
        }
        static string get_address(Random rand)
        {
            return $"ул. {streets[rand.Next(0, streets.Length)]}, д. {rand.Next(1, 100)}, кв. {rand.Next(1, 100)}";
        }
        static string get_email(Random rand)
        {
            string tmp = String.Empty;
            while(tmp.Length< 6)
            {
                tmp += (char)rand.Next(97, 122);
            }
            return $"{tmp}{rand.Next(1000, 9000)}@{domains[rand.Next(0, domains.Length)]}";
        }
        static string get_phone(Random rand)
        {
            return "7949" + rand.Next(10, 99) + rand.Next(10, 99) + rand.Next(100, 999);
        }    
    }   
}
