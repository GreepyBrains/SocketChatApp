namespace SocketChatApp;
public class ClientData
{
    public string username { get; set; }
    public string password { get; set; }
    public int clientId {get; set; }

    public ClientData(string username, string password, int clientId)
    {
        this.username = username;
        this.password = password;
        this.clientId = clientId;
    }
}
