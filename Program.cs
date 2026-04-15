internal class Program
{
    private static void Main(string[] args)
    {
        //1 Valida una direccion de correo electronico

        //He usado esta formula porque comprueba que haya texto antes de la arroba,
        //despues de la arroba y tambien un punto final con texto detras.

        string correo = "usuario@dominio.com";
        string patronCorreo = @"^.+@.+\..+$";

        //2 Valida un numero de telefono con formato 123-456-7890

        //He usado esta formula porque obliga a escribir 3 numeros, un guion,
        //otros 3 numeros, otro guion y 4 numeros al final.

        string telefono = "123-456-7890";
        string patronTelefono = @"^\d{3}-\d{3}-\d{4}$";

        //3 Valida una fecha en formato dia/mes/año

        //He usado esta formula porque pide dos numeros para el dia,
        //dos numeros para el mes y cuatro numeros para el año.

        string fecha = "29/02/2024";
        string patronFecha = @"^\d{2}/\d{2}/\d{4}$";

        //4 Valida una direccion IP en formato IPv4

        //He usado esta formula porque una IP tiene 4 bloques de numeros
        //separados por puntos, y cada bloque puede tener de 1 a 3 cifras.

        string ip = "192.168.1.1";
        string patronIp = @"^\d{1,3}(\.\d{1,3}){3}$";

        //5 Valida un codigo postal de 5 digitos

        //He usado esta formula porque un codigo postal normal
        //debe tener exactamente 5 numeros.

        string codigoPostal = "12345";
        string patronCodigoPostal = @"^\d{5}$";

        //6 Valida una palabra que contenga solo letras

        //He usado esta formula porque permite solo letras mayusculas o minusculas
        //y no deja escribir numeros ni simbolos.

        string palabra = "Hola";
        string patronPalabra = @"^[a-zA-Z]+$";

        //7 Valida un numero entero positivo

        //He usado esta formula porque acepta uno o varios numeros
        //y no permite letras, signos ni decimales.

        string enteroPositivo = "123";
        string patronEntero = @"^\d+$";

        //8 Valida una URL

        //He usado esta formula porque comprueba que la direccion empiece por
        //http:// o https:// y que despues tenga contenido.

        string url = "http://www.ejemplo.com/";
        string patronUrl = @"^https?://.+$";

        //9 Valida un codigo de color hexadecimal

        //He usado esta formula porque un color hexadecimal empieza con #
        //y despues lleva exactamente 6 caracteres entre numeros y letras A-F.

        string colorHexadecimal = "#A3C1D7";
        string patronColor = @"^#[A-Fa-f0-9]{6}$";

        //10 Valida un numero decimal con punto

        //He usado esta formula porque exige numeros antes del punto
        //y numeros despues del punto para formar un decimal.

        string decimalNumero = "12.23";
        string patronDecimal = @"^\d+\.\d+$";
    }
}
