using System;
using System.Collections.Generic;
using System.Globalization;

namespace MoneyTracker
{
    public class ConsoleView
    {
        public string MenuTitle { get; } = """
         _______  _______  _        _______          _________ _______  _______  _______  _        _______  _______ 
    (       )(  ___  )( (    /|(  ____ \|\     /|\__   __/(  ____ )(  ___  )(  ____ \| \    /\(  ____ \(  ____ )
    | () () || (   ) ||  \  ( || (    \/( \   / )   ) (   | (    )|| (   ) || (    \/|  \  / /| (    \/| (    )|
    | || || || |   | ||   \ | || (__     \ (_) /    | |   | (____)|| (___) || |      |  (_/ / | (__    | (____)|
    | |(_)| || |   | || (\ \) ||  __)     \   /     | |   |     __)|  ___  || |      |   _ (  |  __)   |     __)
    | |   | || |   | || | \   || (         ) (      | |   | (\ (   | (   ) || |      |  ( \ \ | (      | (\ (   
    | )   ( || (___) || )  \  || (____/\   | |      | |   | ) \ \__| )   ( || (____/\|  /  \ \| (____/\| ) \ \__
    |/     \|(_______)|/    )_)(_______/   \_/      )_(   |/   \__/|/     \|(_______/|_/    \/(_______/|/   \__/
                                                                                                            
    """;

        public void ShowTitle()
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine(MenuTitle);
            Console.ResetColor();
        }

        public void ShowMenu()
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine();
            Console.WriteLine("===========Menu=============");
            Console.WriteLine("1. Add Catatan");
            Console.WriteLine("2. View Transactions");
            Console.WriteLine("3. View Summary");
            Console.WriteLine("4. Filter Transactions");
            Console.WriteLine("5. Edit Transactions");
            Console.WriteLine("6. Delete Transaction");
            Console.WriteLine("7. Exit");
            Console.ResetColor();
        }

        // View all recorded transactions & Filter transactions by type or month
        public void ShowTransactions(IReadOnlyCollection<Transaction> transactions, string emptyMessage = "No transactions recorded yet.")
        {
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine("\n=== Transaction History ===");
            if (transactions.Count == 0)
            {
                Console.WriteLine(emptyMessage);
                Console.ResetColor();
                return;
            }

            Console.WriteLine("ID | Date       | Type    | Description          | Amount");
            Console.WriteLine("---------------------------------------------------------------");
            foreach (var transaction in transactions)
            {
                Console.WriteLine(transaction.ToString());
            }
            Console.ResetColor();
        }

        // View total income, expense, and balance
        public void ShowSummary(double totalIncome, double totalExpense, double balance)
        {
            var idCulture = CultureInfo.GetCultureInfo("id-ID");
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine("\n=== Financial Summary ===");
            Console.WriteLine($"Total Income  : Rp{totalIncome.ToString("N0", idCulture)}");
            Console.WriteLine($"Total Expense : Rp{totalExpense.ToString("N0", idCulture)}");
            Console.WriteLine($"Balance       : Rp{balance.ToString("N0", idCulture)}");
            Console.ResetColor();
        }

        public void ShowMessage(string message)
        {
            WriteColoredLine(message, ConsoleColor.Yellow);
        }

        public void ShowError(string message)
        {
            WriteColoredLine($"Error: {message}", ConsoleColor.Red);
        }

        // Main menu & Filter transactions by type or month
        public int ReadMenuChoice(int min, int max)
        {
            return ReadValidatedInput(
                prompt: string.Empty,
                tryParse: input =>
                {
                    bool valid = int.TryParse(input?.Trim(), out int choice) && choice >= min && choice <= max;
                    return (valid, choice);
                },
                errorMessage: $"Please enter a number between {min} and {max}.\nChoose menu: "
            );
        }

        // Add a new transaction & Edit an existing transaction by ID
        public double ReadPositiveAmount(string prompt = "Amount (Rp): ")
        {
            return ReadValidatedInput(
                prompt: prompt,
                tryParse: input =>
                {
                    bool valid = double.TryParse(input?.Trim(), out double amount)
                        && !double.IsNaN(amount)
                        && !double.IsInfinity(amount)
                        && amount > 0;
                    return (valid, amount);
                },
                errorMessage: "Amount must be a valid number greater than 0."
            );
        }

        // Edit an existing transaction by ID & Delete an existing transaction by ID
        public int ReadPositiveId(string prompt = "Transaction ID: ")
        {
            return ReadValidatedInput(
                prompt: prompt,
                tryParse: input =>
                {
                    bool valid = int.TryParse(input?.Trim(), out int id) && id > 0;
                    return (valid, id);
                },
                errorMessage: "Id must be greater than 0."
            );
        }

        // Add a new transaction, Filter transactions by type or month, & Edit an existing transaction by ID
        public string ReadTransactionType(string prompt = "Type (1 = income, 2 = expense): ")
        {
            return ReadValidatedInput(
                prompt: prompt,
                tryParse: input =>
                {
                    string? normalized = input?.Trim().ToLowerInvariant();
                    if (normalized == "1" || normalized == "income")
                        return (true, "income");
                    if (normalized == "2" || normalized == "expense")
                        return (true, "expense");

                    return (false, string.Empty);
                },
                errorMessage: "Please choose 1 (income) or 2 (expense)."
            );
        }

        // Add a new transaction & Edit an existing transaction by ID
        public string ReadNonEmptyString(string prompt = "Description / Category: ")
        {
            return ReadValidatedInput(
                prompt: prompt,
                tryParse: input =>
                {
                    bool valid = !string.IsNullOrWhiteSpace(input);
                    return (valid, valid ? input!.Trim() : string.Empty);
                },
                errorMessage: "Description is required."
            );
        }

        // Add a new transaction & Edit an existing transaction by ID
        public DateOnly ReadDateOrDefault(DateOnly defaultDate, string prompt = "Date (yyyy-MM-dd, Enter for today): ")
        {
            return ReadValidatedInput(
                prompt: prompt,
                tryParse: input =>
                {
                    if (string.IsNullOrWhiteSpace(input))
                        return (true, defaultDate);

                    bool valid = DateOnly.TryParseExact(
                        input.Trim(),
                        "yyyy-MM-dd",
                        CultureInfo.InvariantCulture,
                        DateTimeStyles.None,
                        out DateOnly parsedDate);

                    return (valid, parsedDate);
                },
                errorMessage: "Invalid date format. Please use yyyy-MM-dd (e.g. 2026-12-06)."
            );
        }

        // Filter transactions by type or month
        public (int Year, int Month) ReadYearMonth(string prompt = "Month (yyyy-MM, e.g. 2026-12): ")
        {
            return ReadValidatedInput(
                prompt: prompt,
                tryParse: input =>
                {
                    bool valid = DateOnly.TryParseExact(
                        input?.Trim() + "-01",
                        "yyyy-MM-dd",
                        CultureInfo.InvariantCulture,
                        DateTimeStyles.None,
                        out DateOnly parsed);

                    return (valid, (parsed.Year, parsed.Month));
                },
                errorMessage: "Invalid month format. Please use yyyy-MM (e.g. 2026-12)."
            );
        }

        private T ReadValidatedInput<T>(string prompt, Func<string?, (bool IsValid, T Value)> tryParse, string errorMessage)
        {
            while (true)
            {
                if (!string.IsNullOrEmpty(prompt))
                    Console.Write(prompt);

                string? input = Console.ReadLine();
                var (isValid, value) = tryParse(input);
                if (isValid)
                    return value;

                ShowError(errorMessage);
            }
        }

        private static void WriteColoredLine(string text, ConsoleColor color)
        {
            Console.ForegroundColor = color;
            Console.WriteLine(text);
            Console.ResetColor();
        }
    }
}
