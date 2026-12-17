namespace SocketChatApp;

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
    public DateTime sendDate {get; set;}
    public string message {get; set;}
    //public byte[] attachment {get; set;}
    public string fromUsername {get; set;}
    public string toUsername {get; set;}

    public ChatData(DateTime _dateTime, string _message, string _fromUser, string _toUser)
    {
        sendDate = _dateTime;
        message = _message;
        fromUsername = _fromUser;
        toUsername = _toUser;
    }

    public ChatData(ChatData _chatData)
    {
        sendDate = _chatData.sendDate;
        message = _chatData.message;
        fromUsername = _chatData.fromUsername;
        toUsername = _chatData.toUsername;
    }
}
