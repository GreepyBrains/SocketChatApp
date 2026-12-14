namespace Client
{
    public class ClientHandle
    {
        public static void Welcome(Packet _packet)
        {
            WelcomeMessage _message = MessageFactory.ReadWelcomeMessage(_packet);

            Console.WriteLine($"{_message.textMessage}"); 
            Client.id = _message.toClient;
            ClientSend.WelcomeReceived();
        }
    }
}
