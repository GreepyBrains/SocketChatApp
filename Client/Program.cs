namespace Client;
using System.Threading;
class Program
{
    static bool isRunning = true;
    public static Client client;
    static void Main(string[] args)
    {
        client = new Client();

        while(isRunning)
        {
            BuildMenu();
            Thread.Sleep(200);
            Console.Clear();
        }
    }

    static void BuildMenu()
    {
        Console.WriteLine("###################################################");
        Console.WriteLine($"Client Status: {client.state}");

        switch(client.state)
        {
            case ClientStates.CONNECTED:
                Console.WriteLine("Waiting for the server..");
                break;
            case ClientStates.LOGIN:
                Console.WriteLine("Please register or login:");
                if(client.username == "" || client.username == null)
                {
                    Console.Write("Username: ");
                    client.username = Console.ReadLine();
                }else if(client.password == ""|| client.password == null)
                {
                    Console.Write("Password (min. 3 characters): ");
                    client.password = Console.ReadLine();
                    if(client.password?.Length >= 3 && !client.password.IsWhiteSpace())
                    {
                        client.state = ClientStates.CONNECTED;
                        ClientSend.SendLogin();
                    }else
                        client.password = "";
                }
                break;
            case ClientStates.CHATTING:
                BuildSelectionMenu();
                break;
        }
        Console.WriteLine("###################################################");
    }

    static void BuildSelectionMenu()
    {
        Console.WriteLine($"[ ] Create new Chat");
        Console.WriteLine($"");
        Console.WriteLine($"--Chat History--");
        Console.WriteLine($"[ ] Username1");
        Console.WriteLine($"[ ] Username2");
        Console.WriteLine($"[ ] Username3");
    }

    static void BuildChatWindow()
    {
        
    }
}
