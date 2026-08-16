namespace FractionLib;
#region Fraction
public readonly struct Fraction
{
    private readonly int _denumerator;
    private readonly int _numerator;
    public int Numerator => _numerator;
    public int Denominator => _denumerator;

    /// <summary>
    /// Initializes a new instance of the Fraction struct with the specified numerator and denominator.
    /// </summary>
    /// <param name="numerator">The numerator of the fraction.</param>
    /// <param name="denumerator">The denominator of the fraction.</param>
    /// <exception cref="DivideByZeroException"></exception>
    public Fraction(int numerator, int denumerator)
    {
        if (denumerator == 0)
            throw new DivideByZeroException();
        if(denumerator < 0)
        {
            numerator = -numerator;
            denumerator = -denumerator;
        }
        _numerator = numerator;
        _denumerator = denumerator;
    }

    public static Fraction operator +(Fraction a) => a;
    /// <summary>
    /// Switches the negative denominator sign to positive and the numerator sign to negative.
    /// </summary>
    /// <param name="a">Fraction name</param>
    /// <returns></returns>
    public static Fraction operator -(Fraction a) => 
        new Fraction(-a._numerator, a._denumerator);

    /// <summary>
    /// Adds two fractions together and returns the result as a new fraction.
    /// </summary>
    /// <param name="a">First fraction</param>
    /// <param name="b">Second fraction</param>
    /// <returns></returns>
    public static Fraction operator +(Fraction a, Fraction b)
        => new Fraction(a._numerator * b._denumerator + b._numerator * a._denumerator,
            a._denumerator * b._denumerator);

    /// <summary>
    /// Subtracts one fraction from another and returns the result as a new fraction.
    /// </summary>
    /// <param name="a">First fraction</param>
    /// <param name="b">Second fraction</param>
    /// <returns></returns>
    /// 
    public static Fraction operator -(Fraction a, Fraction b)
        => new Fraction(a._numerator * b._denumerator - b._numerator * a._denumerator,
            a._denumerator * b._denumerator);

    /// <summary>
    /// Multiplies two fractions together and returns the result as a new fraction.
    /// </summary>
    /// <param name="a">First fraction</param>
    /// <param name="b">Second fraction</param>
    /// <returns></returns>
    public static Fraction operator *(Fraction a, Fraction b)
        => new Fraction(a._numerator * b._numerator, a._denumerator * b._denumerator);

    /// <summary>
    /// Divides one fraction by another and returns the result as a new fraction.
    /// </summary>
    /// <param name="a">First fraction</param>
    /// <param name="b">Second fraction</param>
    /// <returns></returns>
    /// <exception cref="DivideByZeroException"></exception>
    public static Fraction operator /(Fraction a, Fraction b)
    {
        if (b._numerator == 0)
            throw new DivideByZeroException();
        else
            return new Fraction(a._numerator * b._denumerator, a._denumerator * b._numerator);
    }   
}
#endregion