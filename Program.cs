
//Task1


/*

int n = Convert.ToInt32(Console.ReadLine());
int[] arr = Array.ConvertAll(Console.ReadLine().Split(), int.Parse);

int count = 1; 

for (int i = 1; i < n; i++)
{
    if (arr[i] != arr[i - 1])
        count++;
}

Console.WriteLine(count);

*/



//Task2

/*

int n = Convert.ToInt32(Console.ReadLine());
int[] arr = Array.ConvertAll(Console.ReadLine().Split(), int.Parse);


for (int i = 0; i <=n; i++)
{

}
int k = Convert.ToInt32(Console.ReadLine());

for (int i = 0; i <=n; i++)
{
    if (i == k)
        continue;
        Console.WriteLine(arr[i]);
}


*/


//Task3

/*

int n = Convert.ToInt32(Console.ReadLine());
int[] arr = Array.ConvertAll(Console.ReadLine().Split(), int.Parse);

int minIndex = 0;
int maxIndex = 0;

for (int i = 1; i < n; i++)
{
    if (arr[i] < arr[minIndex])
        minIndex = i;

    if (arr[i] > arr[maxIndex])
        maxIndex = i;
}
int st = Math.Min(minIndex, maxIndex);
int end = Math.Max(minIndex, maxIndex);
for (int i = st; i <= end; i++)
{
    Console.Write(arr[i] + " ");
}


*/

//Task4

/*

int n = Convert.ToInt32(Console.ReadLine());
int[] arr = Array.ConvertAll(Console.ReadLine().Split(), int.Parse);

for (int i = 1; i < n; i++)
{
    if (arr[i] > 0)
    {
         arr[i]=0;
    }
       Console.WriteLine(arr[i]);
}

*/

//Task5

/*
int n = Convert.ToInt32(Console.ReadLine());
int[] arr = Array.ConvertAll(Console.ReadLine().Split(), int.Parse);
 
int count = 0 ;

for (int i = 0; i < n; i++)
{

}
int k = Convert.ToInt32(Console.ReadLine());

for (int i = 0; i < n; i++)
{
    if (arr[i] == k)
        count++;
    
}
Console.WriteLine(count);

*/



//Task 6 Ustod binensh voidkati kor kada natavonistam


/*

int Fibonacci(int n)
{
    if (n == 0)
    {
        return 0;
        
    } 
    if (n == 1)
    {
        return 1;
    } 

    return Fibonacci(n - 1) + Fibonacci(n - 2);
}

int t = Convert.ToInt32(Console.ReadLine());


for (int i = 0; i < t; i++)
{
    Console.Write(Fibonacci(i) + " ");
}

*/

//Task 7


/*
int SumOfDigits(int n)
{
    int sum = 0;
    for(int i=n;i>0;i/=10)
    {
       sum+=i%10; 
    }
    return sum;
}

int n = Convert.ToInt32(Console.ReadLine());
System.Console.WriteLine("The sum of the digits of the number 1234 is : " + SumOfDigits(n));


*/


//task8

/*

void Swap(ref int a, ref int b)
{
    b=a+b;
    a = b-a;
    b = b-a;
}

Console.Write("x = ");
int x = Convert.ToInt32(Console.ReadLine());

Console.Write("y = ");
int y = Convert.ToInt32(Console.ReadLine());

Swap(ref x, ref y);

Console.WriteLine("x = " + x);
Console.WriteLine("y = " + y);



*/




//Task9


void IncrementArrayElements(ref int[] arr, ref int n)
{
   for(int i=0;i<n;i++)
    {
        
    }
    int k = Convert.ToInt32(Console.ReadLine());
   for(int i=0;i<n;i++)
    {
       k+=arr[i] ;
       System.Console.WriteLine(k);
    }
    
}
int n = Convert.ToInt32(Console.ReadLine());

IncrementArrayElements(ref int[] arr, ref int n)

