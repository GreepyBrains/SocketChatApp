namespace SocketChatApp;
using System.Threading;

class Program
{
    static Server server;
    static Client client;
    
    static bool isRunning = true;

    static void Main(string[] args)
    {
        Server.FixUserdata(); //Ductape
        Console.Clear();
        Console.WriteLine("Starting server..");
        server = new Server(5565);
        //Main Loop
        while(isRunning)
        {
            Thread.Sleep(200);
        }
    }
}
