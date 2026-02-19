double a,b,c,x1,x2;
        Console.WriteLine("Введите a=");
        a = Convert.ToDouble(Console.ReadLine());
        Console.WriteLine("Введите b=");
        b = Convert.ToDouble(Console.ReadLine());
        Console.WriteLine("Введите c=");
        c = Convert.ToDouble(Console.ReadLine());
        double d;
        d = Math.Pow(b,2)-4*a*c;
        if (d<0)Console.WriteLine("Нет корней");
        else if(d==0){

            x1 = (-b + Math.Sqrt(d))/2*a;
            Console.WriteLine("1 корень: "+x1);
        }
        else{
            x1 = (-b + Math.Sqrt(d))/2*a;
            x2 = (-b - Math.Sqrt(d))/2*a;
            Console.WriteLine("2 корня: "+x1+" "+x2);
        }