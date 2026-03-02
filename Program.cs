using System;

class Program
{
    static char[] board = { '1','2','3','4','5','6','7','8','9' };
    static char currentPlayer = 'X';

    static void Main(string[] args)
    {
        int moves = 0;
        bool gameWon = false;

        while (!gameWon && moves < 9)
        {
            Console.Clear();
            DrawBoard();

            Console.Write($"\nPlayer {currentPlayer}, choose a position (1-9): ");

            string? input = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(input) || !int.TryParse(input, out int choice) || choice < 1 || choice > 9)
            {
                Console.WriteLine("Invalid input! Please enter a number between 1 and 9.");
                Console.ReadKey();
                continue;
            }

            if (board[choice - 1] == 'X' || board[choice - 1] == 'O')
            {
                Console.WriteLine("Position already taken! Press any key...");
                Console.ReadKey();
                continue;
            }

            board[choice - 1] = currentPlayer;
            moves++;

            gameWon = CheckWin();

            currentPlayer = (currentPlayer == 'X') ? 'O' : 'X';
        }

        Console.Clear();
        DrawBoard();

        if (gameWon)
        {
            currentPlayer = (currentPlayer == 'X') ? 'O' : 'X';
            Console.WriteLine($"\n Player {currentPlayer} Wins!");
        }
        else
        {
            Console.WriteLine("\nIt's a Draw!");
        }

        Console.ReadKey();
    }

    static void DrawBoard()
    {
        Console.WriteLine(" Tic Tac Toe\n");

        Console.WriteLine($" {board[0]} | {board[1]} | {board[2]} ");
        Console.WriteLine("---+---+---");
        Console.WriteLine($" {board[3]} | {board[4]} | {board[5]} ");
        Console.WriteLine("---+---+---");
        Console.WriteLine($" {board[6]} | {board[7]} | {board[8]} ");
    }

    static bool CheckWin()
    {
        int[,] winPatterns =
        {
            {0,1,2}, {3,4,5}, {6,7,8}, // rows
            {0,3,6}, {1,4,7}, {2,5,8}, // columns
            {0,4,8}, {2,4,6}           // diagonals
        };

        for (int i = 0; i < 8; i++)
        {
            if (board[winPatterns[i,0]] == board[winPatterns[i,1]] &&
                board[winPatterns[i,1]] == board[winPatterns[i,2]])
            {
                return true;
            }
        }

        return false;
    }
}