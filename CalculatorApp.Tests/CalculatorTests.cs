namespace CalculatorApp.Tests;

public class CalculatorTests
{
    private readonly Calculator addCalc = new Calculator(10, 5, '+');
    private readonly Calculator subCalc = new Calculator(10, 5, '-');
    private readonly Calculator mulCalc = new Calculator(10, 5, '*');
    private readonly Calculator divCalc = new Calculator(10, 5, '/');

    [Test]
    public void TestAddOperation()
    {
        Assert.That(addCalc.Execute(), Is.EqualTo(15).Within(0.001));
    }

    [Test]
    public void TestSubtractOperation()
    {
        Assert.That(subCalc.Execute(), Is.EqualTo(5).Within(0.001));
    }

    [Test]
    public void TestMultiplyOperation()
    {
        Assert.That(mulCalc.Execute(), Is.EqualTo(50).Within(0.001));
    }

    [Test]
    public void TestDivideOperation()
    {
        Assert.That(divCalc.Execute(), Is.EqualTo(2).Within(0.001));
    }

    [Test]
    public void TestDivideByZeroThrows()
    {
        var calc = new Calculator(10, 0, '/');
        Assert.Throws<DivideByZeroException>(() => calc.Execute());
    }

    [Test]
    public void TestInvalidOperationThrows()
    {
        var calc = new Calculator(10, 5, '%');
        Assert.Throws<ArgumentException>(() => calc.Execute());
    }
    
    [Test]
    public void TestSubtractToNegative()
    {
        var calc = new Calculator(3, 10, '-');
        Assert.That(calc.Execute(), Is.EqualTo(-7).Within(0.001));
    }
    
    [Test]
    public void TestDivideNegativeResult()
    {
        var calc = new Calculator(-8, 2, '/');
        Assert.That(calc.Execute(), Is.EqualTo(-4).Within(0.001));
    }
}