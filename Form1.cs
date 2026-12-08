namespace SimpleCalculator;

public partial class Form1 : Form
{
    private readonly TextBox txtA = new() { Left = 20, Top = 20, Width = 120 };
    private readonly TextBox txtB = new() { Left = 160, Top = 20, Width = 120 };
    private readonly Label lblResult = new() { Left = 20, Top = 125, Width = 300, Height = 30, Text = "Result:" };

    public Form1()
    {
        InitializeComponent();
        Text = "SimpleCalculator";
        ClientSize = new Size(320, 175);
        Controls.AddRange(new Control[] { txtA, txtB, lblResult });
        AddButton("+", 20, (a, b) => a + b);
        AddButton("-", 90, (a, b) => a - b);
        AddButton("×", 160, (a, b) => a * b);  //adding new buttons for multiplication and division
        AddButton("÷", 230, (a, b) => b == 0 ? throw new DivideByZeroException() : a / b);

        string path = System.IO.Path.Combine(
    AppContext.BaseDirectory, "Help.txt");
        if (System.IO.File.Exists(path))
            MessageBox.Show(System.IO.File.ReadAllText(path));
        else
            MessageBox.Show("Help.txt is missing.");
    }

    private void AddButton(string text, int left, Func<double, double, double> operation)
    {
        var button = new Button { Text = text, Left = left, Top = 65, Width = 60, Height = 38 };
        button.Click += (_, _) => Calculate(operation);
        Controls.Add(button);
    }

    private void Calculate(Func<double, double, double> operation)
    {
        if (!double.TryParse(txtA.Text, out double a) || !double.TryParse(txtB.Text, out double b))
        {
            lblResult.Text = "Please enter two valid numbers.";
            return;
        }
        try
        {
            lblResult.Text = "Result: " + operation(a, b);
        }
        catch (DivideByZeroException)
        {
            lblResult.Text = "Cannot divide by zero.";
        }
    }
}