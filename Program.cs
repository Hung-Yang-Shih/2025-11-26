using System.Security.Cryptography;

class Program { 
    static void Main() 
    {

        hanoi(4, from: 'A', to: 'B', aux: 'C'); //移動圓盤1從A到C

        void hanoi(int n,char from,char  to, char aux)
        {
            if (n == 1)
            {
                Console.WriteLine($"移動圓盤{n}從{from}到{to}"); //移動圓盤1從from到to    
                return;
            }

            //1
            hanoi(n-1,from:from,to:aux, aux:to); //移動圓盤n-1從from到aux   

            //2
            Console.WriteLine($"移動圓盤{n}從{from}到{to}");  //移動都是從from 到to

            //3
            hanoi(n-1,from:aux,to:to, aux:from); //移動圓盤n-1從aux到to
        }
    }
}