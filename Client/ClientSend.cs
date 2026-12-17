namespace Client
{
    public class ClientSend()
    {
        static void SendData(Packet _packet)
        {
            _packet.WriteLength();
            Client.tcp.SendData(_packet);
        }

        public static void WelcomeReceived()
        {
            Packet _sendMessage = MessageFactory.CreateWelcomeMessage(0, $"Client {Client.id} successfully connected!");
            SendData(_sendMessage);
        }

        public static void SendLogin()
        {
            Packet _sendMessage = MessageFactory.CreateLoginMessage(0, Client.instance.username, Client.instance.password);
            SendData(_sendMessage);
        }

        public static void SendChatHistory()
        {

        }

        public static void SendChatMessage(string _message, int _toClient)
        {
            ChatData chatData = new ChatData(DateTime.Now, _message, Client.instance.username, Client.userData[_toClient]);
            Packet _sendMessage = MessageFactory.CreateChatMessage(_toClient, chatData);
            SendData(_sendMessage);
        }
    }
}
