namespace SocketChatApp
{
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
        }

        public static void SendUserData()
        {
            Packet _sendMessage = MessageFactory.CreateUserDataMessage(new UserDataMessage(Server.GetUserData()));

            SendToAll(_sendMessage);
        }
    }
}
