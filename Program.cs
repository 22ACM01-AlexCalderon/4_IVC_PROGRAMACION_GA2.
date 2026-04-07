internal class Program
{
    private static void Main(string[] args)
    {
        Console.WriteLine("========================");
        Console.WriteLine("=== MENU DE OPCIONES ===");
        Console.WriteLine("========================");
        int opc;
        int num1;
        int num2;
        Console.WriteLine("1-Suma");
        Console.WriteLine("2-Resta");
        Console.WriteLine("3-Multiplicacion");
        Console.WriteLine("4-Division");

        opc = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine("Digite los valors numericos");
        num1 = Convert.ToInt32(Console.ReadLine());
        num2 = Convert.ToInt32(Console.ReadLine());

        switch(opc)
        {
            case 1:
                Console.WriteLine("La suma es: ") + (num1+num2);
        }
    }
}