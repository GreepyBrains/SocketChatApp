using System.Text.Json;
namespace SocketChatApp
{
    public class ServerHandle
    {
        public static void WelcomeReceived(int _fromClient, Packet _packet)
        {
            WelcomeMessage _msg = MessageFactory.ReadWelcomeMessage(_packet);
            Console.WriteLine("jaok");
            Console.WriteLine($"{Server.clients[_msg.fromClient].tcp.socket.Client.RemoteEndPoint} connected successfully! \n {_msg.textMessage}");
        }

        public static void LoginReceived(int _fromClient, Packet _packet)
        {
            LoginMessage _msg = MessageFactory.ReadLoginMessage(_packet);
            
            Console.WriteLine($"Client {_msg.fromClient} is trying to login. Username: {_msg.username} | Password: {_msg.password}");
            
            //TODO check if exists, check if login valid respond
            
            ServerSend.Login(_msg.fromClient, HandleLogin(_msg.username, _msg.password, _fromClient));
            
        }

        static LoginResponses HandleLogin(string _username, string _password, int _currentClientId)
        {
            string filePath = "userdata.json";
            List<ClientData> clientDataList = new List<ClientData>();
            if(!File.Exists(filePath))
            {
                File.WriteAllText(filePath, JsonSerializer.Serialize(clientDataList));
            }

            var jsonData = JsonSerializer.Deserialize<List<ClientData>>(File.ReadAllText(filePath));
            
            if(jsonData != null)
                clientDataList = jsonData;

            ClientData user = clientDataList.Find(x => x.username == _username);

            if(user == null)
            {
                //Register
                clientDataList.Add(new ClientData(_username, _password, _currentClientId));
                File.WriteAllText(filePath, JsonSerializer.Serialize(clientDataList));
                return LoginResponses.REGISTERED;
            }else
            {
                if(user.password == _password)
                {
                    //Success login
                    //TODO Send all of the chatlog back to the user
                    clientDataList.Find(x => x.username == _username)?.clientId = _currentClientId;
                    File.WriteAllText(filePath, JsonSerializer.Serialize(clientDataList));
                    return LoginResponses.LOGIN;
                }else
                {
                    //Wrong password
                    return LoginResponses.FAILED;
                }
            }
        }

        public static void ChatMessageReceived(int _fromClient, Packet _packet)
        {
            ChatMessage _msg = MessageFactory.ReadChatMessage(_packet);
            Console.WriteLine($"User {_msg.chatData.fromUsername} send a message to User {_msg.chatData.toUsername} containing: \n{_msg.chatData.message}");

            //Write message into chat history
            string filePath = "chatlogs.json";
            List<ChatLog> chatLogList = new List<ChatLog>();
            if(!File.Exists(filePath))
                File.WriteAllText(filePath, JsonSerializer.Serialize(chatLogList));
            var jsonData = JsonSerializer.Deserialize<List<ChatLog>>(File.ReadAllText(filePath));
            if(jsonData != null)
                chatLogList = jsonData;
            ChatLog chat = chatLogList.Find(x => (x.fromUsername == _msg.chatData.fromUsername && x.toUsername == _msg.chatData.toUsername) || (x.fromUsername == _msg.chatData.toUsername && x.toUsername == _msg.chatData.fromUsername));
            
            if(chat == null)
            {
                //Chatlog not found, add new chatlog
                List<ChatData> chatHistory = new List<ChatData>();
                chat = new ChatLog(chatHistory, _msg.chatData.fromUsername, _msg.chatData.toUsername);
                chatLogList.Add(chat);
                Console.WriteLine($"New Chatlog between {_msg.chatData.fromUsername} and {_msg.chatData.toUsername} added!");
            }
            Console.WriteLine(_msg.chatData.fromUsername);
            Console.WriteLine(_msg.chatData.toUsername);
            chat = chatLogList.Find(x => (x.fromUsername == _msg.chatData.fromUsername && x.toUsername == _msg.chatData.toUsername) || (x.fromUsername == _msg.chatData.toUsername && x.toUsername == _msg.chatData.fromUsername));
            chat.chatHistory.Add(_msg.chatData);
            File.WriteAllText(filePath, JsonSerializer.Serialize(chatLogList));

            ServerSend.SendChatLogs(_fromClient);
        }
    }
}
