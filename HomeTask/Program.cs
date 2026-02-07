//Task 1


// int n;
// n = Convert.ToInt32(Console.ReadLine());

// if (n <= 100)
// {
//     Console.Write(n + (n * 5 / 100));
// }
// else if (n > 100 && n <= 200)
// {
//     Console.Write(n + (n * 5 / 100));
// }
// else 

// {
//     Console.Write(n + (n * 10 / 100));
// }

//Task2


// int n = Convert.ToInt32(Console.ReadLine());
// int [] arr = new int[n];
// int zarb = 1;
// for(int i=0; i<n; i++)
// {
//     arr[i] =Convert.ToInt32( Console.ReadLine());
// }

// for(int i=0; i<n; i++)
//     {
//     if (i > 0)
//     {
//         Console.Write("*");   
//     }         
//       Console.Write(arr[i]);
//         zarb *= arr[i];
//     }
//     Console.Write(" = ");
//     Console.Write(zarb); 


//Task3

// int n = Convert.ToInt32(Console.ReadLine());
// int[] arr = new int[n];

// for (int i = 0; i < n; i++)
// {
//     arr[i] = Convert.ToInt32(Console.ReadLine());
// }

// int max = n;
// for (int i = 1; i < arr.Length; i++)
// {

//     if (arr[i] > arr[max])
//     {
//         max = i;
//     }
// }

// Console.Write(max);

//Task 4

// int n = Convert.ToInt32(Console.ReadLine());
// int[] arr = new int[n];

// for (int i = 0; i < n; i++)
// {
//     arr[i] = Convert.ToInt32(Console.ReadLine());
// }

// Array.Sort(arr);

// for (int i = 1; i < n; i++)
// {
//     if (arr[i] != arr[i - 1] && arr[i] != arr[i + 1])
//     {
//         Console.Write(arr[i] + " ");

//     }
// }

//Task5

// int n = Convert.ToInt32(Console.ReadLine());
// int[] arr = new int[n];
// for (int i = 0; i < n; i++)
// {
//     arr[i] = Convert.ToInt32(Console.ReadLine());
// }

// int min = 0;
// for (int i = 1; i < arr.Length; i++)
// {
//     if (arr[i] < arr[min])
//     {
//         min = i;
//     }
// }
// Console.WriteLine(min);


//Task6

// int n = Convert.ToInt32(Console.ReadLine());
// int[] arr = new int[n];

// for (int i = 0; i < n; i++)
// {
//     arr[i] = Convert.ToInt32(Console.ReadLine());
// }
// int cnt = 0;
// for (int i = 1; i < n; i++)
// {
//     if (arr[i] > arr[i - 1] && arr[i] > arr[i + 1])
//     {
//       cnt++;      
//     }
// }
// System.Console.WriteLine(cnt);

//Task7

// int n = int.Parse(Console.ReadLine());
// int[] arr = new int[n];

// for (int i = 0; i < n; i++)
//     arr[i] = int.Parse(Console.ReadLine());

// for (int i = 0; i < n - 1; i++)
// {
//     if ((arr[i] > 0 && arr[i + 1] > 0) || (arr[i] < 0 && arr[i + 1] < 0))
//     {
//         Console.WriteLine(arr[i] + " " + arr[i + 1]);
//     }
// }

//Task8

// int n = int.Parse(Console.ReadLine());
// int[] arr = new int[n];

// for (int i = 0; i < n; i++)
// {
//     arr[i] = Convert.ToInt32(Console.ReadLine());
// }
// for (int i = 0; i < arr.Length; i++)
// {
//     if (arr[i] % 2 != 0)
//         Console.WriteLine(i);
// }


//Task9

// int n = int.Parse(Console.ReadLine());
// int[] a = new int[n];

// for (int i = 0; i < n; i++)
//     arr[i] = int.Parse(Console.ReadLine());

// int a = int.Parse(Console.ReadLine());
// int b = int.Parse(Console.ReadLine());

// for (int i = a; i <= b; i++)
// {
//     if (a[i] % 2 != 0)
//         Console.WriteLine(arr[i]);
// }


//Task 10

// int n = int.Parse(Console.ReadLine());
// int[] arr = new int[n];

// for (int i = 0; i < n; i++)
//     arr[i] = int.Parse(Console.ReadLine());

// for (int i = 0; i < n; i++)
// {
//     if (arr[i] % 2 != 0)
//         Console.WriteLine(arr[i] * arr[i]);
// }








