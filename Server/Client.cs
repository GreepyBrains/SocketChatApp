namespace SocketChatApp;
using System.Net.Sockets;
using System.Text;

class Client
{
    TcpClient client;

    public static int dataBufferSize = 4096;

    public static int id;
    public TCP tcp;
    static Packet receivedData;

    public Client(int _clientId)
    {
        id = _clientId;
        tcp = new TCP(id);
    }

    public class TCP
    {
        public TcpClient socket;
        private readonly int id;

        private NetworkStream stream;
        private byte[] receiveBuffer;
        
        public TCP(int _id)
        {
            id = _id;
        }

        public void Connect(TcpClient _socket)
        {
            socket = _socket;
            socket.ReceiveBufferSize = dataBufferSize;
            socket.SendBufferSize = dataBufferSize;

            stream = socket.GetStream();
            
            receivedData = new Packet();

            receiveBuffer = new byte[dataBufferSize];

            stream.BeginRead(receiveBuffer, 0, dataBufferSize, OnReceiveCallback, null);

            ServerSend.Welcome(id, $"You have successfully connected as client {id}.");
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
        
        //Callback Functions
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
                Server.packetHandlers[_packetId](id, _packet);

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


    public void Update()
    {
        Console.WriteLine(client.Connected);
    }

}
