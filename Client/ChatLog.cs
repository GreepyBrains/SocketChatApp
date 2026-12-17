namespace Client;

public class ChatLog
{
    public List<ChatData> chatHistory {get; set;}
    public string fromUsername {get; set;}
    public string toUsername {get; set;}

    public ChatLog(List<ChatData> chatHistory, string fromUsername, string toUsername)
    {
        this.chatHistory = chatHistory;
        this.fromUsername = fromUsername;
        this.toUsername = toUsername;
    }
}

public class ChatData
{
    public DateTime sendDate;
    public string message;
    public byte[] attachment = new byte[2042];
    public string fromUsername;
    public string toUsername;

    public ChatData(DateTime _dateTime, string _message, string _fromUser, string _toUser)
    {
        sendDate = _dateTime;
        message = _message;
        fromUsername = _fromUser;
        toUsername = _toUser;
    }
}
