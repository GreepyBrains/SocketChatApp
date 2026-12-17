namespace Client;
using System.Net;
using System.Net.Sockets;

class Client
{
    public static Client instance;
    public static int dataBufferSize = 4096;

    public static string ip = "127.0.0.1";
    public static int port = 5565;
    public static int id = 0;
    public static TCP tcp;
    
    public ClientStates state = ClientStates.CONNECTED;
    public string username;
    public string password;
    delegate void PacketHandler(Packet _packet);
    static Dictionary<int, PacketHandler> packetHandlers;
    
    public static Dictionary<int, string> userData = new Dictionary<int, string>();
    public static List<ChatLog> chatLogs = new List<ChatLog>();
    public Client()
    {
        instance = this;
        tcp = new TCP();
        Connect();
    }

    public void Connect()
    {
        InitializeClientData();
        tcp.Connect();
    }

    public Client GetClient()
    {
        return this;
    }

    public class TCP 
    {
        public TcpClient socket;
        NetworkStream stream;
        byte[] receiveBuffer;
        Packet receivedData;

        public void Connect()
        {
            socket = new TcpClient
            {
                ReceiveBufferSize = dataBufferSize,
                SendBufferSize = dataBufferSize,
            };

            receiveBuffer = new byte[dataBufferSize];
            socket.BeginConnect(ip, port, OnConnectCallback, socket);
        }
        public void SendData(Packet _packet)
        {
            try
            {
                if(socket != null)
                {
                    stream.BeginWrite(_packet.ToArray(), 0, _packet.Length(), null, null);

                }

            }catch (Exception e)
            {
                Console.WriteLine($"Client {id} failed to send Data: {e}");
            }

        }

        void OnConnectCallback(IAsyncResult _callback)
        {
            socket.EndConnect(_callback);

            if(!socket.Connected)
                return;

            stream = socket.GetStream();
            
            receivedData = new Packet();

            stream.BeginRead(receiveBuffer, 0, dataBufferSize, OnReceiveCallback, null);
        }

        void OnReceiveCallback(IAsyncResult _callback)
        {
            try
            {
                int _byteLength = stream.EndRead(_callback);

                if(_byteLength <= 0)
                {
                    //TODO Disconnect
                    return;
                }

                //Received Data
                byte[] _data = new byte[_byteLength];
                Array.Copy(receiveBuffer, _data, _byteLength);

                receivedData.Reset(HandleData(_data));

                stream.BeginRead(receiveBuffer, 0 , dataBufferSize, OnReceiveCallback, null);

            }catch(Exception e)
            {
                Console.WriteLine($"Error while client receive: {e}");

            }
        }

        bool HandleData(byte[] _data)
        {
            int _packetLength = 0;

            receivedData.SetBytes(_data);

            if(receivedData.UnreadLength() >= 4)
            {
                _packetLength = receivedData.ReadInt();
                if(_packetLength <= 0)
                {
                    return true;
                }
            }

            while (_packetLength > 0 && _packetLength <= receivedData.UnreadLength())
            {
                byte[] _packetBytes = receivedData.ReadBytes(_packetLength);
                
                Packet _packet = new Packet(_packetBytes);
                int _packetId = _packet.ReadInt();
                packetHandlers[_packetId](_packet);

                _packetLength = 0;
                if(receivedData.UnreadLength() >= 4)
                {
                    _packetLength = receivedData.ReadInt();
                    if(_packetLength <= 0)
                    {
                        return true;
                    }
                }
            }
            if(_packetLength <= 1)
            {
                return true;
            }else
                return true;
        }
    }

    void InitializeClientData()
    {
        packetHandlers = new Dictionary<int, PacketHandler>()
        {
            { (int)Messages.WELCOME, ClientHandle.Welcome},
            {(int)Messages.LOGIN, ClientHandle.Login},
            {(int)Messages.GET_USERDATA, ClientHandle.GetUserData},
            {(int)Messages.SEND_CHAT_LOGS, ClientHandle.GetChatHistory},

        };

        Console.WriteLine("Initialized Packets!");
    }
}
