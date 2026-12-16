namespace SocketChatApp;

public class ChatLog
{
    public ChatMessage[] chatHistory;
    public string fromUsername;
    public string toUsername;
}

public class ChatMessage
{
    public DateTime sendDate;
    public string message;
    public byte[] attachment;
}
