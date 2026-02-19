double a,b;
        Console.WriteLine("Введите число R=");
        a = Convert.ToDouble(Console.ReadLine());
        Console.WriteLine("Введите число F=");
        b = Convert.ToDouble(Console.ReadLine());
        if (a == b){
            Console.WriteLine("Числа Равны");
        }
        else{
            if(a>b){
                Console.WriteLine("R>F");
            }
            else{
                Console.WriteLine("F>R");
            }
        }
        Console.ReadKey();