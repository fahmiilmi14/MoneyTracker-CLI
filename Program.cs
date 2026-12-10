using System;
using System.Collections.Generic;

namespace MoneyTracker
{
    class Program
    {
        static void Main()
        {
            ConsoleView consoleView = new ConsoleView();
            MoneyTracker moneyTracker = new MoneyTracker();

            // Save and close the app (Storage warning check)
            CheckStorageWarning(consoleView, moneyTracker);
            consoleView.ShowTitle();

            while (true)
            {
                consoleView.ShowMenu();
                Console.Write("\nChoose Menu (Masukkan Angka): ");
                int choice = consoleView.ReadMenuChoice(1, 7);

                switch (choice)
                {
                    case 1:
                        HandleAddTransaction(consoleView, moneyTracker);
                        break;
                    case 2:
                        HandleViewAllTransactions(consoleView, moneyTracker);
                        break;
                    case 3:
                        HandleViewSummary(consoleView, moneyTracker);
                        break;
                    case 4:
                        HandleFilterTransactions(consoleView, moneyTracker);
                        break;
                    case 5:
                        HandleEditTransaction(consoleView, moneyTracker);
                        break;
                    case 6:
                        HandleDeleteTransaction(consoleView, moneyTracker);
                        break;
                    case 7:
                        HandleExit(consoleView);
                        return;
                }
            }
        }

        // Add a new transaction
        private static void HandleAddTransaction(ConsoleView view, MoneyTracker tracker)
        {
            string type = view.ReadTransactionType();
            double amount = view.ReadPositiveAmount();
            string description = view.ReadNonEmptyString();
            DateOnly date = view.ReadDateOrDefault(DateOnly.FromDateTime(DateTime.Today));

            WarnIfExpenseExceedsBalance(view, type, amount, tracker.GetBalance());

            tracker.AddTransaction(type, amount, description, date);
            view.ShowMessage("Transaction added and saved successfully.");
        }

        // View all recorded transactions
        private static void HandleViewAllTransactions(ConsoleView view, MoneyTracker tracker)
        {
            var transactions = tracker.GetAllTransactions();
            view.ShowTransactions(transactions);
        }

        // View total income, expense, and balance
        private static void HandleViewSummary(ConsoleView view, MoneyTracker tracker)
        {
            double totalIncome = tracker.GetTotalIncome();
            double totalExpense = tracker.GetTotalExpense();
            double balance = tracker.GetBalance();
            view.ShowSummary(totalIncome, totalExpense, balance);
        }

        // Filter transactions by type or month
        private static void HandleFilterTransactions(ConsoleView view, MoneyTracker tracker)
        {
            Console.WriteLine("Filter by: 1 = Transaction Type, 2 = Month");
            Console.Write("Choose filter option: ");
            int filterChoice = view.ReadMenuChoice(1, 2);

            if (filterChoice == 1)
            {
                string filterType = view.ReadTransactionType("Filter Type (1 = income, 2 = expense): ");
                var filteredByType = tracker.FilterByType(filterType);
                view.ShowTransactions(filteredByType, $"No '{filterType}' transactions found.");
                return;
            }

            var (year, month) = view.ReadYearMonth();
            var filteredByMonth = tracker.FilterByMonth(year, month);
            view.ShowTransactions(filteredByMonth, $"No transactions found for {year:D4}-{month:D2}.");
        }

        // Edit an existing transaction by ID
        private static void HandleEditTransaction(ConsoleView view, MoneyTracker tracker)
        {
            try
            {
                int id = view.ReadPositiveId();
                var existing = tracker.GetById(id);
                if (existing == null)
                {
                    view.ShowError($"Transaction with Id {id} was not found.");
                    return;
                }

                string typeEdit = view.ReadTransactionType();
                double amountEdit = view.ReadPositiveAmount();
                string descriptionEdit = view.ReadNonEmptyString();
                DateOnly dateEdit = view.ReadDateOrDefault(
                    existing.Date,
                    $"Date (yyyy-MM-dd, Enter to keep {existing.Date:yyyy-MM-dd}): ");

                double availableBalance = CalculateBalanceWithoutTransaction(tracker.GetBalance(), existing);
                WarnIfExpenseExceedsBalance(
                    view,
                    typeEdit,
                    amountEdit,
                    availableBalance,
                    "Warning: Updated expense amount exceeds your current balance!");

                tracker.UpdateTransaction(id, typeEdit, amountEdit, descriptionEdit, dateEdit);
                view.ShowMessage($"Transaction with Id {id} updated successfully.");
            }
            catch (KeyNotFoundException ex)
            {
                view.ShowError(ex.Message);
            }
        }

        // Delete an existing transaction by ID
        private static void HandleDeleteTransaction(ConsoleView view, MoneyTracker tracker)
        {
            try
            {
                int idDel = view.ReadPositiveId();
                tracker.DeleteTransaction(idDel);
                view.ShowMessage($"Transaction with Id {idDel} deleted successfully.");
            }
            catch (KeyNotFoundException ex)
            {
                view.ShowError(ex.Message);
            }
        }

        // Save and close the app
        private static void HandleExit(ConsoleView view)
        {
            view.ShowMessage("Keluar dari aplikasi...");
        }

        // Save and close the app (Storage warning check)
        private static void CheckStorageWarning(ConsoleView view, MoneyTracker tracker)
        {
            if (!string.IsNullOrWhiteSpace(tracker.StorageWarning))
            {
                view.ShowError(tracker.StorageWarning);
            }
        }

        private static double CalculateBalanceWithoutTransaction(double currentBalance, Transaction existing)
        {
            return currentBalance + (existing.Type == "expense" ? existing.Amount : -existing.Amount);
        }

        private static void WarnIfExpenseExceedsBalance(
            ConsoleView view,
            string type,
            double amount,
            double availableBalance,
            string warningMessage = "Warning: Expense amount exceeds your current balance!")
        {
            if (type == "expense" && amount > availableBalance)
            {
                view.ShowMessage(warningMessage);
            }
        }
    }
}
