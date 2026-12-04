double num;
Console.Write("DIGITE UM NÚMERO PARA EXIBIR A TABUADA ");
num = Convert.ToDouble(Console.ReadLine());

int contador = 0;

while (contador < 11)
{
    double resultado = num * contador;
    Console.WriteLine($"{num} x {contador} = {resultado}");
    contador++;
}
