Console.WriteLine("cuantos numeros ingresará?: ");
int numeroUNO = int.Parse(Console.ReadLine());
int negativos = 0;
for (int i = 1; i <= numeroUNO; i++)
{
    Console.WriteLine("ingrese un numero: ");
    int numeroDos = int.Parse(Console.ReadLine());
    if (numeroDos < 0)
    {
        negativos++;
    }
}
Console.WriteLine($"La cantidad de numeros positivos son: {negativos}");