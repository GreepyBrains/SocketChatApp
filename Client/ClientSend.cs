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
            Packet _sendMessage = MessageFactory.CreateWelcomeMessage(Client.id, 0, $"Client {Client.id} successfully connected!");
            SendData(_sendMessage);
        }
    }
}
