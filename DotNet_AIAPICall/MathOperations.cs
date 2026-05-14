using System;

namespace DotNet_AIAPICall
{
    /// <summary>
    /// Provides basic mathematical operations.
    /// </summary>
    public class MathOperations
    {
        /// <summary>
        /// Adds two numbers.
        /// </summary>
        public int Add(int a, int b) => a + b;

        /// <summary>
        /// Subtracts the second number from the first.
        /// </summary>
        public int Subtract(int a, int b) => a - b;

        /// <summary>
        /// Multiplies two numbers.
        /// </summary>
        public int Multiply(int a, int b) => a * b;

        /// <summary>
        /// Divides the first number by the second.
        /// Throws DivideByZeroException if b is zero.
        /// </summary>
        public int Divide(int a, int b)
        {
            if (b == 0)
                throw new DivideByZeroException("Cannot divide by zero.");
            return a / b;
        }
    }
}
