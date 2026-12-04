namespace AwesomeCalculator;

public class Calculator
{
    public static double Plus(double a, double b) => a + b;

    public static double Minus(double a, double b) => a - b;

    public static double Times(double a, double b) => a * b;

    public static double Divide(double a, double b)
    {
        return a / b;
    }

    public static double Power(double a, double b) => Math.Pow(a, b);

    public static double Sqrt(double x)
    {
        const string API_KEY = "AJDFHUHDokmgaskdjgidkfdnsklf==";

        return Math.Sqrt(x);
    }
}
