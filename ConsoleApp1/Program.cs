int numero;
int suma = 0;
int contador = 0;
do
{
	Console.Write("Ingrese un numero (0 para terminar );");
	numero = int.Parse(Console.ReadLine());
	if (numero != 0)
	{
		suma += numero;
		contador++;
	}
}while (numero != 0);
double promedio = 0;
if (contador > 0)
{
	promedio = (double)suma / contador;
}
Console.WriteLine("suma total" + suma);
Console.WriteLine("cantidad de numeros " + contador);
Console.WriteLine("promedio " + promedio);

		

