using System.Text;

namespace AoC._2026.Day5;

public enum ButtonType
{
    None,
    Append,
    Mult,
    Div,
    Convert,
    Octal,
    Bksp
}

public record Button(ButtonType Type, int A, int B);

public class Day5Problem
{
    private readonly string _input;
    private readonly List<Button> _buttons;

    public Day5Problem()
    {
        _input = ReadInput();
        _buttons = new List<Button>();
        CreateButtons();
    }

    public Day5Problem(string input)
    {
        _input = input;
        _buttons = new List<Button>();
        CreateButtons();
    }

    private void CreateButtons()
    {
        _buttons.AddRange(_input.Split(" ").Select(CreateButton));
        _buttons.Add(new Button(ButtonType.None, 0, 0));
    }

    public int Execute()
    {
        var results = new HashSet<int>();
        foreach (var button1 in _buttons)
        {
            foreach (var button2 in _buttons)
            {
                foreach (var button3 in _buttons)
                {
                    var pressButtonOne = ExecuteInstruction(0, button1);
                    var pressButtonTwo = ExecuteInstruction(pressButtonOne, button2);
                    var pressButtonThree = ExecuteInstruction(pressButtonTwo, button3);
                    results.Add(pressButtonThree);
                }
            }
        }

        return results.Sum();
    }

    public int ExecutePart2()
    {
        var results = new HashSet<int>();
        var queue = new Queue<int>();
        queue.Enqueue(0);
        while (queue.TryDequeue(out var v))
        {
            foreach (var button in _buttons)
            {
                var next = ExecuteInstruction(v, button);
                if (next > 9999)
                {
                    continue;
                }

                if (results.Add(next))
                {
                    queue.Enqueue(next);
                }
            }
        }

        return results.Sum();
    }


    private Button CreateButton(string buttonText)
    {
        if (buttonText[1] == '*')
        {
            var numberSubStr = buttonText.Substring(2, buttonText.Length - 3);
            var number = int.Parse(numberSubStr);
            return new Button(ButtonType.Mult, number, 0);
        }

        if (buttonText[1] == '/')
        {
            var numberSubStr = buttonText.Substring(2, buttonText.Length - 3);
            var number = int.Parse(numberSubStr);
            return new Button(ButtonType.Div, number, 0);
        }

        if (buttonText[1] == 'o')
        {
            return new Button(ButtonType.Octal, 0, 0);
        }

        if (buttonText[1] == 'b')
        {
            return new Button(ButtonType.Bksp, 0, 0);
        }

        var arrowIndex = buttonText.IndexOf("->");
        if (arrowIndex >= 0)
        {
            var aStr = buttonText.Substring(1, arrowIndex - 1);
            var bStr = buttonText.Substring(arrowIndex + 2, buttonText.Length - arrowIndex - 3);
            var a = int.Parse(aStr);
            var b = int.Parse(bStr);
            return new Button(ButtonType.Convert, a, b);
        }

        var numStr = buttonText.Substring(1, buttonText.Length - 2);
        var num = int.Parse(numStr);
        return new Button(ButtonType.Append, num, 0);
    }

    private int ExecuteInstruction(int input, Button button)
    {
        var newValue = button.Type switch
        {
            ButtonType.None => input,
            ButtonType.Append => ExecuteA(input, button.A),
            ButtonType.Mult => ExecuteMultA(input, button.A),
            ButtonType.Div => ExecuteDivA(input, button.A),
            ButtonType.Convert => ExecuteAToB(input, button.A, button.B),
            ButtonType.Octal => ExecuteOct(input),
            ButtonType.Bksp => ExecuteBksp(input),
            _ => input
        };
        return newValue;
    }


    private int ExecuteA(int input, int a)
    {
        return (input * 10) + a;
    }

    private int ExecuteMultA(int input, int a)
    {
        return input * a;
    }

    private int ExecuteDivA(int input, int a)
    {
        return input / a;
    }

    private int ExecuteAToB(int input, int a, int b)
    {
        var current = input.ToString();
        var replaced = current.Replace(a.ToString(), b.ToString());
        return int.Parse(replaced);
    }

    private int ExecuteOct(int input)
    {
        var octal = Convert.ToString(input, 8);
        return int.Parse(octal);
    }

    private int ExecuteBksp(int input)
    {
        return input / 10;
    }


    private static string ReadInput()
    {
        return File.ReadAllText("Day5/input.txt");
    }
}