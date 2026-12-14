namespace SocketChatApp 
{
    public static class MessageFactory
    {
        public static Packet CreateWelcomeMessage(int _fromClient, int _toClient, string _msg)
        {
            Packet welcomePacket = new Packet((int)Messages.WELCOME);
            welcomePacket.Write(_fromClient);
            welcomePacket.Write(_toClient);
            welcomePacket.Write(_msg);
            return welcomePacket;
        }

        public static WelcomeMessage ReadWelcomeMessage(Packet _packet)
        {
            return new WelcomeMessage(_packet.ReadInt(), _packet.ReadInt(), _packet.ReadString());
        }

    }
    
    public class WelcomeMessage(int _fromClient, int _toClient, string _msg)
    {
        public int fromClient = _fromClient;
        public int toClient = _toClient;
        
        public string textMessage = _msg;
    }
}

