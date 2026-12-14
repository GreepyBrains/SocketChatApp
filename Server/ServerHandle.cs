namespace SocketChatApp
{
    public class ServerHandle
    {
        public static void WelcomeReceived(int _fromClient, Packet _packet)
        {
            WelcomeMessage _msg = MessageFactory.ReadWelcomeMessage(_packet);

            Console.WriteLine($"{Server.clients[_msg.fromClient].tcp.socket.Client.RemoteEndPoint} connected successfully! \n {_msg.textMessage}");
        }
    }
}
