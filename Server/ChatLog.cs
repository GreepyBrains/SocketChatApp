namespace SocketChatApp;
using System.Text.Json.Serialization;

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

    [JsonConstructor]
    public ChatData(DateTime sendDate, string message, string fromUsername, string toUsername)
    {
        this.sendDate = sendDate;
        this.message = message;
        this.fromUsername = fromUsername;
        this.toUsername = toUsername;
    }

    public ChatData(ChatData _chatData)
    {
        sendDate = _chatData.sendDate;
        message = _chatData.message;
        fromUsername = _chatData.fromUsername;
        toUsername = _chatData.toUsername;
    }
}
