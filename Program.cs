// using System.Runtime.InteropServices;
// Console.WriteLine($"Логических процессоров:{Environment.ProcessorCount}");
// Console.WriteLine($"архитектура процесса:{RuntimeInformation.ProcessArchitecture}");
// Console.WriteLine($"64-битный процесс:{Environment.Is64BitProcess}");


// using System.Diagnostics;
// Console.WriteLine($"Логических процессоров:{Environment.ProcessorCount}");
// Console.WriteLine("Запуск вычислений...");
// Stopwatch timer = Stopwatch.StartNew();
// long result = 0;
// while (timer.Elapsed.TotalSeconds < 5)
// {
//     for (int i = 0; i < 1_000_000; i++)
//     {
//         result += i * i;
//     }
// }
// Console.WriteLine($"Результат:{result}");
// Console.WriteLine("Готово.");

// using System.Diagnostics;
// int threadCount = 8;
// Console.WriteLine($"потоков запущено:{threadCount}");
// Console.WriteLine("запуск вычислений...");

// Thread[] threads = new Thread[threadCount];
// for (int i = 0; i < threadCount; i++)
// {
//     threads[i] = new Thread(() =>
//     {
//         long result = 0;
//         Stopwatch timer = Stopwatch.StartNew();
//         while (timer.Elapsed.TotalSeconds < 5)
//         {
//             for (int j = 0; i < 1_000_000; j++)
//             {
//                 result += j * j;
//             }
//         }

//     });
//     threads[i].Start();
// }

// foreach (Thread thread in threads)
// {
//     thread.Join();
// }
// Console.WriteLine("Все потоки завершили работу.");
