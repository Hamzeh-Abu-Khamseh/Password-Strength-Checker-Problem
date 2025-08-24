using System;
using System.Collections;


public class Program
{
    public static void Main()
    {
        string password = "hamzeh12$";
        BitArray strengthChecker = new BitArray(4, false);

        foreach(char c in password)
        {
            if(char.IsUpper(c)) strengthChecker[0]=true;
            if(char.IsLower(c)) strengthChecker[1]=true;
            if(char.IsDigit(c)) strengthChecker[2]=true;
            if(!char.IsLetterOrDigit(c)) strengthChecker[3]=true;

        }
        Console.WriteLine($"Password strength: {strengthChecker[0]},{strengthChecker[1]},{strengthChecker[2]},{strengthChecker[3]}");
        Console.ReadKey();
    }
}