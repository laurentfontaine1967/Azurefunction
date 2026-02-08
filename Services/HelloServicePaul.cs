using MyHttpFunc.Models;


namespace MyHttpFunc.Services;

public class HelloServicePaul : IHelloServicePaul
{
    public HelloResponse BuildResponse(string name,int age)
    {
        return new HelloResponse(name, age);
    }
    
    
     }