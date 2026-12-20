using System;
using System.Net;


interface Animal
{
    void sound();
}
class Dog : Animal
{
    public void sound()
    {
        Console.WriteLine("Animals are barking");
    }
}
class Program
{
    static void Main()
    {
        Dog d1 = new Dog();
        d1.sound();
    }

}