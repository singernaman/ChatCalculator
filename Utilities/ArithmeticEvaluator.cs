using System.Data;

namespace ChatCalculator.Utilities
{
    public class ArithmeticEvaluator : IArithmeticEvaluator
    {
        public int Evaluate(string expression)
        {
            var dt = new DataTable();
            var result = dt.Compute(expression, "");
            return Convert.ToInt32(result);
        }
    }
}
