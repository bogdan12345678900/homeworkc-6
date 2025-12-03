// class Program
// {
//     static char[,] board = new char[3, 3];
//     static char playerMark = 'X';
//     static char computerMark = 'O';
//     static Random random = new Random();
//
//     static void Main()
//     {
//         Console.OutputEncoding = System.Text.Encoding.UTF8;
//         InitBoard();
//         bool playerTurn = random.Next(2) == 0;
//         Console.WriteLine(playerTurn
//             ? "Первым ходит игрок (X)."
//             : "Первым ходит компьютер (O).");
//
//         while (true)
//         {
//             Console.Clear();
//             PrintBoard();
//
//             if (playerTurn)
//             {
//                 Console.WriteLine("Ход игрока (X):");
//                 PlayerMove();
//             }
//             else
//             {
//                 Console.WriteLine("Ход компьютера (O):");
//                 ComputerMove();
//             }
//
//             if (CheckWin(playerTurn ? playerMark : computerMark))
//             {
//                 Console.Clear();
//                 PrintBoard();
//                 Console.WriteLine(playerTurn ? "Победил игрок!" : "Победил компьютер!");
//                 break;
//             }
//
//             if (IsBoardFull())
//             {
//                 Console.Clear();
//                 PrintBoard();
//                 Console.WriteLine("Ничья!");
//                 break;
//             }
//
//             playerTurn = !playerTurn;
//         }
//
//         Console.WriteLine("Игра окончена. Нажмите любую клавишу...");
//         Console.ReadKey();
//     }
//
//     static void InitBoard()
//     {
//         for (int i = 0; i < 3; i++)
//         for (int j = 0; j < 3; j++)
//             board[i, j] = ' ';
//     }
//
//     static void PrintBoard()
//     {
//         Console.WriteLine("  1 2 3");
//         for (int i = 0; i < 3; i++)
//         {
//             Console.Write((i + 1) + " ");
//             for (int j = 0; j < 3; j++)
//             {
//                 Console.Write(board[i, j]);
//                 if (j < 2) Console.Write("|");
//             }
//
//             Console.WriteLine();
//             if (i < 2) Console.WriteLine("  -----");
//         }
//     }
//
//     static void PlayerMove()
//     {
//         while (true)
//         {
//             Console.Write("Введите строку (1-3): ");
//             string rowStr = Console.ReadLine();
//             Console.Write("Введите столбец (1-3): ");
//             string colStr = Console.ReadLine();
//
//             if (!int.TryParse(rowStr, out int row) ||
//                 !int.TryParse(colStr, out int col) ||
//                 row < 1 || row > 3 || col < 1 || col > 3)
//             {
//                 Console.WriteLine("Неверный ввод. Попробуйте ещё раз.");
//                 continue;
//             }
//
//             row--;
//             col--;
//
//             if (board[row, col] != ' ')
//             {
//                 Console.WriteLine("Клетка занята. Попробуйте ещё раз.");
//                 continue;
//             }
//
//             board[row, col] = playerMark;
//             break;
//         }
//     }
//
//     static void ComputerMove()
//     {
//         int row, col;
//         do
//         {
//             row = random.Next(3);
//             col = random.Next(3);
//         } while (board[row, col] != ' ');
//
//         board[row, col] = computerMark;
//     }
//
//     static bool CheckWin(char mark)
//     {
//         for (int i = 0; i < 3; i++)
//         {
//             if (board[i, 0] == mark && board[i, 1] == mark && board[i, 2] == mark) return true;
//             if (board[0, i] == mark && board[1, i] == mark && board[2, i] == mark) return true;
//         }
//         
//         if (board[0, 0] == mark && board[1, 1] == mark && board[2, 2] == mark) return true;
//         if (board[0, 2] == mark && board[1, 1] == mark && board[2, 0] == mark) return true;
//
//         return false;
//     }
//
//     static bool IsBoardFull()
//     {
//         for (int i = 0; i < 3; i++)
//         for (int j = 0; j < 3; j++)
//             if (board[i, j] == ' ')
//                 return false;
//         return true;
//     }
// }


//                                            2

// class Program
// {
//     static char[,] board = new char[3, 3];
//     static char player1Mark = 'X';
//     static char player2Mark = 'O';
//     static Random random = new Random();
//
//     static void Main()
//     {
//         Console.OutputEncoding = System.Text.Encoding.UTF8;
//
//         Console.WriteLine("Крестики-Нолики");
//         Console.WriteLine("1 - Игрок против компьютера");
//         Console.WriteLine("2 - Игрок против игрока");
//         Console.Write("Ваш выбор: ");
//         string modeStr = Console.ReadLine();
//         bool vsComputer = modeStr == "1";
//         InitBoard();
//         bool player1Turn = random.Next(2) == 0;
//         Console.WriteLine(player1Turn
//             ? "Первым ходит игрок 1 (X)."
//             : (vsComputer ? "Первым ходит компьютер (O)." : "Первым ходит игрок 2 (O)."));
//
//         Console.WriteLine("Нажмите любую клавишу для начала...");
//         Console.ReadKey();
//
//         while (true)
//         {
//             Console.Clear();
//             PrintBoard();
//
//             if (vsComputer)
//             {
//                 if (player1Turn)
//                 {
//                     Console.WriteLine("Ход игрока (X):");
//                     PlayerMove(player1Mark);
//                 }
//                 else
//                 {
//                     Console.WriteLine("Ход компьютера (O):");
//                     ComputerMove(player2Mark);
//                 }
//             }
//             else
//             {
//                 if (player1Turn)
//                 {
//                     Console.WriteLine("Ход игрока 1 (X):");
//                     PlayerMove(player1Mark);
//                 }
//                 else
//                 {
//                     Console.WriteLine("Ход игрока 2 (O):");
//                     PlayerMove(player2Mark);
//                 }
//             }
//
//             char currentMark = player1Turn ? player1Mark : player2Mark;
//
//             if (CheckWin(currentMark))
//             {
//                 Console.Clear();
//                 PrintBoard();
//                 if (vsComputer)
//                     Console.WriteLine(player1Turn ? "Победил игрок!" : "Победил компьютер!");
//                 else
//                     Console.WriteLine(player1Turn ? "Победил игрок 1!" : "Победил игрок 2!");
//                 break;
//             }
//
//             if (IsBoardFull())
//             {
//                 Console.Clear();
//                 PrintBoard();
//                 Console.WriteLine("Ничья!");
//                 break;
//             }
//
//             player1Turn = !player1Turn;
//         }
//
//         Console.WriteLine("Игра окончена. Нажмите любую клавишу...");
//         Console.ReadKey();
//     }
//
//     static void InitBoard()
//     {
//         for (int i = 0; i < 3; i++)
//         for (int j = 0; j < 3; j++)
//             board[i, j] = ' ';
//     }
//
//     static void PrintBoard()
//     {
//         Console.WriteLine("  1 2 3");
//         for (int i = 0; i < 3; i++)
//         {
//             Console.Write((i + 1) + " ");
//             for (int j = 0; j < 3; j++)
//             {
//                 Console.Write(board[i, j]);
//                 if (j < 2) Console.Write("|");
//             }
//
//             Console.WriteLine();
//             if (i < 2) Console.WriteLine("  -----");
//         }
//     }
//
//     static void PlayerMove(char mark)
//     {
//         while (true)
//         {
//             Console.Write("Введите строку (1-3): ");
//             string rowStr = Console.ReadLine();
//             Console.Write("Введите столбец (1-3): ");
//             string colStr = Console.ReadLine();
//
//             if (!int.TryParse(rowStr, out int row) ||
//                 !int.TryParse(colStr, out int col) ||
//                 row < 1 || row > 3 || col < 1 || col > 3)
//             {
//                 Console.WriteLine("Неверный ввод. Попробуйте ещё раз.");
//                 continue;
//             }
//
//             row--;
//             col--;
//
//             if (board[row, col] != ' ')
//             {
//                 Console.WriteLine("Клетка уже занята. Попробуйте ещё раз.");
//                 continue;
//             }
//
//             board[row, col] = mark;
//             break;
//         }
//     }
//
//     static void ComputerMove(char mark)
//     {
//         int row, col;
//         do
//         {
//             row = random.Next(3);
//             col = random.Next(3);
//         } while (board[row, col] != ' ');
//
//         board[row, col] = mark;
//     }
//
//     static bool CheckWin(char mark)
//     {
//         for (int i = 0; i < 3; i++)
//         {
//             if (board[i, 0] == mark && board[i, 1] == mark && board[i, 2] == mark) return true;
//             if (board[0, i] == mark && board[1, i] == mark && board[2, i] == mark) return true;
//         }
//         if (board[0, 0] == mark && board[1, 1] == mark && board[2, 2] == mark) return true;
//         if (board[0, 2] == mark && board[1, 1] == mark && board[2, 0] == mark) return true;
//         return false;
//     }
//
//     static bool IsBoardFull()
//     {
//         for (int i = 0; i < 3; i++)
//         for (int j = 0; j < 3; j++)
//             if (board[i, j] == ' ')
//                 return false;
//         return true;
//     }
// }


//                                                    3


// class Program
// {
//     static Dictionary<char, string> textToMorse = new Dictionary<char, string>
//     {
//         ['A'] = ".-",
//         ['B'] = "-...",
//         ['C'] = "-.-.",
//         ['D'] = "-..",
//         ['E'] = ".",
//         ['F'] = "..-.",
//         ['G'] = "--.",
//         ['H'] = "....",
//         ['I'] = "..",
//         ['J'] = ".---",
//         ['K'] = "-.-",
//         ['L'] = ".-..",
//         ['M'] = "--",
//         ['N'] = "-.",
//         ['O'] = "---",
//         ['P'] = ".--.",
//         ['Q'] = "--.-",
//         ['R'] = ".-.",
//         ['S'] = "...",
//         ['T'] = "-",
//         ['U'] = "..-",
//         ['V'] = "...-",
//         ['W'] = ".--",
//         ['X'] = "-..-",
//         ['Y'] = "-.--",
//         ['Z'] = "--..",
//         ['0'] = "-----",
//         ['1'] = ".----",
//         ['2'] = "..---",
//         ['3'] = "...--",
//         ['4'] = "....-",
//         ['5'] = ".....",
//         ['6'] = "-....",
//         ['7'] = "--...",
//         ['8'] = "---..",
//         ['9'] = "----.",
//         [' '] = "/"
//     };
//
//     static void Main()
//     {
//         Console.OutputEncoding = System.Text.Encoding.UTF8;
//
//         Console.WriteLine("Перевод текста в азбуку Морзе");
//         Console.Write("Введите текст: ");
//         string text = Console.ReadLine();
//
//         string morse = ConvertTextToMorse(text);
//         Console.WriteLine("Результат (Морзе):");
//         Console.WriteLine(morse);
//
//         Console.WriteLine("Нажмите любую клавишу...");
//         Console.ReadKey();
//     }
//
//     static string ConvertTextToMorse(string text)
//     {
//         if (string.IsNullOrEmpty(text))
//             return string.Empty;
//
//         text = text.ToUpper();
//         var result = new System.Text.StringBuilder();
//
//         for (int i = 0; i < text.Length; i++)
//         {
//             char c = text[i];
//
//             if (textToMorse.ContainsKey(c))
//             {
//                 result.Append(textToMorse[c]);
//                 if (i < text.Length - 1)
//                     result.Append(" ");
//             }
//             else
//             {
//             }
//         }
//
//         return result.ToString();
//     }
// }

//                                       4


// class EvenGenerator
// {
//     private int current;
//
//     public EvenGenerator(int start = 0)
//     {
//         current = (start % 2 == 0) ? start : start + 1;
//     }
//
//     public int Next()
//     {
//         int result = current;
//         current += 2;
//         return result;
//     }
// }
// class OddGenerator
// {
//     private int current;
//
//     public OddGenerator(int start = 1)
//     {
//         current = (start % 2 != 0) ? start : start + 1;
//     }
//
//     public int Next()
//     {
//         int result = current;
//         current += 2;
//         return result;
//     }
// }
// class PrimeGenerator
// {
//     private int current;
//
//     public PrimeGenerator(int start = 2)
//     {
//         current = start < 2 ? 2 : start;
//     }
//
//     public int Next()
//     {
//         int n = current;
//         while (!IsPrime(n))
//         {
//             n++;
//         }
//
//         current = n + 1;
//         return n;
//     }
//
//     private bool IsPrime(int n)
//     {
//         if (n < 2) return false;
//         if (n == 2) return true;
//         if (n % 2 == 0) return false;
//
//         int limit = (int)Math.Sqrt(n);
//         for (int i = 3; i <= limit; i += 2)
//         {
//             if (n % i == 0) return false;
//         }
//
//         return true;
//     }
// }
// class FibonacciGenerator
// {
//     private long a;
//     private long b;
//
//     public FibonacciGenerator()
//     {
//         a = 0;
//         b = 1;
//     }
//
//     public long Next()
//     {
//         long result = a;
//         long temp = a + b;
//         a = b;
//         b = temp;
//         return result;
//     }
// }
// class Program
// {
//     static void Main()
//     {
//         Console.OutputEncoding = System.Text.Encoding.UTF8;
//
//         var evenGen = new EvenGenerator();
//         var oddGen = new OddGenerator();
//         var primeGen = new PrimeGenerator();
//         var fibGen = new FibonacciGenerator();
//         Console.WriteLine("Первые 5 чётных:");
//         for (int i = 0; i < 5; i++)
//             Console.Write(evenGen.Next() + " ");
//         Console.WriteLine();
//         Console.WriteLine("Первые 5 нечётных:");
//         for (int i = 0; i < 5; i++)
//             Console.Write(oddGen.Next() + " ");
//         Console.WriteLine();
//         Console.WriteLine("Первые 5 простых:");
//         for (int i = 0; i < 5; i++)
//             Console.Write(primeGen.Next() + " ");
//         Console.WriteLine();
//         Console.WriteLine("Первые 7 чисел Фибоначчи:");
//         for (int i = 0; i < 7; i++)
//             Console.Write(fibGen.Next() + " ");
//         Console.WriteLine();
//         Console.WriteLine("Нажмите любую клавишу...");
//         Console.ReadKey();
//     }
// }


//                                                               5

// class TriangleDrawer
// {
//     public void Draw(int height)
//     {
//         if (height <= 0) return;
//
//         for (int i = 1; i <= height; i++)
//         {
//             for (int s = 0; s < height - i; s++)
//                 Console.Write(" ");
//             for (int j = 0; j < 2 * i - 1; j++)
//                 Console.Write("*");
//
//             Console.WriteLine();
//         }
//     }
// }
//
// class RectangleDrawer
// {
//     public void Draw(int width, int height)
//     {
//         if (width <= 0 || height <= 0) return;
//
//         for (int i = 0; i < height; i++)
//         {
//             for (int j = 0; j < width; j++)
//                 Console.Write("*");
//             Console.WriteLine();
//         }
//     }
// }
//
// class SquareDrawer
// {
//     public void Draw(int size)
//     {
//         if (size <= 0) return;
//
//         for (int i = 0; i < size; i++)
//         {
//             for (int j = 0; j < size; j++)
//                 Console.Write("*");
//             Console.WriteLine();
//         }
//     }
// }
//
// class Program
// {
//     static void Main()
//     {
//         Console.OutputEncoding = System.Text.Encoding.UTF8;
//
//         var triangle = new TriangleDrawer();
//         var rect = new RectangleDrawer();
//         var square = new SquareDrawer();
//
//         Console.WriteLine("Треугольник (высота 4):");
//         triangle.Draw(4);
//
//         Console.WriteLine("\nПрямоугольник (5 x 3):");
//         rect.Draw(5, 3);
//
//         Console.WriteLine("\nКвадрат (размер 4):");
//         square.Draw(4);
//
//         Console.WriteLine("\nНажмите любую клавишу...");
//         Console.ReadKey();
//     }
// }

//                                              6


// class NumberGuesser
// {
//     private int min;
//     private int max;
//
//     public NumberGuesser(int min, int max)
//     {
//         this.min = min;
//         this.max = max;
//     }
//
//     public void Play()
//     {
//         Console.WriteLine($"Загадайте число от {min} до {max} (про себя).");
//         Console.WriteLine("Я буду задавать вопросы, а вы отвечайте:");
//         Console.WriteLine("  '>' если загаданное число больше предложенного,");
//         Console.WriteLine("  '<' если меньше,");
//         Console.WriteLine("  '=' если я угадал.");
//         Console.WriteLine("Нажмите любую клавишу, когда будете готовы...");
//         Console.ReadKey();
//         Console.WriteLine();
//         int left = min;
//         int right = max;
//         while (left <= right)
//         {
//             int mid = left + (right - left) / 2;
//             Console.Write($"Ваше число {mid}? (>, <, =): ");
//             string answer = Console.ReadLine();
//
//             if (string.IsNullOrWhiteSpace(answer))
//                 continue;
//
//             answer = answer.Trim();
//
//             if (answer == "=")
//             {
//                 Console.WriteLine("Ура! Я угадал число!");
//                 return;
//             }
//             else if (answer == ">")
//             {
//                 left = mid + 1;
//             }
//             else if (answer == "<")
//             {
//                 right = mid - 1;
//             }
//             else
//             {
//                 Console.WriteLine("Неверный ввод. Используйте только '>', '<' или '='.");
//             }
//         }
//         Console.WriteLine("Что-то пошло не так: похоже, ответы противоречат друг другу.");
//     }
// }

// class Program
// {
//     static void Main()
//     {
//         Console.OutputEncoding = System.Text.Encoding.UTF8;
//
//         Console.Write("Введите нижнюю границу диапазона: ");
//         int min = int.Parse(Console.ReadLine());
//
//         Console.Write("Введите верхнюю границу диапазона: ");
//         int max = int.Parse(Console.ReadLine());
//
//         if (max < min)
//         {
//             int tmp = min;
//             min = max;
//             max = tmp;
//         }
//
//         var guesser = new NumberGuesser(min, max);
//         guesser.Play();
//
//         Console.WriteLine("Игра окончена. Нажмите любую клавишу...");
//         Console.ReadKey();
//     }
// }

