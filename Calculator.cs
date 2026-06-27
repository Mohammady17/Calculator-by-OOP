public class Calculator
{
    public double FirstNumber { get; set; }
    public double SecondNumber { get; set; }
    private double _result;
    private string _operand;

    public string Operand
    {
        set
        {
            if (value == "+" ||
                value == "-" ||
                value == "*" ||
                value == "/")
            {
                _operand = value;
            }
        }
    }

    public void Prosses()
    {
        switch (_operand)
        {
            case "+":
                _result = FirstNumber + SecondNumber;
                break;
            case "-":
                _result = FirstNumber - SecondNumber;
                break;
            case "*":
                _result = FirstNumber * SecondNumber;
                break;
            case "/":
                _result = FirstNumber / SecondNumber;
                break;
            default:
                throw new Exception("That was not a valid option!");
        }
    }

    public override string ToString()
    {
        return $"Result: {FirstNumber} {_operand} {SecondNumber}: {_result}";
    }
}
