namespace SocketChatApp;
public class ClientData
{
    public string username { get; set; }
    public string password { get; set; }
    public ChatLog chatLog { get; set; }

    public ClientData(string username, string password, ChatLog chatLog)
    {
        this.username = username;
        this.password = password;
        this.chatLog = chatLog;
    }
}
