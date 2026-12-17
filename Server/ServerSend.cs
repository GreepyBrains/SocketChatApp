namespace SocketChatApp
{
    using System.Text.Json;
    class ServerSend
    {
        static void SendData(int _toClient, Packet _packet)
        {
            _packet.WriteLength();
            Server.clients[_toClient].tcp.SendData(_packet);
        }

        public static void SendToAll(Packet _packet)
        {
            _packet.WriteLength();
            for(int i = 1; i < Server.maxClients; i++)
            {
                Server.clients[i].tcp.SendData(_packet);
            }
        }

        public static void Welcome(int _toClient, string _msg)
        {
            Packet _sendMessage = MessageFactory.CreateWelcomeMessage(_toClient, _msg);

            SendData(_toClient, _sendMessage);
        }

        public static void Login(int _toClient, LoginResponses _response)
        {
            Packet _sendMessage = MessageFactory.CreateLoginMessage(_toClient, "", "", (int)_response);

            SendData(_toClient, _sendMessage);

            if(_response == LoginResponses.LOGIN || _response == LoginResponses.REGISTERED)
            {
                ServerSend.SendUserData();
                ServerSend.SendChatLogs(_toClient);
            }
        }

        public static void SendUserData()
        {
            Packet _sendMessage = MessageFactory.CreateUserDataMessage(new UserDataMessage(Server.GetUserData()));

            SendToAll(_sendMessage);
        }

        public static void SendChatLogs(int _toClient)
        {
            List<ChatLog> chatLogs = new List<ChatLog>();
            string filePath = "chatlogs.json";
            List<ChatLog> chatLogList = new List<ChatLog>();
            if(!File.Exists(filePath))
                File.WriteAllText(filePath, JsonSerializer.Serialize(chatLogList));
            var jsonData = JsonSerializer.Deserialize<List<ChatLog>>(File.ReadAllText(filePath));
            if(jsonData != null)
                chatLogList = jsonData;

            string sendToUsername = Server.GetUserData().Where(x => x.Key == _toClient).FirstOrDefault().Value;
            
            if(sendToUsername == "" || sendToUsername == null || sendToUsername.IsWhiteSpace())
                return;

            chatLogList = chatLogList.Where(x => (x.fromUsername == sendToUsername || x.toUsername == sendToUsername)).ToList();
            
            if(chatLogList == null || chatLogList.Count <= 0)
                return;

            //Send chatlogs
            Packet _sendMessage = MessageFactory.CreateChatLogMessage(_toClient, chatLogList);
            SendData(_toClient, _sendMessage);
        }
    }
}
