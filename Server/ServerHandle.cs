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
            
            ServerSend.Login(_msg.fromClient, HandleLogin(_msg.username, _msg.password));
            
        }

        static LoginResponses HandleLogin(string _username, string _password)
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
                clientDataList.Add(new ClientData(_username, _password, new ChatLog()));
                File.WriteAllText(filePath, JsonSerializer.Serialize(clientDataList));
                return LoginResponses.REGISTERED;
            }else
            {
                if(user.password == _password)
                {
                    //Success login
                    //TODO Send all of the chatlog back to the user
                    return LoginResponses.LOGIN;
                }else
                {
                    //Wrong password
                    return LoginResponses.FAILED;
                }
            }

            
            return LoginResponses.FAILED;
        }
    }
}
