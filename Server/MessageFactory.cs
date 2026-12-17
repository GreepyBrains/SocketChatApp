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
        public static Packet CreateChatMessage(int _toClient, ChatData _chatData)
        {
            Packet chatPacket = CreateBasePacket(Messages.SEND_CHAT_MESSAGE, _toClient);
            chatPacket.Write(_chatData.sendDate.Ticks);
            chatPacket.Write(_chatData.message);
            //chatPacket.Write(_chatData.attachment);
            chatPacket.Write(_chatData.fromUsername);
            chatPacket.Write(_chatData.toUsername);
            return chatPacket;
        }

        public static ChatMessage ReadChatMessage (Packet _packet)
        {
            int fromClient = _packet.ReadInt();
            int toClient = _packet.ReadInt();
            
            ChatData chatData = new ChatData(new DateTime(_packet.ReadLong()), _packet.ReadString(), _packet.ReadString(), _packet.ReadString());

            return new ChatMessage(fromClient, toClient, chatData);
        }

        public static Packet CreateChatLogMessage(int _toClient, List<ChatLog> chatLogs)
        {
            Packet chatLogPacket = CreateBasePacket(Messages.SEND_CHAT_LOGS, _toClient);
            chatLogPacket.Write(chatLogs.Count()); //number of chat logs

            for(int i = 0; i < chatLogs.Count(); i++)
            {
                chatLogPacket.Write(chatLogs[i].fromUsername);
                chatLogPacket.Write(chatLogs[i].toUsername);
                chatLogPacket.Write(chatLogs[i].chatHistory.Count()); //number of history entries

                for(int j = 0; j < chatLogs[i].chatHistory.Count(); j++)
                {
                    chatLogPacket.Write(chatLogs[i].chatHistory[j].sendDate.Ticks);
                    chatLogPacket.Write(chatLogs[i].chatHistory[j].message);
                    chatLogPacket.Write(chatLogs[i].chatHistory[j].fromUsername);
                    chatLogPacket.Write(chatLogs[i].chatHistory[j].toUsername);
                }
            }

            return chatLogPacket;
        }

        public static Packet CreateUserDataMessage(UserDataMessage _userDataMessage)
        {
            Packet userDataPacket = CreateBasePacket(Messages.GET_USERDATA, 0);
            userDataPacket.Write(_userDataMessage.clientData.Count); //Amount of current users
            
            foreach(KeyValuePair<int, string> user in _userDataMessage.clientData)
            {
                userDataPacket.Write(user.Key);
                userDataPacket.Write(user.Value);
            }

            return userDataPacket;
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

    public class ChatMessage(int _fromClient, int _toClient, ChatData _chatData)
    {
        public int fromClient = _fromClient;
        public int toClient = _toClient;

        public ChatData chatData = _chatData;
    }

    public record ChatLogMessage();

    public class UserDataMessage(Dictionary<int, string> _clientData) 
    {
        public Dictionary<int, string> clientData = _clientData; //clientId and username
    }

    public enum LoginResponses
    {
        FAILED,
        REGISTERED,
        LOGIN
    }
}
