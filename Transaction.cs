using System;
using System.Globalization;
using System.Text.Json.Serialization;

namespace MoneyTracker
{
    public class Transaction
    {
        public int Id { get; private set; }
        public string Type { get; private set; }
        public double Amount { get; private set; }
        public string Description { get; private set; }
        public DateOnly Date { get; private set; }

        // Add a new transaction
        public Transaction(int id, string type, double amount, string description)
            : this(id, type, amount, description, DateOnly.FromDateTime(DateTime.Today))
        {
        }

        // Add a new transaction & Save and close the app (JSON deserialization)
        [JsonConstructor]
        public Transaction(int id, string type, double amount, string description, DateOnly date)
        {
            ValidateId(id);
            var (normalizedType, cleanDescription) = ValidateAndNormalizeFields(type, amount, description);

            Id = id;
            Type = normalizedType;
            Amount = amount;
            Description = cleanDescription;
            Date = date == default ? DateOnly.FromDateTime(DateTime.Today) : date;
        }

        // Edit an existing transaction by ID
        public void Update(string type, double amount, string description)
        {
            Update(type, amount, description, Date);
        }

        // Edit an existing transaction by ID
        public void Update(string type, double amount, string description, DateOnly date)
        {
            var (normalizedType, cleanDescription) = ValidateAndNormalizeFields(type, amount, description);

            Type = normalizedType;
            Amount = amount;
            Description = cleanDescription;
            Date = date == default ? Date : date;
        }

        // View all recorded transactions & Filter transactions by type or month
        public override string ToString()
        {
            string formattedAmount = Amount.ToString("N0", CultureInfo.GetCultureInfo("id-ID"));
            return $"{Id} | {Date:yyyy-MM-dd} | {Type} | {Description} | Rp{formattedAmount}";
        }

        private static void ValidateId(int id)
        {
            if (id <= 0)
                throw new ArgumentException("Id must be greater than 0.", nameof(id));
        }

        private static (string NormalizedType, string CleanDescription) ValidateAndNormalizeFields(
            string type, double amount, string description)
        {
            string normalizedType = ValidateAndNormalizeType(type);
            ValidateAmount(amount);
            string cleanDescription = ValidateAndNormalizeDescription(description);
            return (normalizedType, cleanDescription);
        }

        private static string ValidateAndNormalizeType(string type)
        {
            if (string.IsNullOrWhiteSpace(type))
                throw new ArgumentException("Type is required.", nameof(type));

            string normalizedType = type.Trim().ToLowerInvariant();
            if (normalizedType != "income" && normalizedType != "expense")
                throw new ArgumentException("Type must be 'income' or 'expense'.", nameof(type));

            return normalizedType;
        }

        private static void ValidateAmount(double amount)
        {
            if (double.IsNaN(amount) || double.IsInfinity(amount) || amount <= 0)
                throw new ArgumentException("Amount must be greater than 0.", nameof(amount));
        }

        private static string ValidateAndNormalizeDescription(string description)
        {
            if (string.IsNullOrWhiteSpace(description))
                throw new ArgumentException("Description is required.", nameof(description));

            return description.Trim();
        }
    }
}
