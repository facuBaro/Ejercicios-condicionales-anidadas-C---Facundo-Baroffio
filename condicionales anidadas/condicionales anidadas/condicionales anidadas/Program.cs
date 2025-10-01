internal class Program
{
    private static void Main(string[] args)
    {
        /*Ejercicio 1:
         * 
         * Se cargan por teclado tres números distintos. Mostrar por pantalla el mayor de ellos.*/


        /* int num1, num2, num3;
         Console.WriteLine("Ingrese el primer numero");
         num1 = Convert.ToInt32(Console.ReadLine());
         Console.WriteLine("Ingrese el segundo numero");
         num2 = Convert.ToInt32(Console.ReadLine());
         Console.WriteLine("Ingrese el tercer numero");
         num3 = Convert.ToInt32(Console.ReadLine());
         if(num1==num2 && num2 == num3)
         {
             Console.WriteLine("Los tres numeros son iguales");
         }
         else
         {
             if (num1>num2 && num1> num3)
             {
                 Console.WriteLine("El primer numero es mayor");
             }
             else
             {
                 if (num2 > num3)
                 {
                     Console.WriteLine("El segundo numero es mayor");

                 }
                 else
                 {
                     Console.WriteLine("El tercer numero es mayor");
                 }
             }

         }
         Console.ReadKey(); */


        //Ejercicio 2: 
        /*Se ingresa por teclado un valor entero, mostrar una leyenda que indique si el
         número es positivo, nulo o negativo.*/

        /*  int numero;
          Console.WriteLine("Ingrese un numero entero");
          numero = Convert.ToInt32(Console.ReadLine());

          if (numero == 0)
          {
              Console.WriteLine("El numero es nulo");
          }
          else
          {
              if (numero > 0)
              {
                  Console.WriteLine("El numero es positivo");
              }
              else
              {
                  Console.WriteLine("El numero es negativo");
              }
          }
        Console.ReadKey(); */

        //Ejercicio 3:


        /*Confeccionar un programa que permita cargar un número entero positivo de hasta
tres cifras y muestre un mensaje indicando si tiene 1, 2, o 3 cifras. Mostrar un
mensaje de error si el número de cifras es mayor.*/

        /*
        int numero;
        Console.WriteLine("Ingrese un numero entero  positivo");
        numero = Convert.ToInt32(Console.ReadLine());
        while (numero < 0)
        {
            Console.WriteLine("Ingrese el numero correctamente, debe ser positivo");
            numero = Convert.ToInt32(Console.ReadLine());
        }
        if(numero >=0 && numero < 10)
        {
            Console.WriteLine("El numero ingresado tiene 1 cifra");
        }
        else
        {
            if(numero>=10 && numero < 100)
            {
                Console.WriteLine("El numero ingresado tiene 2 cifras");
            }
            else
            {
                if (numero >= 1000)
                {
                    Console.WriteLine("El numero tiene mas de 3 cifras.");
                }
                else
                {
                    Console.WriteLine("El numero ingresado tiene 3 cifras");
                }
              
            }
        }
        Console.ReadKey();  */


        //Ejercicio 4: 

        /*Un postulante a un empleo, realiza un test de capacitación, se obtuvo la siguiente
información: cantidad total de preguntas que se le realizaron y la cantidad de
preguntas que contestó correctamente. Se pide confeccionar un programa que
ingrese los dos datos por teclado e informe el nivel del mismo según el porcentaje de
respuestas correctas que ha obtenido, y sabiendo que:

Nivel máximo: Porcentaje>=90%.
Nivel medio: Porcentaje>=75% y <90%.
Nivel regular: Porcentaje>=50% y <75%.
Fuera de nivel: Porcentaje<50%.*/
      /*  int cantidadPreguntasRealizadas,cantidadRespuestasCorrectas;
        double porcentaje;

        Console.WriteLine("Ingrese la cantidad de preguntas realizadas:");
        cantidadPreguntasRealizadas = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine("Ingrese la cantidad de preguntas respondidas correctamente:");
        cantidadRespuestasCorrectas = Convert.ToInt32(Console.ReadLine());
        porcentaje = (cantidadRespuestasCorrectas * 100) / cantidadPreguntasRealizadas;
        if (porcentaje >= 90)
        {
            Console.WriteLine("Nivel maximo, Porcentaje obtenido: " + porcentaje+"%");
        }
        else
        {
            if(porcentaje>=75 && porcentaje < 90)
            {
                Console.WriteLine("Nivel medio, Porcentaje obtenido: " + porcentaje+"%");
            }
            else
            {
                if(porcentaje>=50 && porcentaje < 75)
                {
                    Console.WriteLine("Nivel regular, Porcentaje obtenido: " + porcentaje + "%");
                }
                else
                {
                    Console.WriteLine("Fuera de nivel, Porcentaje obtenido: " + porcentaje + "%");
                }
            }
        }
        Console.ReadKey(); */
    }
}