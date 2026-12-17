namespace Client;
using System.Threading;
class Program
{
    static bool isRunning = true;
    public static Client client;
    static void Main(string[] args)
    {
        client = new Client();

        while(isRunning)
        {
            BuildMenu();
            Thread.Sleep(200);
            Console.Clear();
        }
    }

    static void BuildMenu()
    {
        Console.WriteLine("###################################################");
        Console.WriteLine($"Client Status: {client.state}");

        switch(client.state)
        {
            case ClientStates.CONNECTED:
                Console.WriteLine("Waiting for the server..");
                Console.WriteLine("###################################################");
                break;
            case ClientStates.LOGIN:
                Console.WriteLine("Please register or login:");
                if(client.username == "" || client.username == null)
                {
                    Console.Write("Username: ");
                    client.username = Console.ReadLine();
                }else if(client.password == ""|| client.password == null)
                {
                    Console.Write("Password (min. 3 characters): ");
                    client.password = Console.ReadLine();
                    if(client.password?.Length >= 3 && !client.password.IsWhiteSpace())
                    {
                        client.state = ClientStates.CONNECTED;
                        ClientSend.SendLogin();
                    }else
                        client.password = "";
                }
                Console.WriteLine("###################################################");
                break;
            case ClientStates.CHATTING:
                BuildSelectionMenu();
                break;
            case ClientStates.SELECTING_CHAT_PARTNER:
                BuildChatPartnerSelection();
                break;

            default:
                Console.WriteLine("Hier ist ordentlich was schief gelaufen :)");
                break;
        }
    }

    static int selectionMenuIndex = 0;
    static void BuildSelectionMenu()
    {
        Console.WriteLine($"[{(selectionMenuIndex == 0 ? "X":" ")}] Create new Chat");
        Console.WriteLine($"");
        Console.WriteLine($"--Chat History--");

        string selectedUser = "";
        int selectedUserId = 0;
        int chatHistoryCount = Client.chatLogs.Count;
        
        if(chatHistoryCount == 0)
            Console.WriteLine("No chats yet.");
        else
        {
            for(int i = 0; i < chatHistoryCount; i++)
            {
                string chatUserName = Client.chatLogs[i].toUsername == Client.instance.username ? Client.chatLogs[i].fromUsername : Client.chatLogs[i].toUsername;
                Console.WriteLine($"[{(selectionMenuIndex == i + 1 ? "X":" ")}] {chatUserName}");
                if(selectionMenuIndex == i+1)
                {
                    selectedUser = Client.userData.Where(x => x.Value == chatUserName).FirstOrDefault().Value;
                    selectedUserId = Client.userData.Where(x => x.Value == chatUserName).FirstOrDefault().Key;
                }
            }
        }
        Console.WriteLine("###################################################");
        ConsoleKeyInfo pressedKey = Console.ReadKey(true);
        switch(pressedKey.Key)
        {
            case ConsoleKey.UpArrow:
                selectionMenuIndex -= 1;

                if(selectionMenuIndex < 0)
                    selectionMenuIndex = chatHistoryCount;
                break;
            case ConsoleKey.DownArrow:
                selectionMenuIndex += 1;

                if(selectionMenuIndex > chatHistoryCount)
                    selectionMenuIndex = 0;
                break;
            
            case ConsoleKey.Enter:
                if(selectionMenuIndex == 0)
                {
                    Client.instance.state = ClientStates.SELECTING_CHAT_PARTNER;
                    Console.Clear();
                    BuildChatPartnerSelection();
                }else
                {
                    Console.Clear();
                    BuildChatWindow(new KeyValuePair<int, string>(selectedUserId, selectedUser));

                }
                break;
            
            case ConsoleKey.Escape:
                Client.instance.state = ClientStates.CHATTING;
                break;

            default:
                break;
        }
    }
    
    static int chatPartnerSelectionIndex = 0;
    static void BuildChatPartnerSelection()
    {
        Console.WriteLine("Choose a chat partner:");
        Console.WriteLine("");
        int iterationIndex = 0;
        string selectedUser = "";
        int selectedUserId = 0;
        if(Client.userData.Count == 0)
            Console.WriteLine("There is no one to chat with :(");
        foreach(KeyValuePair<int, string> user in Client.userData)
        {
            if(user.Value == client.username)
                continue;
            Console.WriteLine($"[{(chatPartnerSelectionIndex == iterationIndex ? "X" : " ")}] {user.Value}");

            if(chatPartnerSelectionIndex == iterationIndex)
            {
                selectedUser = user.Value;
                selectedUserId = user.Key;
            }
            iterationIndex++;
        }
        Console.WriteLine("###################################################");
        ConsoleKeyInfo pressedKey = Console.ReadKey(true);
        switch(pressedKey.Key)
        {
            case ConsoleKey.UpArrow:
                chatPartnerSelectionIndex -= 1;

                if(chatPartnerSelectionIndex < 0)
                    chatPartnerSelectionIndex = Client.userData.Count - 2;
                break;
            case ConsoleKey.DownArrow:
                chatPartnerSelectionIndex += 1;

                if(chatPartnerSelectionIndex >= Client.userData.Count)
                    chatPartnerSelectionIndex = 0;
                break;
            
            case ConsoleKey.Enter:
                Console.Clear();
                BuildChatWindow(new KeyValuePair<int, string>(selectedUserId, selectedUser));
                break;
            
            case ConsoleKey.Escape:
                Client.instance.state = ClientStates.CHATTING;
                break;

            default:
                break;
        }
    }

    static void BuildChatWindow(KeyValuePair<int, string> _chatPartner)
    {
        Console.WriteLine("###################################################");
        Console.WriteLine($"Chat with: {_chatPartner.Value}");
        List<ChatData> history = Client.chatLogs.Where(x => x.fromUsername == _chatPartner.Value || x.toUsername == _chatPartner.Value).FirstOrDefault()?.chatHistory.ToList();
        if(history == null)
        {
            Console.WriteLine("No messages yet.");
        }
        else
        {
            for(int i = 0; i < history.Count; i++)
            {
                Console.WriteLine($"[{history[i].sendDate}] {history[i].fromUsername}: {history[i].message}");
            }
        }
        Console.WriteLine("---------------------------------------------------");
        Console.WriteLine("New message: ");
        string message = Console.ReadLine();
        if(message == "" || message == null || message.IsWhiteSpace())
            BuildChatWindow(_chatPartner);

        Console.WriteLine($"Sending message: {message}");
        ClientSend.SendChatMessage(message, _chatPartner.Key);
    }
}
