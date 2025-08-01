using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VERIFICADOR_DE_TRIANGULOS
{
	class Verificador
	{
		public Verificador() { }

		public void VerificadorTriangulo()
		{
			Console.WriteLine("=== VERIFICADOR DE TIPO DE TRIÁNGULO ===");

			int la = LeerLado("A");
			int lb = LeerLado("B");
			int lc = LeerLado("C");

			if (!EsTrianguloValido(la, lb, lc))
			{
				Console.WriteLine("Los valores ingresados NO forman un triángulo válido.");
				return;
			}

			if (la == lb && lb == lc)
			{
				Console.WriteLine("Es un triángulo EQUILÁTERO.");
			}
			else if (la == lb || lb == lc || la == lc)
			{
				Console.WriteLine("Es un triángulo ISÓSCELES.");
			}
			else
			{
				Console.WriteLine("Es un triángulo ESCALENO.");
			}
		}

		private int LeerLado(string nombreLado)
		{
			int lado;
			while (true)
			{
				Console.Write($"Ingrese el valor del lado {nombreLado}: ");
				string input = Console.ReadLine();
				if (int.TryParse(input, out lado) && lado > 0)
				{
					break;
				}
				else
				{
					Console.WriteLine("Entrada inválida. Ingrese un número entero mayor que 0.");
				}
			}
			return lado;
		}

		private bool EsTrianguloValido(int a, int b, int c)
		{
			// Verificamos la desigualdad triangular
			return a + b > c && a + c > b && b + c > a;
		}
	}
}
