
using System;

namespace ExceptionsLab
{
    // Базовий власний виняток
    public class MyNumberException : Exception
    {
        public MyNumberException(string message) : base(message)
        {
        }
    }

    // Загальний виняток для ділення на нуль
    public class DivisionByZeroMyNumberException : MyNumberException
    {
        public DivisionByZeroMyNumberException(string message)
            : base(message)
        {
        }
    }

    // Ділення дробу на нуль
    public class FractionDivisionException : DivisionByZeroMyNumberException
    {
        public FractionDivisionException()
            : base("Неможливо поділити дріб на нульовий дріб.")
        {
        }
    }

    // Ділення комплексного числа на нуль
    public class ComplexDivisionException : DivisionByZeroMyNumberException
    {
        public ComplexDivisionException()
            : base("Неможливо поділити комплексне число на нуль.")
        {
        }
    }

    // Некоректний знаменник дробу
    public class InvalidFractionException : MyNumberException
    {
        public InvalidFractionException()
            : base("Знаменник дробу не може дорівнювати нулю.")
        {
        }
    }
}
