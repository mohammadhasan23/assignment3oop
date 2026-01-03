
using school.Abstracts;
using school.Class;
using school.Interfaces;

People emp1 = new Teacher(1011, "te,Ahmad", 30, 300, 10);

Console.WriteLine("People 1 Details:");
Console.WriteLine(emp1.DisplayPeopleDetails());

Teacher teacher = (Teacher)emp1;
Console.WriteLine($"Calculated Salary with Extra Shares: {teacher.CalculateSalary()}");
Console.WriteLine($"Calculated Salary with Extra Bounas: {teacher.CalculateBounas()}");
Console.WriteLine("--------------------------------------------");

People emp2 = new Teacher(1012, "te,amal", 31, 350, 5);
Teacher teacher_1 = (Teacher)emp2;
Console.WriteLine("People 2 Details:");
Console.WriteLine(emp2.DisplayPeopleDetails());

Console.WriteLine($"Calculated Salary with Extra Shares: {teacher_1.CalculateSalary()}");
Console.WriteLine($"Calculated Salary with Extra Bounas: {teacher_1.CalculateBounas()}");
Console.WriteLine("--------------------------------------------");

People emp3 = new Student(1013, "te,Mohammad", 12, 50, 8);
Console.WriteLine("People 3 Details:");
Console.WriteLine(emp3.DisplayPeopleDetails());

Student student = (Student)emp3;
Console.WriteLine($"Calculated Basic fees and class fees: {student.Calculatefees()}");
Console.WriteLine($"Calculated Fees after discount: {student.CalculateDiscount(50)}");
Console.WriteLine("--------------------------------------------");

People emp4 = new Student(1014, "te,Mahod", 13, 45, 9);
Console.WriteLine("People 4 Details:");
Console.WriteLine(emp4.DisplayPeopleDetails());

Student student_1 = (Student)emp4;
Console.WriteLine($"Calculated Basic fees and class fees: {student_1.Calculatefees()}");
Console.WriteLine($"Calculated Fees after discount: {student_1.CalculateDiscount(50)}");
Console.WriteLine("--------------------------------------------");
