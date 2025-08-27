namespace ChatCalculator.Utilities
{
    public class NumberToWordsConverter : INumberToWordsConverter
    {
        private static readonly string[] Units = { "Zero", "One", "Two", "Three", "Four", "Five", "Six", "Seven", "Eight", "Nine", "Ten", "Eleven", "Twelve", "Thirteen", "Fourteen", "Fifteen", "Sixteen", "Seventeen", "Eighteen", "Nineteen" };
        private static readonly string[] Tens = { "", "", "Twenty", "Thirty", "Forty", "Fifty", "Sixty", "Seventy", "Eighty", "Ninety" };

        public string Convert(int number)
        {
            if (number < 0) return "Minus " + Convert(-number);
            if (number < 20) return Units[number];
            if (number < 100) return Tens[number / 10] + (number % 10 > 0 ? " " + Units[number % 10] : "");
            if (number < 1000) return Units[number / 100] + " Hundred" + (number % 100 > 0 ? " " + Convert(number % 100) : "");
            return number.ToString();
        }
    }
}
