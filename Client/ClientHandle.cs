namespace Client
{
    public class ClientHandle
    {
        public static void Welcome(Packet _packet)
        {
            WelcomeMessage _message = MessageFactory.ReadWelcomeMessage(_packet);

            Console.WriteLine($"{_message.msg}"); 
            Client.id = _message.toClient;
            ClientSend.WelcomeReceived();

            Client.instance.state = ClientStates.LOGIN;
        }

        public static void Login(Packet _packet)
        {
            LoginMessage _message = MessageFactory.ReadLoginMessage(_packet);
            
            Console.Clear();
            switch((LoginResponses)_message.response)
            {
                case LoginResponses.FAILED:
                    Client.instance.username = "";
                    Client.instance.password = "";
                    Client.instance.state = ClientStates.LOGIN;
                    break;

                case LoginResponses.REGISTERED:
                    Console.WriteLine("Your account got created!");
                    Client.instance.state = ClientStates.CHATTING;
                    break;

                case LoginResponses.LOGIN:
                    Console.WriteLine($"Welcome back {Client.instance.username}");
                    Client.instance.state = ClientStates.CHATTING;
                    break;
            }
        }

        public static void GetUserData(Packet _packet)
        {
            UserDataMessage _message = MessageFactory.ReadUserDataMessage(_packet);
            Client.userData = _message.clientData;
        }

        public static void GetChatHistory(Packet _packet)
        {
            ChatLogMessage _message = MessageFactory.ReadChatLogMessage(_packet);
            Client.chatLogs = _message.chatLogs;
        }
    }
}
