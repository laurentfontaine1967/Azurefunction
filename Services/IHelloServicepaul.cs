using MyHttpFunc.Models;

namespace MyHttpFunc.Services;

public interface IHelloServicePaul
{
    HelloResponse BuildResponse(string name,int age);
    
}

