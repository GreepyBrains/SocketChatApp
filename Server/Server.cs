namespace SocketChatApp;
using System.Net;
using System.Net.Sockets;

class Server
{
    public TcpListener server;
    public delegate void PacketHandler(int _fromClient, Packet _packet);
    public static Dictionary<int, PacketHandler> packetHandlers = new Dictionary<int, PacketHandler>();

    public static Dictionary<int, Client> clients = new Dictionary<int, Client>();
    public static int maxClients = 100;

    public Server(int _port)
    {
        server = new TcpListener(IPAddress.Any, _port);
        Console.WriteLine("Server started!");
        server.Start();
        server.BeginAcceptTcpClient(new AsyncCallback(OnClientConnectCallback), null);

        InitializeServerData();
    }

    public void Update()
    {
    }

    //Callbacks
    public void OnClientConnectCallback(IAsyncResult _callback)
    {
        TcpClient _client = server.EndAcceptTcpClient(_callback);
        server.BeginAcceptTcpClient(new AsyncCallback(OnClientConnectCallback), null);
        
        Console.WriteLine($"Incoming connection from {_client.Client.RemoteEndPoint}...");
        for(int i = 1; i <= maxClients; i++)
        {
            if(clients[i].tcp.socket == null) //Check if the there is already a client
            {
                clients[i].tcp.Connect(_client);
                return;
            }
        }

        Console.WriteLine($"Failed to connect client: Server Full!");
    }

    void InitializeServerData()
    {
        for(int i = 1; i <= maxClients; i++)
        {
            clients.Add(i, new Client(i));
        }

        packetHandlers = new Dictionary<int, PacketHandler>()
        {
            {(int)Messages.WELCOME, ServerHandle.WelcomeReceived},
            {(int)Messages.LOGIN, ServerHandle.LoginReceived},
        };

        Console.WriteLine($"Packets initialized!");
    }
}

