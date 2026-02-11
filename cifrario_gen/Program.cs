namespace cifrario_gen
{
    internal class Program
    {
        static void Main(string[] args)
        {

            string alfabeto = "abcdefghijklmnopqrstuvwxyz";

            string frase = "ieri al mare", k = "baia", fraseNoSpaz, k2 = "", parolaFin = "";

            string[] fraseArray = frase.Split(' ');

            fraseNoSpaz = string.Join("", fraseArray);

            int j = 0;

            for(int i = 0; i < fraseNoSpaz.Length; i++)
            {
                k2 = k2 + k[j];
                j = j + 1;

                if (j == k.Length)
                {
                    j = 0;
                }
            }

            int posizione1 = 0, posizione2 = 0, posFin;

            for(int i = 0; i < fraseNoSpaz.Length; i++)
            {
                
                posizione1 = alfabeto.IndexOf(fraseNoSpaz[i]);

                posizione2 = alfabeto.IndexOf(k2[i]);

                posFin = posizione1 + posizione2 + 1;

                if (posFin > 25)
                {
                    posFin = 0 + (posFin - 25);
                }
                else
                {
                    parolaFin = parolaFin + alfabeto[posFin];
                }                

            }

            Console.Write(parolaFin);

            
        }
    }
}
