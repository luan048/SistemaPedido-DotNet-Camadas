namespace POO.Core.Helpers;

public class InputHelper
{
    public static string StringValidation(string mensagem)
    {
        string valor;

        while (true)
        {
            System.Console.Write(mensagem);
            valor = System.Console.ReadLine();

            if (!string.IsNullOrWhiteSpace(valor))
            {
                return valor;
            }

            System.Console.WriteLine("Entrada inválida. O campo não pode ser vazio.");
        }
    }

    public static int IntegerValidation(string mensagem)
    {
        int valor;

        while (true)
        {
            System.Console.Write(mensagem);

            if (int.TryParse(System.Console.ReadLine(), out valor))
            {
                return valor;
            }

            System.Console.WriteLine("Entrada inválida. Digite um número inteiro válido.");
        }
    }

    public static decimal DecimalValidation(string mensagem)
    {
        decimal valor;

        while (true)
        {
            System.Console.Write(mensagem);

            if (decimal.TryParse(System.Console.ReadLine(), out valor))
            {
                return valor;
            }

            System.Console.WriteLine("Entrada inválida. Digite um número decimal válido.");
        }
    }
}
