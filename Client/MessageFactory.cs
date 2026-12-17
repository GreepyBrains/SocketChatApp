namespace Client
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

        public static Packet CreateLoginMessage(int _toClient, string _username, string _password)
        {
            Packet loginPacket = CreateBasePacket(Messages.LOGIN, _toClient);
            loginPacket.Write(_username);
            loginPacket.Write(_password);
            loginPacket.Write(0); //Placeholder for the response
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

        public static UserDataMessage ReadUserDataMessage(Packet _packet)
        {
            int fromClient = _packet.ReadInt();
            int toClient = _packet.ReadInt();
            
            int userDataCount = _packet.ReadInt();
            Dictionary<int, string> userData = new Dictionary<int, string>();

            for(int i = 0; i < userDataCount; i++)
            {
                userData.Add(_packet.ReadInt(), _packet.ReadString());
            }

            return new UserDataMessage(userData);
        }

        public static ChatLogMessage ReadChatLogMessage(Packet _packet)
        {
            int fromClient = _packet.ReadInt();
            int toClient = _packet.ReadInt();

            List<ChatLog> chatLogs = new List<ChatLog>();
            int chatLogCount = _packet.ReadInt();
            for(int i = 0; i < chatLogCount; i++)
            {
                string fromUsername = _packet.ReadString();
                string toUsername = _packet.ReadString();
                int chatHistoryCount = _packet.ReadInt();

                List<ChatData> chatHistory = new List<ChatData>();

                for(int j = 0; j < chatHistoryCount; j++)
                {
                    chatHistory.Add(new ChatData(
                                new DateTime(_packet.ReadLong()),
                                _packet.ReadString(), //Message
                                _packet.ReadString(), //From Username
                                _packet.ReadString() //To Username
                                ));
                }
                chatLogs.Add(new ChatLog(chatHistory, fromUsername, toUsername));
            }

            return new ChatLogMessage(chatLogs);
        }
    }
    
    public record WelcomeMessage(int fromClient, int toClient, string msg);

    public record LoginMessage(int fromClient, int toClient, string username, string password, int response);

    public record ChatMessage(int fromClient, int toClient, ChatData chatData);

    public record ChatLogMessage(List<ChatLog> chatLogs);

    public record UserDataMessage(Dictionary<int, string> clientData);

    public enum LoginResponses
    {
        FAILED,
        REGISTERED,
        LOGIN
    }
}
