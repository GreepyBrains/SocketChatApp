namespace SocketChatApp;
using System.Net;
using System.Net.Sockets;
using System.Text.Json;

class Server
{
    public static TcpListener server;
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
            {(int)Messages.SEND_CHAT_MESSAGE, ServerHandle.ChatMessageReceived},
        };

        Console.WriteLine($"Packets initialized!");
    }

    public static void FixUserdata()
    {
        //Ductape code damit das alles funktioniert ^^
        string filePath = "userdata.json";
        List<ClientData> clientDataList = new List<ClientData>();
        if(!File.Exists(filePath))
        {
            File.WriteAllText(filePath, JsonSerializer.Serialize(clientDataList));
        }

        var jsonData = JsonSerializer.Deserialize<List<ClientData>>(File.ReadAllText(filePath));
        
        if(jsonData != null)
            clientDataList = jsonData;

        for( int i = 0; i < clientDataList.Count; i++)
        {
            clientDataList[i].clientId = -i;
        }
        File.WriteAllText(filePath, JsonSerializer.Serialize(clientDataList));
    }

    public static Dictionary<int, string> GetUserData()
    {
            string filePath = "userdata.json";
            List<ClientData> clientDataList = new List<ClientData>();
            if(!File.Exists(filePath))
            {
                File.WriteAllText(filePath, JsonSerializer.Serialize(clientDataList));
            }

            var jsonData = JsonSerializer.Deserialize<List<ClientData>>(File.ReadAllText(filePath));
            
            Dictionary<int, string> userData = new Dictionary<int, string>();
            int index = 1;
            foreach(ClientData data in jsonData)
            {
                userData.Add(data.clientId, data.username);
                index++;
            }
            return userData;
    }
}

