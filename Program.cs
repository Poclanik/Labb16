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

// int[] grades = {4, 5, 3, 5, 4, 2};
// Array.Sort(grades);

// foreach(int grade in grades)
// {
//     Console.WriteLine(grade);
// }

//*b

// int[] list = {4,5,-1,3,-2,0};
// for(int i = 0; i < list.Length; i++)
//     {if(list[i] < 0)
//         {list[i] = 0;}
//     }
// foreach (int j in list)
// {
//     Console.WriteLine(j);
// }

//*B
// int[] numbers = {3, 5, 2, 3, 5,6,0};

// for(int i = 0; i < numbers.Length - 1; i++)
// {
//     for(int j = 0;j < numbers.Length - 1; j++)
//     {
//         if(numbers[j] < numbers[j+1])
//         {int temp = numbers[j];
//         numbers[j] = numbers[j+1];
//         numbers[j+1] = temp;}
//     }
// }
// foreach(int number in numbers)
// {
//     Console.WriteLine(number);
// }

//** 1
// int [] Massiv = new int[5];
// for (int i = 0;i < Massiv.Length; i++)
// {
//     Massiv[i] = i + 1;
// }
// Console.WriteLine(Massiv.Sum());

//**10
int [] numbers = {1,2,4,7,11,8};
int maxcount = 0;
int secondcount = 0;
    foreach(int j in numbers){
        if(j > maxcount){secondcount = maxcount; maxcount = j;}
        else if(j < maxcount && j > secondcount){ secondcount = j;}}

Console.WriteLine(secondcount);