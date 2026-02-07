//Task1

// int max = int.MinValue;
// for(; ;)
// {

//     int n = Convert.ToInt32(Console.ReadLine());
//     if(n == 0)break;
//     if (n > max)
//     {
//         max = n;
//     }
// }
// Console.WriteLine(max);


//Task2

// int a = Convert.ToInt32(Console.ReadLine());
// int n = Convert.ToInt32(Console.ReadLine());
// double cnt = 1;

// for (int i = 1; i <= n; i++)
// {
//     cnt = cnt + Math.Pow(a , i);
// }
// Console.WriteLine(cnt);

//Task 3

// int sum = 0;
// int a = Convert.ToInt32(Console.ReadLine());
// while (true)
// {
//     int b = Convert.ToInt32(Console.ReadLine());
//     if (a == 0 & b == 0) break;
//     if (a != 0)
//     {
//         sum += a;
//     }
//     a = b;
// }
// Console.WriteLine(sum);

//Task4

// int n = int.Parse(Console.ReadLine());
// int[] arr = new int[n];

// for (int i = 0; i < n; i++)
// {
//     arr[i] = Convert.ToInt32(Console.ReadLine());
// }

// for (int i = 0; i < n - 1; i++)
// {
//     if ((arr[i] > 0 && arr[i + 1] > 0) || (arr[i] < 0 && arr[i + 1] < 0))
//     {
//         Console.WriteLine("Yes");
//         return;
//     }
// }
// Console.WriteLine("No");

//Task6

// int n = int.Parse(Console.ReadLine());
// int min = int.MaxValue;

// int[] arr = new int[n];

// for (int i = 0; i < n; i++)
// {
  
//     arr[i] = Convert.ToInt32( Console.ReadLine());
    
//     if(arr[i] < min)
//     {
//         min = arr[i];
//     }  
// }
// Console.WriteLine(min);

















