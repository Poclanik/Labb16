// Console.Write("Сколько студентов в группе? ");
// int studentCount = int.Parse(Console.ReadLine());
// int[] grades = new int[studentCount];
// for (int i = 0; i < grades.Length; i++)
// {
//     Console.Write($"Оценка студента {i + 1}:");
//     grades[i] = int.Parse(Console.ReadLine());
// }
// foreach(int grade in grades)
// {
//     Console.WriteLine(grade);
// }
// double count = grades.Sum();
// double medium = count/grades.Length;
// Console.WriteLine(medium);

using System.Drawing;

int[] points = {4,7,2,9,5};

for (int i = 0;i < points.Length; i++)
{
    if (points[i] < 10){
    points[i] = points[i] + 1;}
}
foreach(int point in points)
{
    Console.WriteLine(point);
}
