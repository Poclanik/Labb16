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

// using System.Drawing;

// int[] points = {4,7,2,9,5};

// for (int i = 0;i < points.Length; i++)
// {
//     if (points[i] < 10){
//     points[i] = points[i] + 1;}
// }
// foreach(int point in points)
// {
//     Console.WriteLine(point);
// }

// int []grades = {4, 5, 3, 5, 4, 2};

// for (int i = 0; i < grades.Length - 1; i++)
// {
//     for (int j = 0; j < grades.Length - 1 - i; j++)
//     {
//         if (grades[j]< grades[j + 1])
//         {
//          int temp = grades[j];
//          grades[j] = grades[j+1];
//          grades[j+1] = temp;   
//         }
//     }
// }

// foreach(int grade in grades)
// {
//     Console.WriteLine(grade);
// }

// int[] GenerateScheduleSlotsc(int lessonsCount)
// {
//     int[]slots = new int[lessonsCount];

//     for(int i = 0; i < lessonsCount; i++)
//     {
//         slots[i] = i + 1;
//     }

//     return slots;
// }

// int[] GenerateEvenSlots(int lessonsCount)
//     { int[] lots = new int[lessonsCount];
//     for(int i=0; i<lessonsCount;i++)
//     {
//       for (int j = i + 1; j < lessonsCount; j++)
//         {
//             if (j % 2 == 0)
//             {
//                 lots[i]=0+j;break;
//             }

//         }
//     }    
//         return lots;
    
//     }


// int[]slots = GenerateScheduleSlotsc(6);
// int[]lots = GenerateEvenSlots(7);


// foreach(int slot in slots){Console.WriteLine(slot);}
// Console.WriteLine("sdssd");
// foreach(int i in lots){Console.WriteLine(i);}
