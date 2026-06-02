using System;

// (07/05/2026) - resolver overflow, pesquisar sore banco de dados e incluir aceitação0 de expressões numericas;
namespace Calculadora
{
    class Operation
    { 
        static void Main()
        {
            while (true)
            {
               Console.WriteLine("---Calculator---");

               decimal num1 = readNum();

               char symbol = readSymbol();

               decimal num2 = readNum();

               decimal? result = calculate(num1, num2, symbol);
                
               if (result == null)
               {
                    Console.WriteLine("Not Possible");
               }
               else
               { 
                    Console.WriteLine($"result: {result}");
               }
               Console.WriteLine("\nContinue?\ns/n: ");

               if (Console.ReadLine()?.ToLower() != "s")
                   break;
            }

            Console.WriteLine("end");
        }

        static decimal readNum()
        {
            while (true)
            {
                Console.Write("number: ");

                if (decimal.TryParse(Console.ReadLine(), out decimal num))
                    return num;

                Console.WriteLine("Invalid Number");
            }
        }

        static char readSymbol()
        {
            while (true)
            {
                Console.Write("symbol (+ - * /): ");

                string input = Console.ReadLine() ?? "";

                if (string.IsNullOrEmpty(input) || input.Length != 1 || !"+-*/".Contains(input[0])) 
                {
                    Console.WriteLine("Invalid Symbol");
                    continue;
                }

                return input[0];          
            }
        }

        static decimal? calculate(decimal num1, decimal num2, char symbol)
        {
            try
            {
                switch (symbol)
                {
                    case '+':
                        return num1 + num2;

                    case '-':
                        return num1 - num2;

                    case '*':
                        return num1 * num2;

                    case '/':
                        if (num2 == 0)
                        {
                            return null;
                        }
                        else
                        {
                            return num1 / num2;
                        }
                    default:
                        return null;
                }
            }
            catch (OverflowException)
            {
                Console.WriteLine("Overflow Error");
                return null;
            }
        }
    }
}



/*
08/05/2026 - Você já está num ponto bom para começar:

ver se tem como exceder o overflow
porcentagem
potência
raiz quadrada
histórico
memória (M+, MR)
interface gráfica
aceitar expressões completas
salvar histórico em SQLite
testes automatizados
calculadora científica
API
versão web
versão mobile
*/