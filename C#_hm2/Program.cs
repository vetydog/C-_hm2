namespace C__hm2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Task 1
            //int[] A = new int [5];
            //int[,] B = new int[3, 4];
            Random rand = new Random();

            //for (int i = 0; i < A.Length; i++) { 
            //Console.WriteLine("Enter number: ");
            //    A[i] = Int32.Parse(Console.ReadLine());
            //}

            //Console.WriteLine("\nArray A:");
            //for (int i = 0; i < A.Length; i++)
            //{
            //    Console.Write(A[i] + " ");
            //}

            //Console.WriteLine(A.Sum());
            //Console.WriteLine(A.Min());
            //Console.WriteLine(A.Max());
            //int product = 1;
            //int even = 0;
            //int odd = 0;
            //for (int i = 0; i<A.Length;i++)
            //{
            //    if(A[i] % 2 == 0)
            //    {
            //        even++;
            //    }
            //    else
            //    {
            //        odd++;
            //    }
            //    product *= A[i];
            //}

            //Console.WriteLine(product);
            //Console.WriteLine(even);
            //Console.WriteLine(odd);

            //for (int i = 0; i < B.GetLength(0); i++)
            //{
            //    for (int j = 0; j < B.GetLength(1); j++)
            //    {
            //        B[i, j] = rand.Next(1, 101);

            //    }

            //}

            //Console.WriteLine("\n\nMatrix B:");
            //for (int i = 0; i < B.GetLength(0); i++)
            //{
            //    for (int j = 0; j < B.GetLength(1); j++)
            //    {
            //        Console.Write(B[i, j] + " ");
            //    }
            //    Console.WriteLine();
            //}

            //int max =  B[0,0];
            //int min = B[0, 0];
            //int product2 = 1;
            //int sum2 = 0;
            //int even2 = 0;
            //int odd2 = 0;

            //for (int i = 0; i < B.GetLength(0); i++)
            //{
            //    for (int j = 0; j < B.GetLength(1); j++)
            //    {
            //        if (B[i,j]> max)
            //        {
            //            max = B[i,j];
            //        }

            //        if (B[i,j]< min)
            //        {
            //            min = B[i,j];
            //        }
            //        product2 *= B[i, j];
            //        sum2 += B[i,j];

            //        if (B[i, j] % 2 == 0)
            //        {
            //            even2++;
            //        }
            //        else
            //        {
            //            odd2++;
            //        }
            //    }

            //}
            //Console.WriteLine(max);
            //Console.WriteLine(min);
            //Console.WriteLine(product2);
            //Console.WriteLine(sum2);
            //Console.WriteLine(even2);
            //Console.WriteLine(odd2);

            //Task 2

            //int[,] C = new int[5, 5];



            //for (int i = 0; i < C.GetLength(0); i++)
            //{
            //    for (int j = 0; j < C.GetLength(1); j++)
            //    {
            //        C[i, j] = rand.Next(-100, 101);

            //    }

            //}

            //Console.WriteLine("\n\nMatrix B:");
            //for (int i = 0; i < C.GetLength(0); i++)
            //{
            //    for (int j = 0; j < C.GetLength(1); j++)
            //    {
            //        Console.Write(C[i, j] + " ");
            //    }
            //    Console.WriteLine();
            //}

            //int max = C[0, 0];
            //int min = C[0, 0];
            //int sum = 0;
            //for (int i = 0; i < C.GetLength(0); i++)
            //{
            //    for (int j = 0; j < C.GetLength(1); j++)
            //    {
            //        if (C[i, j] > max)
            //        {
            //            max = C[i, j];
            //        }

            //        if (C[i, j] < min)
            //        {
            //            min = C[i, j];
            //        }
            //    }
            //}
            //for (int i = 0; i < C.GetLength(0); i++)
            //{
            //    for (int j = 0; j < C.GetLength(1); j++)
            //    {
            //        if (C[i, j] > min && C[i, j] < max)
            //        {
            //            sum += C[i, j];
            //        }
            //    }
            //}
            //Console.WriteLine(sum);

            //TASK 3

            //Console.Write("Enter a string: ");
            //string text = Console.ReadLine();

            //Console.Write("Enter shift: ");
            //int shift = int.Parse(Console.ReadLine());

            //string result = "";
            //string result2 = "";

            //foreach (char c in text)
            //{
            //    char ens = (char)(c + shift);
            //    result += ens;
            //}

            //Console.WriteLine(result);

            //foreach (char c in result)
            //{
            //    char ens = (char)(c - shift);
            //    result2 += ens;
            //} 
            //Console.WriteLine(result2);

            //Task 4 

            //int[,] A = new int[2, 3];
            //int[,] B = new int[2, 3];

            //int[,] D = new int[3, 2];

            //for (int i = 0; i < A.GetLength(0); i++)
            //{
            //    for (int j = 0; j < A.GetLength(1); j++)
            //    {
            //        A[i, j] = rand.Next(1, 101);
            //    }
            //}

            //for (int i = 0; i < B.GetLength(0); i++)
            //{
            //    for (int j = 0; j < B.GetLength(1); j++)
            //    {
            //        B[i, j] = rand.Next(-100, 101);
            //    }
            //}


            //for (int i = 0; i < D.GetLength(0); i++)
            //{
            //    for (int j = 0; j < D.GetLength(1); j++)
            //    {
            //        D[i, j] = rand.Next(-100, 101);
            //    }
            //}


            //Console.WriteLine("Matrix A:");
            //for (int i = 0; i < A.GetLength(0); i++)
            //{
            //    for (int j = 0; j < A.GetLength(1); j++)
            //    {
            //        Console.Write(A[i, j] + "\t");
            //    }
            //    Console.WriteLine();
            //}


            //Console.WriteLine("\nMatrix B:");
            //for (int i = 0; i < B.GetLength(0); i++)
            //{
            //    for (int j = 0; j < B.GetLength(1); j++)
            //    {
            //        Console.Write(B[i, j] + "\t");
            //    }
            //    Console.WriteLine();
            //}

            //int number = 5;
            //int[,] C1 = new int[2, 3];

            //for (int i = 0; i < A.GetLength(0); i++)
            //{
            //    for (int j = 0; j < A.GetLength(1); j++)
            //    {
            //        C1[i, j] = A[i, j] * number;
            //    }
            //}

            //Console.WriteLine("\nA * 5:");
            //for (int i = 0; i < C1.GetLength(0); i++)
            //{
            //    for (int j = 0; j < C1.GetLength(1); j++)
            //    {
            //        Console.Write(C1[i, j] + "\t");
            //    }
            //    Console.WriteLine();
            //}


            //int[,] C2 = new int[2, 3];

            //for (int i = 0; i < A.GetLength(0); i++)
            //{
            //    for (int j = 0; j < A.GetLength(1); j++)
            //    {
            //        C2[i, j] = A[i, j] + B[i, j];
            //    }
            //}

            //Console.WriteLine("\nA + B:");
            //for (int i = 0; i < C2.GetLength(0); i++)
            //{
            //    for (int j = 0; j < C2.GetLength(1); j++)
            //    {
            //        Console.Write(C2[i, j] + "\t");
            //    }
            //    Console.WriteLine();
            //}


            //Console.WriteLine("\nMatrix D:");
            //for (int i = 0; i < D.GetLength(0); i++)
            //{
            //    for (int j = 0; j < D.GetLength(1); j++)
            //    {
            //        Console.Write(D[i, j] + "\t");
            //    }
            //    Console.WriteLine();
            //}

            //int[,] C3 = new int[2, 2];

            //for (int i = 0; i < C3.GetLength(0); i++)
            //{
            //    for (int j = 0; j < C3.GetLength(1); j++)
            //    {
            //        for (int k = 0; k < A.GetLength(1); k++)
            //        {
            //            C3[i, j] += A[i, k] * D[k, j];
            //        }
            //    }
            //}

            //Console.WriteLine("\nA * D:");
            //for (int i = 0; i < C3.GetLength(0); i++)
            //{
            //    for (int j = 0; j < C3.GetLength(1); j++)
            //    {
            //        Console.Write(C3[i, j] + "\t");
            //    }
            //    Console.WriteLine();
            //}

            //Task 5

            //Console.Write("Enter expression: ");
            //string expression = Console.ReadLine();

            //int result = 0;
            //string number = "";
            //char operation = '+';

            //for (int i = 0; i < expression.Length; i++)
            //{
            //    if (expression[i] != '+' && expression[i] != '-')
            //    {
            //        number += expression[i];
            //    }
            //    else
            //    {
            //        int n = int.Parse(number);

            //        if (operation == '+')
            //            result += n;
            //        else
            //            result -= n;

            //        operation = expression[i];
            //        number = "";
            //    }
            //}


            //int last = int.Parse(number);

            //if (operation == '+')
            //    result += last;
            //else
            //    result -= last;

            //Console.WriteLine("Result = " + result);

            //Task 6

            //Console.Write("Enter text: ");
            //string text = Console.ReadLine();

            //char[] chars = text.ToCharArray();

            //chars[0] = char.ToUpper(chars[0]);

            //for (int i = 1; i < chars.Length; i++)
            //{
            //    if (chars[i - 1] == '.' && chars[i] == ' ')
            //    {
            //        chars[i + 1] = char.ToUpper(chars[i + 1]);
            //    }
            //}

            //string result = new string(chars);

            //Console.WriteLine(result);

            //TAsk 7

            //Console.Write("Enter text: ");
            //string text = Console.ReadLine();

            //Console.Write("Enter forbidden word: ");
            //string word = Console.ReadLine();

            //int count = 0;
            //int index = text.IndexOf(word);

            //while (index != -1)
            //{
            //    count++;
            //    index = text.IndexOf(word, index + word.Length);
            //}

            //string stars = "";

            //for (int i = 0; i < word.Length; i++)
            //{
            //    stars += "*";
            //}

            //text = text.Replace(word, stars);

            //Console.WriteLine("\nModified text:");
            //Console.WriteLine(text);

            //Console.WriteLine("\nStatistics:");
            //Console.WriteLine("Forbidden word: " + word);
            //Console.WriteLine("Number of replacements: " + count);

            //Task 8 
            //if (args.Length != 2)
            //{
            //    Console.WriteLine("Usage: program.exe text shift");
            //    return;
            //}

            //string text = args[0];
            //int shift = int.Parse(args[1]);

            //string result = "";

            //foreach (char c in text)
            //{
            //    if (c >= 'A' && c <= 'Z')
            //    {
            //        result += (char)((c - 'A' + shift) % 26 + 'A');
            //    }
            //    else if (c >= 'a' && c <= 'z')
            //    {
            //        result += (char)((c - 'a' + shift) % 26 + 'a');
            //    }
            //    else
            //    {
            //        result += c;
            //    }
            //}

            //Console.WriteLine("Encrypted text: " + result);

            //Task 9
            //if (args.Length != 3)
            //{
            //    Console.WriteLine("Usage: program.exe rows cols multiplier");
            //    return;
            //}


            //int rows = int.Parse(args[0]);
            //int cols = int.Parse(args[1]);
            //int number = int.Parse(args[2]);

            //int[,] A = new int[rows, cols];

            //for (int i = 0; i < A.GetLength(0); i++)
            //{
            //    for (int j = 0; j < A.GetLength(1); j++)
            //    {
            //        A[i, j] = rand.Next(1, 10);
            //        Console.Write(A[i, j] + " ");
            //    }
            //    Console.WriteLine();
            //}

            //Console.WriteLine("\nAfter multiplication:");

            //for (int i = 0; i < A.GetLength(0); i++)
            //{
            //    for (int j = 0; j < A.GetLength(1); j++)
            //    {
            //        A[i, j] *= number;
            //        Console.Write(A[i, j] + " ");
            //    }
            //    Console.WriteLine();
            //}










        }



    }
}
