namespace SocketChatApp 
{
    public static class MessageFactory
    {
        private static Packet CreateBasePacket(Messages _message, int _toClient)
        {
            Packet basePacket = new Packet((int)_message);
            basePacket.Write(Client.id);
            basePacket.Write(_toClient); //Later for messaging specific people

            return basePacket;
        }

        public static Packet CreateWelcomeMessage(int _toClient, string _msg)
        {
            Packet welcomePacket = CreateBasePacket(Messages.WELCOME, _toClient);
            welcomePacket.Write(_msg);
            return welcomePacket;
        }

        public static WelcomeMessage ReadWelcomeMessage(Packet _packet)
        {
            return new WelcomeMessage(_packet.ReadInt(), _packet.ReadInt(), _packet.ReadString());
        }

        public static Packet CreateLoginMessage(int _toClient, string _username, string _password, int response)
        {
            Packet loginPacket = CreateBasePacket(Messages.LOGIN, _toClient);
            loginPacket.Write(_username);
            loginPacket.Write(_password);
            loginPacket.Write(response); //Placeholder for the response
            return loginPacket;
        }

        public static LoginMessage ReadLoginMessage(Packet _packet)
        {
            return new LoginMessage(_packet.ReadInt(), _packet.ReadInt(), _packet.ReadString(), _packet.ReadString(), _packet.ReadInt());
        }
    }
    
    public class WelcomeMessage(int _fromClient, int _toClient, string _msg)
    {
        public int fromClient = _fromClient;
        public int toClient = _toClient;
        
        public string textMessage = _msg;
    }

    public class LoginMessage(int _fromClient, int _toClient, string _username, string _password, int _response)
    {
        public int fromClient = _fromClient;
        public int toClient = _toClient;
        
        public string username = _username;
        public string password = _password;
        public LoginResponses response = (LoginResponses)_response;
    }

    public enum LoginResponses
    {
        FAILED,
        REGISTERED,
        LOGIN
    }
}

