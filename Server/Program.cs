namespace SocketChatApp;
using System.Threading;

class Program
{
    static Server server;
    static Client client;
    
    static bool isRunning = true;

    static void Main(string[] args)
    {
        Console.WriteLine("Starting server..");
        server = new Server(5565);

        //Main Loop
        while(isRunning)
        {
            server.Update();
            Thread.Sleep(200);
        }
    }
}
