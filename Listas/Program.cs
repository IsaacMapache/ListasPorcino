namespace listas
{
    class programa
    {
        static void Main(string[] args)
        {
            List<int> numero = new List<int>();
            numero.Add(5);
            numero.Add(3);

            Console.WriteLine(numero.Count);

            List<int> numeros2 = new List<int>()
            {
                2,3,4,5,6,21
            };

            Console.WriteLine(numeros2.Count);

            numeros2.Add(2);

            Console.WriteLine(numeros2.Count);

            //Para limpiar

            numeros2.Clear();

            Console.WriteLine(numeros2.Count);


            List<string> nombres = new List<string>()
            {
                "Eduiardo","Kevin","Baekhyun"
            };


        }
    }
}